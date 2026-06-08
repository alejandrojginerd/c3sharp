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

            syncClient.ConnectToHost(IPAddress.Parse(args.Length > 0 ? args[0] : "192.168.137.10"), 7002);


            AppStateMachine _appStateMachine = new AppStateMachine();

            // Main thread handles cyclic communication state machine
            ReadMultipleRequest request = new ReadMultipleRequest();
            request.Add("App_request");
            request.Add("LogPt");
            request.Add("LaserTCP");
            Thread.Sleep(5000);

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
                if (parsedResponse.appState == AppStateMachine.AppState.RECORDING && _appStateMachine.CanFire(AppStateMachine.Trigger.RECORD_REQUEST))
                {
                    _appStateMachine.RecordRequest();   // trigger transition to recording

                }
                if (parsedResponse.appState == AppStateMachine.AppState.IDLE && _appStateMachine.CanFire(AppStateMachine.Trigger.RECORD_FINISHED))
                {

                    _appStateMachine.RecordFinished();   // triigger transition to flushing
                }



                // state machine behaviours
                if (parsedResponse.logPt && _appStateMachine.IsInState(AppStateMachine.AppState.LOGGING))
                    _appStateMachine.TryEnqueue(parsedResponse.laserTCP);

                if (_appStateMachine.IsInState(AppStateMachine.AppState.RECORD_SETUP))
                {
                    Thread.Sleep(10); // sleep to avoid racing condition with the normal requests

                    // request the panel name from the robot
                    ReadArrayRequest panelNameRequest = new ReadArrayRequest("PanelName", endIdx: 20); 
                    
                    ReadArrayResponse panelNameResponse = syncClient.SendRequest(panelNameRequest).As<ReadArrayResponse>();

                    _appStateMachine.RecordRequestWithPanelName(String.Join("", panelNameResponse.Values));
                }
                Thread.Sleep(10);
            }

        }

        static ParsedResponse ParseAppResponse(VariableMultipleResponse response)
        {
            ParsedResponse parsedResponse = new ParsedResponse();

            switch (response[0])
            {
                case "#RECORDING":
                    parsedResponse.appState = AppStateMachine.AppState.RECORDING;
                    break;
                case "#IDLE":
                    parsedResponse.appState = AppStateMachine.AppState.IDLE;
                    break;
                default:
                    parsedResponse.appState = AppStateMachine.AppState.IDLE; // default or error state
                    break;
            }


            parsedResponse.logPt = String.Equals(response[1], "true", StringComparison.OrdinalIgnoreCase);

            parsedResponse.laserTCP = response[2]; // assuming it's a string, add error handling as needed

            //parsedResponse.panelName = response[3]; // assuming it's a string, add error handling as needed

            return parsedResponse;
        }

        struct ParsedResponse
        {
            public AppStateMachine.AppState appState;
            public bool logPt;
            public string laserTCP;
            public string panelName;
        }




    }
}
