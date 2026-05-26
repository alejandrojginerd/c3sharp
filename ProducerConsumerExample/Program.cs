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

namespace ProducerConsumerExample
{
    internal class Program
    {
        private static readonly BlockingCollection<Response> _queue = new BlockingCollection<Response>(boundedCapacity: 100);
        private static readonly SyncClient syncClient = new SyncClient();
        private static readonly CancellationTokenSource _cts = new CancellationTokenSource();

        private static void ProducerThread()
        {
            Random rnd = new Random();
            ReadMultipleRequest request = new ReadMultipleRequest();
            request.Add("$POS_ACT_MES");
            request.Add("LaserDistance");
            request.Add("LogPt");

            try
            {
                for (int i = 0; i < 100; i++)
                {
                    request.Tag = (ushort)i;
                    Response response = syncClient.SendRequest(request);
                    _queue.Add(response);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Producer error: " + ex.Message);
                _cts.Cancel();
            }
            finally
            {
                _queue.CompleteAdding();
            }
        }

        private static void ConsumerThread()
        {
            try
            {
                foreach (Response response in _queue.GetConsumingEnumerable(_cts.Token))
                {

                    // Cast to response specific
                    Console.WriteLine($"Response: {response.Tag}");
                    VariableMultipleResponse varResponse = new VariableMultipleResponse();
                    varResponse.Parse(response.Payload,0,response.Size);
                    varResponse.Success = response.Success;
                    varResponse.ErrorCode = response.ErrorCode;

                    if (varResponse.Valid)
                    {
                        for (int i = 0; i < varResponse.Count; i++)
                        {
                            Console.Write($"  Value {i}: {varResponse[i]}  ");
                        }
                    }
                    Console.WriteLine();
                    Thread.Sleep(100);
                }
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Consumer cancelled due to producer error.");
            }
        }

        static void Main(string[] args)
        {
            syncClient.ConnectToHost(IPAddress.Parse(args.Length > 0 ? args[0] : "127.0.0.1"), 7002);

            Thread producer = new Thread(ProducerThread);
            Thread consumer = new Thread(ConsumerThread);

            consumer.Start();
            producer.Start();

            producer.Join();
            consumer.Join();

            syncClient.AbortConnection();
            Console.WriteLine("Done. Press any key to exit...");
            Console.ReadKey();
        }
    }
}
