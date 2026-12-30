using System;

class Program
{
    static void Main()
    {
        int battery = 100;
        int distanceToBase = 60;
        int dayCount = 1;

        while (true)
        {
            Console.WriteLine($"\nДень {dayCount} | Заряд: {battery}% | Осталось ехать: {distanceToBase} км");
            Console.WriteLine("1 - Ехать дальше");
            Console.WriteLine("2 - Зарядить батарею");
            Console.WriteLine("3 - Выход");
            Console.Write("Выберите действие: ");

            try
            {
                int command = Convert.ToInt32(Console.ReadLine());

                if (command == 1)
                {
                    Console.Write("Есть песчаная буря? (yes/no): ");
                    string storm = Console.ReadLine().ToLower();

                    Console.Write("Включить ускорение? (yes/no): ");
                    string turbo = Console.ReadLine().ToLower();

                    if (storm == "no")
                    {
                        if (turbo == "no")
                        {
                            distanceToBase -= 15;
                            battery -= 20;
                            Console.WriteLine("Едем в обычном режиме: -15 км, -20% заряда.");
                        }
                        else
                        {
                            distanceToBase -= 30;
                            battery -= 50;
                            Console.WriteLine("Едем с ускорением: -30 км, -50% заряда.");
                        }
                    }
                    else if (storm == "yes")
                    {
                        if (turbo == "no")
                        {
                            distanceToBase -= 5;
                            battery -= 25;
                            Console.WriteLine("Буря, едем медленно: -5 км, -25% заряда.");
                        }
                        else
                        {
                            distanceToBase -= 2;
                            battery -= 60;
                            Console.WriteLine("Застряли в песке из-за ускорения в бурю: -2 км, -60% заряда.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Нужно ввести yes или no.");
                        continue;
                    }

                    if (distanceToBase < 0)
                    {
                        distanceToBase = 0;
                    }
                    dayCount++;
                }
                else if (command == 2)
                {
                    Console.Write("На сколько часов поставить на зарядку?: ");
                    int hours = Convert.ToInt32(Console.ReadLine());

                    for (int h = 1; h <= hours; h++)
                    {
                        battery += 8;
                        if (battery >= 100)
                        {
                            battery = 100;
                            Console.WriteLine($"Зарядился до 100% на {h}-м часу.");
                            break;
                        }
                        Console.WriteLine($"Час {h}: заряд {battery}%");
                    }
                    dayCount++;
                }
                else if (command == 3)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Нет такого пункта.");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: нужно вводить число.");
            }

            if (battery <= 0 && distanceToBase > 0)
            {
                Console.WriteLine("\nБатарея села, марсоход не доехал до базы.");
                break;
            }

            if (distanceToBase <= 0)
            {
                Console.WriteLine("\nМарсоход добрался до базы!");
                break;
            }
        }
    }
}

