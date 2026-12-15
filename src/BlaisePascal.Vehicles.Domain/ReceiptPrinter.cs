using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace BlaisePascal.Vehicles.Domain
{
    public class ReceiptPrinter
    {
        public string EstablishmentName { get; private set; }
        public ReceiptPrinter(string establishmentName)
        {
            if (string.IsNullOrWhiteSpace(establishmentName))
                throw new ArgumentException("Error: Establishment name mustn't be empty or blank.");
        }

        public virtual string PrintReceipt(double money, int productQty)
        {
            return $"{EstablishmentName}: You spent {money} € and bought {productQty} products."; ;
        }
    }
}
