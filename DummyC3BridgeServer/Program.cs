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

            //Request request = new Request();
            //request.Tag = Tag;
            //request.Type = msgType;
            //request.Payload = e.Data.Skip(5).ToArray();

            Console.WriteLine($"Received message of type {msgType} with tag {Tag} and payload length {Length}");

            Byte[] answerBytes;

            Response response = Response.CreateByType((byte)msgType);
            response.Tag = Tag;

            switch (msgType)
            {
                case Command.ReadVariableAscii:
                
                    // Answer with a dummy value
                    answerBytes = new byte[]{ 0x01, 0x00, 0x00, 0x10, 0x00, 0x00, 0x0A, 0x23, 0x43, 0x48, 0x41, 0x52, 0x47, 0x45, 0x5F, 0x4F, 0x4b, 0x00, 0x01, 0x01 };

                    //response.Append((UInt16)10); // length of the string
                    response.AppendAscii("#CHARGE_OK"); // the string itself

                    response.Success = true;
                    response.ErrorCode = Error.Success;
                    break;
                
                    
                case Command.ReadVariable:
                
                    // Answer with a dummy value
                     answerBytes = new byte[]{ 0x02, 0x00, 0x00, 0x08, 0x04, 0x00, 0x01, 0x31, 0x00, 0x00, 0x01, 0x01 };
                    response.AppendWide("1");

                    response.Success = true;
                    response.ErrorCode = Error.Success;
                    break;
                

                case Command.ReadMultiple:
                
                    answerBytes = new byte[]{   0x04, 0x00, 0x00, 0x1B, 0x06, 0x02, 0x01, 0x00, 0x04, 0x50, 0x00, 0x4F, 0x00, 0x4E, 0x00, 0x47,
                                                0x00, 0x01, 0x00, 0x04, 0x37, 0x00, 0x30, 0x00, 0x30, 0x00, 0x30, 0x00, 0x00, 0x01, 0x01};

                    response.Append((byte)2);// number of variables
                    response.Append((byte)Error.Success); // Error code per variable
                    response.AppendWide("PONG"); // type of the first variable
                    response.Append((byte)Error.Success); // Error code per variable
                    response.AppendWide("7000"); // type of the first variable

                    response.Success = true;
                    response.ErrorCode = Error.Success;
                    break;
                
                default:
                    answerBytes = new byte[]{ 0x00, 0x00, 0x00, 0x03, 0x00, 0x00, 0x00};
                break;
            }
            server.SendBytes(e.ConnectionId, response.InBytes);
        }
    }
}
