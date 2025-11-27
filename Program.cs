using System;
using System.Diagnostics.Metrics;
using System.Text;
namespace ExerciciFucions
{
    public class Exercicis
    {
        public static void Main()
        {
            const string MsgMenu =
                "Conversion\n1: Celsius a Fahrenheit\n2: Fahrenheit a Celsius\n3: Celsius a Kelvin\n0: Salir";
            const string MsgInputNumber = "Enter your number: ";
            const string MsgErrorInput = "Error: Incorrect format";
            const string MsgOptionError = "Enter the correct option";
            const string MsgBye = "Bye";

            try
            {
                int option;

                do
                {
                    Console.WriteLine(MsgMenu);
                    option = Convert.ToInt32(Console.ReadLine());

                    if (option < 0 || option > 3)
                    {
                        Console.WriteLine(MsgOptionError);

                    }
                    else if (option == 0)
                    {
                        Console.WriteLine(MsgBye);
                    }
                    else
                    { 
                    Console.WriteLine(MsgInputNumber);
                    float userNum = Convert.ToSingle(Console.ReadLine());

                    float result = CalcTemperature(option, userNum);
                    Console.WriteLine($"Conversion is: {result}\n");
                    }

                } while (option != 0);
            }
            catch (FormatException)
            {
                Console.WriteLine(MsgErrorInput);
            }
        }

        public static float CalcTemperature(int option, float userNum)
        {
            float result = 0;
            switch (option)
            {
                case 1:
                    result = (userNum * 9f / 5f) + 32;
                    return result;

                case 2:
                    result = (userNum - 32) * 5f / 9F;
                    return result;

                case 3:
                    result = userNum + 273.15f;
                    return result;
            }
            return 0;
        }
    
    }
}