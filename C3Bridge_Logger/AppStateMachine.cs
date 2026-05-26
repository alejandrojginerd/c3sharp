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
    public enum Trigger
    {
        RECORD_REQUEST,
        RECORD_FINISHED,
        CONSUMER_FINISHED
    }
    public enum AppState
    {
        IDLE,
        RECORDING,
        LOGGING,
        FLUSHING
    }

    internal class AppStateMachine
    {


        private readonly StateMachine<AppState, Trigger> _sm;
        private BlockingCollection<string> _tcpQueue;
        private Thread _workerThread;

        public AppState State {get {return _sm.State;}}

        public AppStateMachine()
        {
            //_tcpQueue = tcpQueue;
            _sm = new StateMachine<AppState, Trigger>(() => _state, s => _state = s);
            //_sm = new StateMachine<AppState, Trigger>(AppState.IDLE);
            Configure();
        }

        public void Fire(Trigger trigger) => _sm.Fire(trigger);
        public bool IsInState(AppState state) => _sm.IsInState(state);
        public bool CanFire(Trigger trigger) => _sm.CanFire(trigger);


        AppState _state = AppState.IDLE;

        string _panelName = "Default Panel";

        private void Configure()
        {
            // configure Idle
            _sm.Configure(AppState.IDLE)
                .Permit(Trigger.RECORD_REQUEST, AppState.RECORDING);

            // configure recording
            _sm.Configure(AppState.RECORDING)
                .InitialTransition(AppState.LOGGING)
                .OnEntry(OnEntryRecording);

            // configure logging
            _sm.Configure(AppState.LOGGING)
                .SubstateOf(AppState.RECORDING)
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
            string filename = $"tcp_log_{DateTime.Now.ToString("s")}.txt";
            Console.WriteLine($"[Worker] Writing to {filename}");

            using (var writer = new System.IO.StreamWriter(filename))
            {
                foreach (string tcp in _tcpQueue.GetConsumingEnumerable())
                    writer.WriteLine($"{DateTime.Now:HH:mm:ss.fff} | {tcp}");
            }

            Console.WriteLine("[Worker] File closed.");
        }

        public void TryEnqueue(string tcp)
        {
            if (IsInState(AppState.RECORDING) && _tcpQueue != null)
                _tcpQueue.TryAdd(tcp);
        }

    }
}
