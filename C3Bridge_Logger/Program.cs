using Stateless;
using Stateless.Graph;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using C3SharpInterface;
using C3SharpInterface.Requests;
using C3SharpInterface.Responses;

namespace C3Bridge_Logger
{
    internal class Program
    {
        // ── Shared state ────────────────────
        private static BlockingCollection<string> _queue = new BlockingCollection<string>(boundedCapacity: 100);
        private static readonly SyncClient syncClient = new SyncClient();
        static Thread _consumerThread;

        private static readonly AppStateMachine _appStateMachine = new AppStateMachine();

        private static void ConsumerThread()
        {
            string filename = $"log_{DateTime.Now.ToString("s")}.txt";
            Console.WriteLine($"[Worker] Writing to {filename}");

            using (var writer = new System.IO.StreamWriter(filename, append: false))
            {
                // GetConsumingEnumerable blocks until an item is available,
                // and exits cleanly when CompleteAdding() is called and the queue is empty
                foreach (string tcp in _queue.GetConsumingEnumerable())
                {
                    writer.WriteLine($"{DateTime.Now:HH:mm:ss.fff} | {tcp}");
                }
            }

            Console.WriteLine("[Worker] Queue drained, file closed.");
        }
        

        // ── Entry point ────────────────────
        static void Main(string[] args)
        {
            string _pannelName;

            //AppStateMachine _appStateMachine = new AppStateMachine();

            // Main thread handles cyclic communication state machine
            ReadMultipleRequest request = new ReadMultipleRequest();
            request.Add("Apprequest");
            request.Add("LogPt");
            request.Add("LaserTCP");

            // while (true)
            VariableMultipleResponse response = (VariableMultipleResponse) syncClient.SendRequest(request);

            if (!response.Success)
            {
                Console.WriteLine($"Request failed with error code {response.ErrorCode}");
                return; // exit current iteration, or handle as needed
            }
            ParsedResponse parsedResponse = ParseAppResponse(response);


            // ── Drive the state machine ──────────
            if (parsedResponse.appState == AppState.RECORDING)
            {
                _appStateMachine.Fire(Trigger.RECORD_REQUEST);   // triigger transition to recording
                // start the consumer thread 
            }
            if (parsedResponse.appState == AppState.IDLE)
            {
                _appStateMachine.Fire(Trigger.RECORD_FINISHED);   // triigger transition to flushing
            }

            // state machine behaviours
            _appStateMachine.TryEnqueue(parsedResponse.laserTCP);
        }

        static ParsedResponse ParseAppResponse(VariableMultipleResponse response)
        {
            ParsedResponse parsedResponse = new ParsedResponse();

            if (!Enum.TryParse<AppState>(response[0], ignoreCase: true, out parsedResponse.appState))
                parsedResponse.appState = AppState.IDLE; // default or error state

            parsedResponse.logPt = bool.TryParse(response[1], out bool logPt);
            parsedResponse.laserTCP = response[2]; // assuming it's a string, add error handling as needed

            return parsedResponse;
        }

        struct ParsedResponse
        {
            public AppState appState;
            public bool logPt;
            public string laserTCP;
        }




    }
}
