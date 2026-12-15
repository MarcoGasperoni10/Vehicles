using BlaisePascal.Vehicles.Domain;

class Program
{
    public static void Main(string[] args)
    {
        ReceiptPrinter printer = new DetailedReceiptPrinter("Conad");
        Console.WriteLine(printer.PrintReceipt(27.5, 12));
    }
}
