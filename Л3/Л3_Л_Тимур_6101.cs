using System;
using System.Diagnostics;

namespace labtwo
{
    class Program
    {
        static readonly string Line30 = new string('=', 30);
        const int MaxDisplaySize = 10; 

        static int ReadIntNum()
        {
            int num;
            while (!int.TryParse(Console.ReadLine(), out num))
            {
                Console.WriteLine("Ошибка: Введено неверное значение(нечитаемые спецсимволы).");
                Console.Write("Пожалуйста, повторите ввод числа: ");
            }
            return num;
        }

        static double ReadDoubleNum()
        {
            double parameter;
            while (!double.TryParse(Console.ReadLine(), out parameter))
            {
                Console.WriteLine("Ошибка: Введено неверное значение(нечитаемые спецсимволы).");
                Console.Write("Пожалуйста, повторите ввод числа(с точностью до 2 знаков после запятой): ");
            }
            return parameter;
        }

        static int GreaterThanZeroInt()
        {
            int moreZero = ReadIntNum();
            while (moreZero <= 0)
            {
                Console.WriteLine("Ошибка: Значение меньше или ровно нулю.");
                Console.Write("Пожалуйста, повторите ввод числа: ");
                moreZero = ReadIntNum();
            }
            return moreZero;
        }

        static double CalculateFunction(double a, double b)
        {
            return Math.Sqrt(a * b);
        }

        static void PlayGuessing(double mathFunction)
        {
            int attempts = 3;
            bool isWon = false; 
            while (!isWon && attempts > 0)
            {
                Console.WriteLine(Line30);
                Console.WriteLine("Введите предполагаемое число с точностью \n до 2 знаков после запятой");
                double userAnswer = ReadDoubleNum();

                if (Math.Round(userAnswer, 2) == Math.Round(mathFunction, 2))
                {
                    Console.WriteLine("Вы угадали! Поздравляю!");
                    isWon = true; 
                }
                else
                {
                    attempts -= 1;
                    if (attempts > 0)
                    {
                        Console.WriteLine("\nВы не угадали! Повторите попытку.");
                        Console.WriteLine($"\nОсталось попыток: {attempts}");
                    }
                    else
                    {
                        Console.WriteLine("Попытки закончились! Вы проиграли!");
                        Console.WriteLine($"Правильный ответ: {Math.Round(mathFunction, 2)}");
                        Console.WriteLine("Нажмите, чтобы продолжить...");
                        Console.ReadKey();
                    }
                }
            }
        }

        static void GamePlay()
        {
            Console.WriteLine(Line30);
            double mathFunction = 0;
            bool isOdzCorrect = false;

            while (!isOdzCorrect)
            {
                Console.WriteLine("Введите параметр A");
                double a = ReadDoubleNum();
                Console.WriteLine("Введите параметр B");
                double b = ReadDoubleNum();

                if (a * b < 0)
                {
                    Console.WriteLine("Нарушено ОДЗ - произведение < 0. Повторите попытку ввода.");
                }
                else
                {
                    mathFunction = CalculateFunction(a, b); 
                    isOdzCorrect = true; 
                }
            }

            PlayGuessing(mathFunction);
        }

        //об авторе
        static void ShowAuthor()
        {
            Console.WriteLine(Line30);
            Console.WriteLine("===информация об авторе===\n");
            Console.WriteLine(" Автор : Тимур Л. \n Группа : 6101-090301D.");
            Console.WriteLine(Line30 + "\n");
        }

        //выход из программы
        static bool UserExit()
        {
            bool isCheckOut = true;         
            bool isUserExitRequested = false;

            while (isCheckOut)
            {
                Console.Write("Вы действительно хотите выйти [y/N]? : ");
                string otvet = Console.ReadLine() ?? "";

                if (otvet == "д" || otvet == "Д" || otvet == "Y" || otvet == "y")
                {
                    isCheckOut = false;
                    isUserExitRequested = true;
                }
                else if (otvet == "н" || otvet == "Н" || otvet == "N" || otvet == "n")
                {
                    isCheckOut = false;
                    isUserExitRequested = false;
                }
                else
                {
                    Console.WriteLine("Ошибка. Введен неверный параметр - нечитаемые спецсимволы. Подсказка: [y - yeah / N - No].");
                }
            }
            return isUserExitRequested;
        }
        
