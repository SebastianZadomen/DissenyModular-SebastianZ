using System;
using System.Diagnostics.Metrics;
using System.Text;
namespace ExerciciFucions
{
    public class Exercicis
    {
        public static void Main()
        {
            const string MsgInputMin = "Enter the minutes: ";
            const string MsgInputHour = "Enter the hour: ";

            const string MsgErrorInput = "Error: Incorrect format";
            const string MsgErrorRang= "The time entered does not meet the correct format";
            float pay = 0;
            int min = 0;
            int hour = 0;


            try
            {
                Console.WriteLine(MsgInputHour);
                hour = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine(MsgInputMin);
                min = Convert.ToInt32(Console.ReadLine());

                if (hour >= 0 && min >= 0 && min <= 59)
                {
                    pay = CalcTime(min, hour);

                    Console.WriteLine(pay);
                }
                else 
                {
                    Console.WriteLine(MsgErrorRang);
                }
            }
            catch (FormatException)
            {
                Console.WriteLine(MsgErrorInput);
            }
        }

        public static float CalcTime(int min, int hour)
        {
            float result = 0;

            if (hour <= 1 && min < 59)
            {
                if (hour == 0 || min <= 60)
                {
                    result = (float)min * 0.059f;
                }
                else
                {
                    result = 3.50f;

                }
            }
            else if (hour >= 2 && min <= 60 )
            {
                if (hour <= 5 && min <= 59  )
                {
                    hour = hour * 60;
                    result = ((float)hour + (float)min) * 0.033f;
                }
                else
                {
                    hour = hour * 60;
                    result = ((float)hour + (float)min) * 0.016f;

                }


            }
        
                return result;
        }
    
    }
}