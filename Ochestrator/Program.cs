using C3SharpInterface;
using C3SharpInterface.Requests;
using C3SharpInterface.Responses;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Ochestrator
{
    public enum AppCommand : ushort
    {
        Error,
        Idle,
        record,
        //ICP,
        Rearm
    }

    public enum AppState : ushort
    {
        Error,
        Rearming,
        Idle,
        Recording_Setup,
        Recording
    }

    internal class Program
    {

        private static readonly BlockingCollection<Response> _queue = new BlockingCollection<Response>(boundedCapacity: 100);
        private static readonly SyncClient syncClient = new SyncClient();
        private static readonly CancellationTokenSource _cts = new CancellationTokenSource();

        //private static string appRequestValue;

        private static AppCommand appCommand_Value;
        private static AppState appState;


        private static void ProducerThread()
        {
            UInt16 tag = 0;
            ReadVariableRequest appCmdRequest = new ReadVariableRequest("AppCmd");
            ReadMultipleRequest request = new ReadMultipleRequest();
            request.Add("LaserTCP");
            request.Add("LogTCP");

            try
            {
                while (true)
                {
                    appCmdRequest.Tag = tag++;
                    Response appCmdResponse = syncClient.SendRequest(appCmdRequest);

                    // Parsing the appCommand 
                    if (!appCmdResponse.Success)
                        continue;

                    appCmdResponse.ExtractWide(out string appRequestValue);
                    if (
                        !UInt16.TryParse(appRequestValue, out UInt16 appRequestValue_int) ||
                        !Enum.IsDefined(typeof(AppCommand), appRequestValue_int)
                        ) 
                    { 
                        appCommand_Value = AppCommand.Error; // default to idle if parsing fails
                        continue; 
                    }


                    appCommand_Value = (AppCommand)appRequestValue_int;

                    // Run App State Machine
                    StateMahineRun();
                }
            }
  
            catch (Exception ex)
            {
                Console.WriteLine("Producer error: " + ex.Message);
                _cts.Cancel();
            }
        }

        static void Main(string[] args)
        {
            syncClient.ConnectToHost(IPAddress.Parse(args.Length > 0 ? args[0] : "127.0.0.1"), 7002);

            Thread producer = new Thread(ProducerThread);

        }

        static void StateMahineRun() 
        { 
            switch (appState)
            {
                case AppState.Error:
                    // check exit conditions
                    if (appCommand_Value == AppCommand.Rearm)
                    {
                        appState = AppState.Rearming;
                    }
                    break;
                case AppState.Rearming:
                    // clear buffers, reset variables, etc
                    break;
                case AppState.Idle:
                    // wait for record command, do nothing otherwise
                    switch (appCommand_Value)
                    {
                        // do nothing
                        case AppCommand.Idle:
                        default:
                            break;

                        case AppCommand.Error:
                            appState = AppState.Error;
                            break;
                        case AppCommand.record:
                            appState = AppState.Recording_Setup;
                            break;
                    }
                    break;
                case AppState.Recording_Setup:
                    // create new queue for storing responses, prepare file for writing, etc
                    break;
                case AppState.Recording:
                    // resquest updated TCP and store in queue if LogTCP is true, otherwise discard
                    break;

            }

        }
    }
}
