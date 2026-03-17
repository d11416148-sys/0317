using static System.Net.Mime.MediaTypeNames;

namespace class_0317_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Test joe,tom,mary;
            mary = new Test();
            joe = new Test();

            joe.mid = 80;
            joe.final = 90;

            mary.mid = 60;
            mary.final = 20;

            Console.WriteLine("joe" + joe.GetAvg());
            tom = joe;
            Console.WriteLine("tom" + joe.GetAvg());
            joe.SetGrade(99, 100);
            Console.WriteLine("tom" + joe.GetAvg());

        }
    }
}
