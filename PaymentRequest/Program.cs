using MyApp.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentRequestApp
{
     class Program
    {
        static void Main(string[] args)
        {

            var sourceObj = new Source
            {
                Type = "id",
                Id = "src_11233"
            };

            var processingObj = new Processing
            {
                Aft = true
            };

            var recipientObj = new Recipient
            {
                First_Name = "Jo",
                Last_Name = "Smith",
                Account_Number = "075721111"
            };

            // Assign values from constants and objects
            var paymentRequest = new PaymentRequest
            {
                Amount = 12345,
                Currency = "GBP",
                Reference = "ORD-123A",
                Source = new Source { Type = "id", Id = "src_11233" },
                Payment_Type = "MOTO",
                Processing = new Processing { Aft = true },
                Recipient = new Recipient { First_Name = "Jo", Last_Name = "Smith", Account_Number = "075721111" },
                Processing_Channel_Id = "pc_"
            };


            // Serialize to JSON
            // Fix: use JsonConvert.SerializeObject which accepts a single object and returns a JSON string
            string json = JsonConvert.SerializeObject(paymentRequest);
            Console.WriteLine(json);
        }
    }
}
