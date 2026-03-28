using Modul4_103022400084;

class Program {
    static void Main(string[] args)
    {
        KodePaket kodePaket = new KodePaket();
        Console.WriteLine(kodePaket.GetKodePaket("Premium"));
        Console.WriteLine(kodePaket.GetKodePaket("Traveler"));
    }
}
