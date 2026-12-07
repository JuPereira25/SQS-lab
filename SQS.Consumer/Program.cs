using System;
using System.Collections;
using Amazon;
using Amazon.SQS;
using Amazon.SQS.Model;
using System.Collections.Generic;

namespace SQS.Consumer
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("receiving a message");

            var client = new AmazonSQSClient(RegionEndpoint.USEast2);
            var request = new ReceiveMessageRequest
            {
                QueueUrl = "SuaUrlAqui", // Substitua pela URL da sua fila
            };

            while (true)
            {
                var response = await client.ReceiveMessageAsync(request);
                
                foreach(var message in response.Messages ?? new List<Message>())
                {
                    Console.WriteLine(message.Body);
                    await client.DeleteMessageAsync("SuaUrlAqui", message.ReceiptHandle); // Substitua pela URL da sua fila
                }
            }
        }
    }
}


