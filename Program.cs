using System;
using System.Diagnostics.Metrics;
using System.Text;
namespace ExerciciFucions
{
    public class Exercicis
    {
        public static void Main()
        {
            const string MsgInput = "Enter the numbers : ";

            const string MsgErrorInput = "Error: Incorrect format";
            const string MsgOkEven = "result of even positions: {0} ";
            const string MsgOkOdd = "result of odd positions: {0} ";
            const string MsgNumMaxMin = "higher number: {0}, lower number {1}";

            string userNum = "";
            char[] numSeq = new char[userNum.Length];
            int[] userSeqConvert;
            int numMax = 0;
            int numMin = 0;
            int resultEven = 0;
            int resultOdd = 0;
            bool isValid = true;
            do
            {
                try
                {

                    Console.WriteLine(MsgInput);
                    userNum = Console.ReadLine();

                    userSeqConvert = new int[userNum.Length];
                    numSeq = userNum.ToCharArray();

                    for (int i = 0; i < numSeq.Length; i++)
                    {
                        userSeqConvert[i] = Convert.ToInt32(numSeq[i].ToString());
                    }

                    OperationsNumbers(userSeqConvert, out resultEven, out resultOdd);
                    Console.WriteLine(MsgOkEven, resultEven);
                    Console.WriteLine(MsgOkOdd, resultOdd);
                    numMax = ShowNumberMax(userSeqConvert);
                    numMin = ShowNumberMin(userSeqConvert);
                    Console.WriteLine(MsgNumMaxMin, numMax, numMin);
                    isValid = false;
                }
                catch (FormatException)
                {
                    Console.WriteLine(MsgErrorInput);
                    isValid = true;
                }
            } while (isValid);
        }

  
            public static void OperationsNumbers(int[] userSeqConvert, out int resultEven, out int resultOdd)
            {
                resultEven = 0;
                resultOdd = 1;
                int position = 0; 

                for (int i = 0; i < userSeqConvert.Length; i++)
                {
                    position = i + 1;

                    if (position % 2 == 0)  
                    {
                        resultEven += userSeqConvert[i];
                    }
                    else                   
                    {
                        resultOdd *= userSeqConvert[i];
                    }
                }
            }
        
        public static int ShowNumberMax(int[] chainUser)
        {
            int numMax = 0;
            for (int i = 0; i < chainUser.Length - 1; i++)
            {
                if (numMax < chainUser[i])
                {
                    numMax = chainUser[i];
                }
            }
            return numMax;
        }
        public static int ShowNumberMin(int[] chainUser)
        {
            int numMin = chainUser[0];
            for (int i = 0; i < chainUser.Length; i++)
            {
                if (numMin > chainUser[i])
                {
                    numMin = chainUser[i];
                }
            }
            return numMin;
        }

    }
}