using C3SharpInterface;
using C3SharpInterface.Requests;
using C3SharpInterface.Responses;
using System;
using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TcpSharp;


namespace DummyC3BridgeServer
{
    internal class Program
    {
        static ConcurrentDictionary<string, string> clients = new ConcurrentDictionary<string, string>(); // {connectionId: Ip address}
        static TcpSharp.TcpSharpSocketServer server = new TcpSharp.TcpSharpSocketServer(7002);

        static async Task Main(string[] args)
        {
            server.OnConnected += server_Onconnected;
            server.OnDisconnected += server_OnDisconnected;
            server.OnDataReceived += server_OnDataReceived;
            server.StartListening();
            Console.WriteLine("Server is listening to port 7002");
            await Task.Delay(Timeout.Infinite);
        }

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
            // decode the header and payload
            ushort Tag = (ushort)BinaryPrimitives.ReadInt16BigEndian(e.Data.AsSpan());
            ushort Length = (ushort)BinaryPrimitives.ReadInt16BigEndian(e.Data.AsSpan(2));
            Command msgType = (Command)e.Data[4];

            Request request = new Request();
            request.Tag = Tag;
            request.Type = msgType;
            Array.Copy(e.Data, 5, request.Payload, 0, Length -1);

            request.Size = Length - 1; // excluding the command byte

            Console.WriteLine($"Received message of type {msgType} with tag {Tag} and payload length {Length}");


            Response response = Response.CreateByType((byte)msgType);
            response.Tag = Tag;

            switch (msgType)
            {
                case Command.ReadVariableAscii:

                    //ReadVariableRequest readVariableRequest = request.As<ReadVariableRequest>();
                    response.AppendAscii("#CHARGE_OK"); // the string itself

                    response.Success = true;
                    response.ErrorCode = Error.Success;
                    break;
                
                    
                case Command.ReadVariable:
                    //ReadVariableRequest readVariableRequest = request.As<ReadVariableRequest>();

                    response.AppendWide("1");

                    response.Success = true;
                    response.ErrorCode = Error.Success;
                    break;
                

                case Command.ReadMultiple:

                    ReadMultipleRequest readVariableRequest = request.As<ReadMultipleRequest>();
                    if (
                            readVariableRequest.Count == 3 &&
                            readVariableRequest[0] == "Apprequest" && 
                            readVariableRequest[1] == "LogPt" && 
                            readVariableRequest[2] == "LaserTCP"
                        )
                    {
                        response.Append((byte)3);// number of variables


                        response.Append((byte)Error.Success); // Error code per variable
                        response.AppendWide("{X 1000, Y 2000, Z 3000, A 0, B 45, C 0, E1 0, E2 0, E3 0, E4 0, E5 0, E6 0, S 0, T 0}"); // $ACT_POS_MES -> E6POS

                        response.Append((byte)Error.Success); // Error code per variable
                        response.AppendWide("450"); // type of the second variable

                        response.Append((byte)Error.Success); // Error code per variable
                        response.AppendWide("TRUE"); // type of the third variable
                    }

                    response.Append((byte)2);// number of variables
                    response.Append((byte)Error.Success); // Error code per variable
                    response.AppendWide("PONG"); // type of the first variable
                    response.Append((byte)Error.Success); // Error code per variable
                    response.AppendWide("7000"); // type of the first variable

                    response.Success = true;
                    response.ErrorCode = Error.Success;
                    break;
                
                default:

                break;
            }
            server.SendBytes(e.ConnectionId, response.InBytes);
        }
    }
}
