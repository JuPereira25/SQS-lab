using System;
using System.Collections;
using Amazon;
using Amazon.SQS;
using Amazon.SQS.Model;

namespace SQS.Producer
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Sending a message");

            var client = new AmazonSQSClient(RegionEndpoint.USEast2);
            var request = new SendMessageRequest
            {
                QueueUrl = "SuaUrlAqui", // Substitua pela URL da sua fila
                MessageBody = "Testing 123"  
            };

            await client.SendMessageAsync(request);
        }
    }
}


