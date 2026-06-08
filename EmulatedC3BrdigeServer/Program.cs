using C3SharpInterface;
using C3SharpInterface.Requests;
using System;
using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using TcpSharp;
using System.Threading;

using C3SharpInterface;
using C3SharpInterface.Responses;
using C3SharpInterface.Requests;


namespace EmulatedC3BrdigeServer
{
    internal static class Program
    {


        // ── Shared server-side variables ─────────────────────────────────────
        public static volatile string Apprequest = "IDLE";   // AppState enum as string
        public static volatile bool LogPt = false;
        public static volatile string LaserTCP =
            "{X 1000, Y 2000, Z 3000, A 0, B 45, C 0, E1 0, E2 0, E3 0, E4 0, E5 0, E6 0, S 0, T 0}";
        public static volatile string PanelName = ""; 

        // ── Read counter (informational) ─────────────────────────────────────
        public static int ReadCount = 0;   // interlocked

        static ConcurrentDictionary<string, string> clients = new ConcurrentDictionary<string, string>(); // {connectionId: Ip address}
        static TcpSharp.TcpSharpSocketServer _server = new TcpSharp.TcpSharpSocketServer(7002);

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            _server.OnConnected += server_Onconnected;
            _server.OnDisconnected += server_OnDisconnected;
            _server.OnDataReceived += server_OnDataReceived;
            _server.StartListening();
            Console.WriteLine("Server is listening to port 7002");

            Application.Run(new Form1());
            _server.StopListening();
        }

        #region Event handlers for TCP server
        private static void server_Onconnected(object sender, OnServerConnectedEventArgs e)
        {
            Console.WriteLine($"Client {e.ConnectionId} connected.");
            clients.TryAdd(e.ConnectionId, e.IPAddress);
        }

        private static void server_OnDisconnected(object sender, OnServerDisconnectedEventArgs e)
        {
            if (clients.ContainsKey(e.ConnectionId))
            {
                clients.TryRemove(e.ConnectionId, out string val);
                Console.WriteLine($"Client {e.ConnectionId} disconnected.");
            }
        }

        private static void server_OnDataReceived(object sender, OnServerDataReceivedEventArgs e)
        {
            ushort Tag = (ushort)BinaryPrimitives.ReadInt16BigEndian(e.Data.AsSpan());
            ushort Length = (ushort)BinaryPrimitives.ReadInt16BigEndian(e.Data.AsSpan(2));
            Command msgType = (Command)e.Data[4];

            Request request = new Request();
            request.Tag = Tag;
            request.Type = msgType;
            Array.Copy(e.Data, 5, request.Payload, 0, Length - 1);

            request.Size = Length - 1; // excluding the command byte

            ReadMultipleRequest readVariableRequest = request.As<ReadMultipleRequest>();

            if (readVariableRequest.Count == 3) 
            {
                if (    readVariableRequest[0] == "Apprequest" &&
                        readVariableRequest[1] == "LogPt" &&
                        readVariableRequest[2] == "LaserTCP")
                {
                    VariableMultipleResponse response = new VariableMultipleResponse();
                    response.Tag = Tag;
                    response.Success = true;
                    response.ErrorCode = Error.Success;

                    response.Append((byte)3); // number of variables

                    response.Append((byte)Error.Success);
                    response.AppendWide(Apprequest);

                    response.Append((byte)Error.Success);
                    response.AppendWide(LogPt ? "TRUE" : "FALSE");

                    response.Append((byte)Error.Success);
                    response.AppendWide(LaserTCP);

                    _server.SendBytes(e.ConnectionId, response.InBytes);


                }
            }
            else if (readVariableRequest.Count == 4)
            {
                if (readVariableRequest[0] == "Apprequest" &&
                        readVariableRequest[1] == "LogPt" &&
                        readVariableRequest[2] == "LaserTCP" &&
                        readVariableRequest[3] == "PanelName")

                {
                    VariableMultipleResponse response = new VariableMultipleResponse();
                    response.Tag = Tag;
                    response.Success = true;
                    response.ErrorCode = Error.Success;

                    response.Append((byte)4); // number of variables

                    response.Append((byte)Error.Success);
                    response.AppendWide(Apprequest);

                    response.Append((byte)Error.Success);
                    response.AppendWide(LogPt ? "TRUE" : "FALSE");

                    response.Append((byte)Error.Success);
                    response.AppendWide(LaserTCP);

                    response.Append((byte)Error.Success);
                    response.AppendWide(PanelName);

                    _server.SendBytes(e.ConnectionId, response.InBytes);


                }
            }

            else if (readVariableRequest.Count == 2)
            {
                if (readVariableRequest[0] == "PING" &&
                    readVariableRequest[1] == "@PROXY_PORT")
                {
                    VariableMultipleResponse response = new VariableMultipleResponse();
                    response.Tag = Tag;
                    response.Success = true;
                    response.ErrorCode = Error.Success;
                    response.Append((byte)2); // number of variables
                    response.Append((byte)Error.Success);
                    response.AppendWide("PONG");
                    response.Append((byte)Error.Success);
                    response.AppendWide("7000");

                    Thread.Sleep(10); // simulate some processing delay
                    _server.SendBytes(e.ConnectionId, response.InBytes);
                }
            }

            else
            {
                // handle other requests or send an error response
                VariableMultipleResponse response = new VariableMultipleResponse();
                response.Tag = Tag;
                response.Success = true;
                response.ErrorCode = Error.Success;
                response.Append((byte)readVariableRequest.Count); // no variables
                string testString = "ThisIsASuperLongStringMeantForTestingAndNoMoreDoNeverUseItForOtherPourpuses";
                for (int i = 0; i < readVariableRequest.Count; i++)
                {
                    try
                    {
                        string varName = PanelName[i].ToString();
                        response.Append((byte)Error.Success);
                        response.AppendWide(varName);

                    }
                    catch (Exception ex)
                    {
                        string varName = "";
                        response.Append((byte)Error.Memory);
                        response.AppendWide(varName);
                    }

                }
                Thread.Sleep(10); // simulate some processing delay
                _server.SendBytes(e.ConnectionId, response.InBytes);
            }

        }
        #endregion
    }
}
