namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Test joe, tom, marry;

            joe = new Test();
            marry = new Test();

            joe.Mid = 80;
            joe.Final = 90;


            marry.Mid = 60;
            marry.Final = 66;

            Console.WriteLine("Joe " + joe.GetAvg());
            tom = joe;

            joe.SetGrade(99, 100);

            Console.WriteLine("Tom" + tom.GetAvg());
        }
    }
}
