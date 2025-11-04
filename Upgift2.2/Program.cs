using System; 
namespace Upgift22
{
    class program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Elin och Alma hoppade längdhopp");
            Console.WriteLine("Hur lång hoppade Elin? (Meter): ");
            int Elin = int.Parse(Console.ReadLine());
            Console.WriteLine("Hur lång hoppade Alma? (Meter): ");
            int Alma = int.Parse(Console.ReadLine());
            Console.Write("Elin hoppade ");
            Console.Write(Elin - Alma);
            Console.Write(" meter än Alma");
        }
        
    }
}

