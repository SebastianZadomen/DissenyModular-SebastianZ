using System;
using System.Text;
namespace ExerciciFucions
{
    public class Exercicis
    {
       public static void Main()
        {
            const string MsgRangMin = "Enter your minimum number from the range: ";
            const string MsgRangMax = "Enter your maximum number from the range: ";
            const string MsgInputNumber = "Enter your number: ";
            const string MsgErrorInput = "Error: Incorrect format ";
            const string MsgResult = "Number within the range:";

            int rangMax = 0;
            int rangMin = 0;
            int userNum = 0;
            bool checkRange; 
            try
            {
                Console.WriteLine(MsgRangMin);
                rangMin = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine(MsgRangMax);
                rangMax = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine(MsgInputNumber);
                userNum = Convert.ToInt32(Console.ReadLine());


                checkRange = CheckNumberNatural(rangMin, rangMax, userNum);

                Console.WriteLine(MsgResult + checkRange );
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Incorrect format ");
            }
        }
        public static bool CheckNumberNatural(int rangMin, int rangMax, int userNum) => userNum >= rangMin && userNum <= rangMax ? true : false;

    }
}