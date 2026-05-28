using C3SharpInterface;
using C3SharpInterface.Requests;
using C3SharpInterface.Responses;
using Stateless;
using Stateless.Graph;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace C3Bridge_Logger
{
    internal class Program
    {
        // ── Shared state ────────────────────
        private static BlockingCollection<string> _queue = new BlockingCollection<string>(boundedCapacity: 100);
        private static readonly SyncClient syncClient = new SyncClient();

        

        // ── Entry point ────────────────────
        static void Main(string[] args)
        {

            syncClient.ConnectToHost(IPAddress.Parse(args.Length > 0 ? args[0] : "127.0.0.1"), 7002);


            AppStateMachine _appStateMachine = new AppStateMachine();

            // Main thread handles cyclic communication state machine
            ReadMultipleRequest request = new ReadMultipleRequest();
            request.Add("Apprequest");
            request.Add("LogPt");
            request.Add("LaserTCP");
            //request.Add("PING");
            //request.Add("@PROXY_PORT");
            //request.Tag = 1024;

            while (true)
            {
                VariableMultipleResponse response = (VariableMultipleResponse)syncClient.SendRequest(request);

                if (!response.Success)
                {
                    Console.WriteLine($"Request failed with error code {response.ErrorCode}");
                //continue; // exit current iteration, or handle as needed
                return;
                }
                ParsedResponse parsedResponse = ParseAppResponse(response);


                // ── Drive the state machine ──────────
                if (parsedResponse.appState == AppState.RECORDING && _appStateMachine.CanFire(Trigger.RECORD_REQUEST))
                {
                    _appStateMachine.Fire(Trigger.RECORD_REQUEST);   // trigger transition to recording

                }
                if (parsedResponse.appState == AppState.IDLE && _appStateMachine.CanFire(Trigger.RECORD_FINISHED))
                {

                    _appStateMachine.Fire(Trigger.RECORD_FINISHED);   // triigger transition to flushing
                }

                // state machine behaviours
                if (parsedResponse.logPt && _appStateMachine.IsInState(AppState.LOGGING))
                    _appStateMachine.TryEnqueue(parsedResponse.laserTCP);
            }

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
