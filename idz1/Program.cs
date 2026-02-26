using System.Diagnostics.Metrics;
using System.Reflection;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace idz1
{
    internal class Program
    {
        /// <summary>
        /// Проверка ввода пользователя
        /// </summary>
        /// <returns></returns>
        public static int CheckUserEnter()
        {
            int userNumber = -1;
            for (int i = 0; i < 3; i++)
            {
                if (!int.TryParse(Console.ReadLine(), out userNumber)
                    || userNumber > 100 || userNumber < 1)
                {
                    Console.WriteLine("Input number from [1;100]");
                }
                else
                {
                    break;

                }
                if (i == 2)
                {
                    Console.WriteLine("You are stupid!!!!!!!!!!!!!!!!!!!");
                    return -1;
                }
            }
            return userNumber;
        }
        /// <summary>
        /// Проверка на то, угадалли пользователь число
        /// </summary>
        /// <param name="userNumber"></param>
        /// <param name="number"></param>
        /// <returns></returns>
        public static bool CheckTheGuesing(int userNumber, int number)
        {
            if (userNumber > number)
            {
                Console.WriteLine("Your number is greater");
                return false;
            }
                
            else if (userNumber < number)
            {
                Console.WriteLine("Your number is less");
                return false;
            }
                
            else
            {
                Console.WriteLine("You are win!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
                return true;
            }
        }
        /// <summary>
        /// Подсчет статистики
        /// </summary>
        /// <param name="min"></param>
        /// <param name="max"></param>
        /// <param name="counter"></param>
        /// <param name="count"></param>
        /// <param name="countGame"></param>
        public static void CountStatistics(ref int min,ref int max, int counter,ref int count,ref int countGame)
        {
            if (min == 0 || min > counter) min = counter;
            max = max < counter ? counter : max;
            count += counter;
            countGame++;
        }

        /// <summary>
        /// Генерация случайного числа
        /// </summary>
        /// <param name="rnd"></param>
        /// <returns></returns>
        public static int RandomNumber(Random rnd)
        {
            return rnd.Next(1, 100);
        }
        static void Main(string[] args)
        {
            int min = 0, max = 0, count = 0, countGame = 0;
            char answer = 'Y';


            Random rnd = new Random();

            do
            {
                int counter = 0;
                int number = RandomNumber(rnd);

                Console.WriteLine("The guess number?");

                while (true)
                {
                    counter++;
                    int userNumber = 0;
                    Console.WriteLine("Input number from [1;100]");
                    userNumber = CheckUserEnter();
                    if (userNumber == -1)
                    {
                        return;
                    }
                    if(CheckTheGuesing(userNumber, number))
                    {
                        CountStatistics(ref min, ref max, counter, ref count, ref countGame);
                        break;
                    }                    
                }
                Console.WriteLine("Do you want play? (Y/N)");
                answer = Convert.ToChar(Console.Read());
            } while (answer == 'Y');
            Console.WriteLine($"min = {min} max = {max} avg = {(double)count / countGame}");

        }
    }
}
