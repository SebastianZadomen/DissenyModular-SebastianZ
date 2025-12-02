using System;
using System.Diagnostics.Metrics;
using System.Text;
namespace ExerciciFucions
{
    public class Exercicis
    {
        public static void Main()
        {
            const string MsgInput = "Enter the number: ";

            const string MsgErrorInput = "Error: Incorrect format";
            const string MsgNumPrime = "Your number is prime";

            int userNum = 0;
            string resultDescom = "";
            bool isValid = true;
            bool checkPrime;
            do
            {
                try
                {

                    Console.WriteLine(MsgInput);
                    userNum = Convert.ToInt32(Console.ReadLine());
                    checkPrime = CheckNumPrim(userNum);
                    if (checkPrime)
                    {
                        DescomposicionFactorial(userNum);
                    }
                    else
                    {
                        Console.WriteLine(MsgNumPrime);
                    }
                        isValid = false;

                }
                catch (FormatException)
                {
                    Console.WriteLine(MsgErrorInput);
                    isValid = true;
                }
            } while (isValid);
        }
        public static void DescomposicionFactorial(int userNum)
        {
            int factorial = 0;
            int numPrim = 0;
            string result = "";

            for (int i = 2; i <= userNum ; i++)
            {  
                    if (userNum % i == 0)
                    {
                        for (int j = 1; userNum % i == 0; j++)
                        {
                            factorial++;
                            userNum /= i;
                        }

                        result = result + i.ToString() + '^' + factorial + " ";
                        factorial = 0;
                        numPrim++;

                    }
            }
        
                Console.WriteLine(result);
            
        }
        public static bool CheckNumPrim(int userNum)
        {
            int count = 0 ;
            for (int i = 1; i <= userNum; i++)
            {
                if (userNum % i == 0)
                {
                    count++;
                }
            }
            if (count > 2)
            {
                return true;
            }
            else 
            {
                return false;
            }
        }

    }
}