        //заполнение массива
        static int[] GenerateRandomArray(int size)
        {
            int[] array = new int[size];
            Random rand = new Random();
            for (int i = 0; i < size; i++)
            {
                array[i] = rand.Next(-100, 101);
            }
            return array;
        }

        //клонирование массива
        static int[] CloneArray(int[] sourceArray)
        {
            return (int[])sourceArray.Clone();
        }

        //вывод массива на экран
          static void PrintArray(int[] array)
        {
            foreach (int item in array)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();
        }

        // Сортировка вставками
        static int[] SortInst(int[] array)
        {
            for (int i = 1; i < array.Length; i++)
            {
                int key = array[i];
                int j = i - 1;
                while (j >= 0 && array[j] > key)
                {
                    array[j + 1] = array[j];
                    j--;
                }
                array[j + 1] = key;
            }
            return array;
        }
        static void SortArray()
        {
            Console.WriteLine(Line30);
            Console.WriteLine("Введите размерность массива: ");
            int size = GreaterThanZeroInt();

            int[] array = GenerateRandomArray(size);
            int[] arrayGnome = CloneArray(array);
            int[] arrayInst = CloneArray(array);

            Stopwatch timerGnome = Stopwatch.StartNew();
            arrayGnome = GnomeSort(arrayGnome);
            timerGnome.Stop();

            Stopwatch timerInst = Stopwatch.StartNew();
            arrayInst = SortInst(arrayInst);
            timerInst.Stop();

            if (size <= MaxDisplaySize)
            {
                Console.WriteLine("Исходный массив: ");
                PrintArray(array);

                Console.WriteLine("\nОтсортированный массив методом гномьей сортировки: ");
                PrintArray(arrayGnome);
                
                Console.WriteLine("\nОтсортированный массив методом сортировки вставками: ");
                PrintArray(arrayInst);
            }
            else
            {

                Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10");
            }
            Console.WriteLine($"\nВремя гномьей сортировки: {timerGnome.ElapsedMilliseconds} мс");
            Console.WriteLine($"Время сортировки вставками: {timerInst.ElapsedMilliseconds} мс");
        }
        // Гномья сортировка
        static int[] GnomeSort(int[] array)
        {
            int index = 0;
            while (index < array.Length)
            {
                if (index == 0 || array[index - 1] <= array[index])
                {
                    index++;
                }
                else
                {
                    int temp = array[index];
                    array[index] = array[index - 1];
                    array[index - 1] = temp;
                    index--;
                }
            }
            return array;
        }

        // Главное меню пользователя
        static void Main()
        {
            bool isRunning = true;
            while (isRunning)
            {
                Console.WriteLine(Line30);
                Console.WriteLine("1. Отгадай ответ.");
                Console.WriteLine("2. Об авторе");
                Console.WriteLine("3. Сортировка массива");
                Console.WriteLine("4. Выход\n");
                Console.WriteLine(Line30);
                Console.Write("\nВыберите пункт меню: ");

                int userInt = ReadIntNum();
                Console.WriteLine($"Вы выбрали пункт: {userInt}");

                switch (userInt)
                {
                    case 1:
                        Console.WriteLine("Игра <Угадайка>");
                        GamePlay();
                        break;
                    case 2:
                        ShowAuthor();
                        break;
                    case 3:
                        Console.WriteLine("Сортировка массива");
                        SortArray();
                        break;
                    case 4:
                        if (UserExit())
                        {
                            isRunning = false;
                        }
                        break;
                    default:
                        Console.WriteLine("Ошибка. Ввод недопустимого значения(нечитаемые спецсимволы).");
                        Console.ReadKey();
                        break;

                }
            }
        }
        

    }
}
