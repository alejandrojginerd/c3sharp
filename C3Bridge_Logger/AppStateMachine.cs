using Stateless;
using Stateless.Graph;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace C3Bridge_Logger
{
    internal class AppStateMachine
    {
        private BlockingCollection<string> _tcpQueue;
        private Thread _workerThread;

        private readonly Thread _smThread;
        private readonly StateMachine<AppState, Trigger> _sm;

        StateMachine<AppState, Trigger>.TriggerWithParameters<string> _setPanelName;

        private readonly SemaphoreSlim _signal = new SemaphoreSlim(0, 1);
        readonly ConcurrentQueue<QueuedTrigger> _eventQueue = new ConcurrentQueue<QueuedTrigger>();
        private readonly CancellationTokenSource _cts = new CancellationTokenSource(); // to be used later

        public string PanelName { get => _panelName; }
        private volatile string _panelName = "";

        public AppState State {get {return _sm.State;}}
        private volatile AppState _state = AppState.IDLE;

        public bool CanFire(Trigger trigger) => _sm.CanFire(trigger);

        public AppStateMachine()
        {
            _sm = new StateMachine<AppState, Trigger>(() => _state, s => _state = s);
            Configure();

            _smThread = new Thread(ProcessLoop) { IsBackground = true ,Name = "SM-Thread" };
            _smThread.Start();
        }

        public void Stop() => _cts.Cancel();

        // ── SM thread ──────────────────────────────────────────────────────
        private void ProcessLoop()
        {
            while (!_cts.IsCancellationRequested)
            {
                _signal.Wait(_cts.Token); // blocks until something is enqueued

                while (_eventQueue.TryDequeue(out var queued))
                {
                    try
                    {
                        if (queued.Trigger != null)
                            _sm.Fire(queued.Trigger, queued.Args);   // parameterized
                        else if (_sm.CanFire(queued.SimpleTrigger))
                            _sm.Fire(queued.SimpleTrigger);          // simple
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine($"[SM] Ignored illegal trigger: {ex.Message}");
                    }
                }
            }
        }

        private void Configure()
        {
            _setPanelName = _sm.SetTriggerParameters<string>(Trigger.PANEL_NAME_GIVEN);


            // configure Idle
            _sm.Configure(AppState.IDLE)
                .Permit(Trigger.RECORD_REQUEST, AppState.RECORDING)    // change for parametrized trigger (panelName)
                .OnEntry(() => { 
                    Console.WriteLine("[SM] → Idle: waiting for record request"); 
                    _tcpQueue = null; // just to be sure we don't have any dangling reference to the queue when we are idle
                    _panelName = ""; // reset panel name
                });

            // configure recording
            _sm.Configure(AppState.RECORDING)
                .InitialTransition(AppState.RECORD_SETUP);


            _sm.Configure(AppState.RECORD_SETUP)
                .Permit(Trigger.PANEL_NAME_GIVEN, AppState.LOGGING)    // change for parametrized trigger (panelName)
                .SubstateOf(AppState.RECORDING);

            // configure logging
            _sm.Configure(AppState.LOGGING)
                .SubstateOf(AppState.RECORDING)
                .OnEntryFrom(_setPanelName, (panelName) =>
                {
                    _panelName = panelName;
                    OnEntryRecording();
                })
                .Permit(Trigger.RECORD_FINISHED, AppState.FLUSHING);

            // configure flushing
            _sm.Configure(AppState.FLUSHING)
                .SubstateOf(AppState.RECORDING)
                .OnEntry(OnEntryFlushing)
                .OnExit(OnExitFlushing)
                .Permit(Trigger.CONSUMER_FINISHED, AppState.IDLE);

            _sm.OnTransitioned(t =>
                Console.WriteLine($"[SM] {t.Source} --{t.Trigger}--> {t.Destination}"));

        }

        private void OnEntryFlushing()
        {
            Console.WriteLine("[SM] → Flushing: no more items will be queued");
            _tcpQueue.CompleteAdding();
        }

        private void OnExitFlushing()
        {
            Console.WriteLine("[SM] → Idle: waiting for worker to finish");
            _workerThread?.Join();
            Console.WriteLine("[SM] Worker done.");
        }

        private void OnEntryRecording()
        {
            _tcpQueue = new BlockingCollection<string>();
            Console.WriteLine("[SM] → Recording: starting worker thread");
            _workerThread = new Thread(WorkerLoop) { IsBackground = true };
            _workerThread.Start();
        }

        public string ToDotGraph()
        {
            return UmlDotGraph.Format(_sm.GetInfo());
        }

        private void WorkerLoop()
        {
            string filename = $"tcp_log_{_panelName} {DateTime.Now.ToString("HH_mm")}.txt";
            Console.WriteLine($"[Worker] Writing to {filename}");

            using (var writer = new System.IO.StreamWriter(filename))
            {
                foreach (string tcp in _tcpQueue.GetConsumingEnumerable(_cts.Token))
                    writer.WriteLine($"{DateTime.Now:HH:mm:ss.fff} | {tcp}");
            }

            Console.WriteLine("[Worker] File closed.");
            ConsumerFinished(); // signal SM that we are done
        }

        public void TryEnqueue(string tcp)
        {
            var q = _tcpQueue;
            if (q != null && !q.IsAddingCompleted)
                q.TryAdd(tcp);
        }

        #region Enumerators 
        public enum Trigger
        {
            RECORD_REQUEST,
            PANEL_NAME_GIVEN,
            RECORD_FINISHED,
            CONSUMER_FINISHED
        }
        public enum AppState
        {
            IDLE,
            RECORD_SETUP,
            RECORDING,
            LOGGING,
            FLUSHING
        }

        public enum AppTriggerAction { OK, NO, RETURN } // no use for now but can be used as arguments for triggers in case we need to pass some info from the main thread to the state machine
        #endregion

        #region public transition methods
        public void RecordRequest()
        {
            _eventQueue.Enqueue(new QueuedTrigger { SimpleTrigger = Trigger.RECORD_REQUEST});
            _signal.Release();
        }

        public void RecordRequestWithPanelName(string panelName)
        {
            _eventQueue.Enqueue(new QueuedTrigger { Trigger = _setPanelName, Args = panelName });
            _signal.Release();
        }

        public void RecordFinished()
        {
            _eventQueue.Enqueue(new QueuedTrigger { SimpleTrigger = Trigger.RECORD_FINISHED });
            _signal.Release();
        }
        public void ConsumerFinished()
        {
            _eventQueue.Enqueue(new QueuedTrigger { SimpleTrigger = Trigger.CONSUMER_FINISHED });
            _signal.Release();
        }

        internal bool IsInState(AppState state)
        {
            return _sm.IsInState(state);
        }
        #endregion
        private class QueuedTrigger
        {
            public StateMachine<AppState, Trigger>
                .TriggerWithParameters<string> Trigger
            { get; set; }
            public object Args { get; set; } = null;
            public Trigger SimpleTrigger { get; set; } // used when Trigger is null
        }
    }
}
