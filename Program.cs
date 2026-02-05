using System.Drawing;

namespace Week2ChallengeQ4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //getting user input **************************************************************************************************************************************************************************************
            Console.WriteLine("Enter your roll number: ");
            int rollNumber = int.Parse(Console.ReadLine());
            Console.Clear();
            Console.WriteLine("Enter your name: ");
            string name = Console.ReadLine();
            Console.Clear();
            Console.WriteLine("Enter your math class grade: ");
            int mark1 = int.Parse(Console.ReadLine());
            Console.Clear();

            while (mark1 < 0 || mark1 > 100)
            {
                Console.WriteLine("Grade must be between 0 and 100. Please re-enter:");
                mark1 = int.Parse(Console.ReadLine());
            }
            Console.Clear();
            Console.WriteLine("Enter your science class grade: ");
            int mark2 = int.Parse(Console.ReadLine());
            while (mark2 < 0 || mark2 > 100)
            {
                Console.WriteLine("Grade must be between 0 and 100. Please re-enter:");
                mark2 = int.Parse(Console.ReadLine());
            }
            Console.Clear();
            Console.WriteLine("Enter your english class grade: ");
            int mark3 = int.Parse(Console.ReadLine());
            while (mark3 < 0 || mark3 > 100)
            {
                Console.WriteLine("Grade must be between 0 and 100. Please re-enter:");
                mark3 = int.Parse(Console.ReadLine());
            }



            //doing math**************************************************************************************************************************************************************************************
            double total = mark1 + mark2 + mark3;
            double percentage = (total / 300) * 100;
            string division;
            Console.Clear();
            if (percentage >= 60)
            {
                 division = "First";
                Console.ForegroundColor = ConsoleColor.Green;
            }
            else if (percentage >= 45)
            {
                 division = "Second";
                Console.ForegroundColor = ConsoleColor.Yellow;
            }
            else if (percentage >= 33)
            {
                 division = "Third";
                Console.ForegroundColor = ConsoleColor.DarkYellow;
            }
            else
            {
                 division = "Failed";
                Console.ForegroundColor = ConsoleColor.Red;
            }


            //output********************************************************************************************************************************************************************************************
            Console.WriteLine($"Name of student: {name}");
            Console.WriteLine($"Student ID: {rollNumber}");
            Console.WriteLine("============= Student Grade Results =============");
            Console.WriteLine($"Math: {mark1}");
            Console.WriteLine($"Science: {mark2}");
            Console.WriteLine($"English: {mark3}");
            Console.WriteLine($"Out of 300 possible points {name} received {total} points");
            Console.WriteLine($"Percentage {percentage:F2}");
            Console.WriteLine($"Student Division: {division}");

            Console.ResetColor();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
            
        }
    }
}
