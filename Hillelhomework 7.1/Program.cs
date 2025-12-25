using static System.Net.Mime.MediaTypeNames;

namespace CsharpLight
{
    internal class Programm
    {
        static void Main(string[] args)
        {
            bool isSame;
            isSame = false;


            string name;
            string secondName;
            Console.WriteLine("Enter your name:");
            name = Console.ReadLine();

            Console.WriteLine("Enter your second name:");
            secondName = Console.ReadLine();
            isSame = secondName.StartsWith(name);

            if (isSame)
            {
                Console.WriteLine("The surname begins with the same letter as the first name.");
            }
            else
            {
                Console.WriteLine("The surname does not begin with the same letter as the first name.");
            }

        }
    }
}