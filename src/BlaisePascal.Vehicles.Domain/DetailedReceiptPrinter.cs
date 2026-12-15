using System;
using System.Collections.Generic;
using System.Text;

namespace BlaisePascal.Vehicles.Domain
{
    public class DetailedReceiptPrinter : ReceiptPrinter
    {
        public DateTime TimeOfPurchase { get; private set; }
        public DetailedReceiptPrinter(string establishmentName) : base(establishmentName)
        {
            TimeOfPurchase = DateTime.UtcNow;
        }

        public string PrintDetailedReceipt(double money, string[] products)
        {
            string receipt = $"""
                {EstablishmentName.ToUpper()}
                Products bought:
                """;
            for (int i = 0; i < products.Length; i++)
            {
                receipt += $"{Environment.NewLine}{products[i]}";
            }
            receipt += $"""

                Product amount: {products.Length}
                Total cost: {money} €
                Thank you for shopping at {EstablishmentName},
                please come again!
                """;
            
            return receipt;
        }
    }
}
