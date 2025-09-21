using System.ComponentModel.Design;

namespace lab2_homework_Шишкин
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1 задача
            Console.WriteLine("Введите число:");
            int evennumber = int.Parse(Console.ReadLine());
            if (evennumber % 2 == 0)
            {
                Console.WriteLine($"число {evennumber} четное");
            }
            else
            {
                Console.WriteLine($"число {evennumber} нечетное");
            }

            // 2 задача
            Console.WriteLine("Введите пароль:");
            string pass1 = Console.ReadLine();
            Console.WriteLine("Повторите пароль");
            string pass2 = Console.ReadLine();

            if (pass1 == pass2)
            {
                Console.WriteLine("Пароль принят");
            }
            else
            {
                Console.WriteLine("Пароль не принят");
            }

            // задача 3
            Console.WriteLine("Введите число");
            int num = int.Parse(Console.ReadLine());
            int f = num / 1000;
            int s = (num / 100) % 10;
            int t = (num / 10) % 10;
            int o = num % 10;

            if (f + o == s - t)
            {
                Console.WriteLine("да");
            }
            else
            {
                Console.WriteLine("нет");
            }

            // задача 4
            Console.WriteLine("Введите ваш возраст");
            int age = int.Parse(Console.ReadLine());

            if (age >= 18)
            {
                Console.WriteLine("Доступ разрещен");
            }
            else
            {
                Console.WriteLine("Доступ запрещен");
            }

            // задача 5
            Console.WriteLine("Введите первое число");
            int number1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Введите второе число");
            int number2 = int.Parse(Console.ReadLine());

            if (number1 < number2)
            {
                Console.WriteLine(number1);
            }
            else
            {
                Console.WriteLine(number2);
            }

            // задача 6
            Console.WriteLine("Введите первое число:");
            double num1 = double.Parse(Console.ReadLine());
            Console.WriteLine("Введите второе число");
            double num2 = double.Parse(Console.ReadLine());
            Console.WriteLine("Ввдеите операцию (+,-,*,/)");
            string operation = Console.ReadLine();

            if (operation == "+")
            {
                double result = num1 + num2;
                Console.WriteLine($"{num1} + {num2}  = {result}");
            }
            else if (operation == "-")
            {
                double result = num1 - num2;
                Console.WriteLine($"{num1} - {num2} = {result}");
            }
            else if (operation == "*")
            {
                double result = num1 * num2;
                Console.WriteLine($"{num1} * {num2} = {result}");
            }
            else if (operation == "/")
            {
                if (num2 != 0)
                {
                    double result = num1 / num2;
                    Console.WriteLine($"{num1} / {num2} = {result}");
                }
                else
                {
                    Console.WriteLine("Ошибка, деление на ноль");
                }
            }

            // задача 7
            Console.WriteLine("Введите номер дня  1 до 7");
            int day = int.Parse(Console.ReadLine());

            switch (day)
            {
                case 1: Console.WriteLine("Понедельник"); break;
                case 2: Console.WriteLine("Вторник"); break;
                case 3: Console.WriteLine("Среда"); break;
                case 4: Console.WriteLine("Четверг"); break;
                case 5: Console.WriteLine("Пятница"); break;
                case 6: Console.WriteLine("Суббота"); break;
                case 7: Console.WriteLine("Воскресенье"); break;
            }

            // задача 8
            Console.WriteLine("Введите первое число");
            double a = double.Parse(Console.ReadLine());
            Console.WriteLine("Введите второе число");
            double b = double.Parse(Console.ReadLine());
            Console.WriteLine("Введите операцию (+, -, *, /)");
            char op = char.Parse(Console.ReadLine());

            switch (op)
            {
                case '+': Console.WriteLine($"{a} + {b} = {a + b}"); break;
                case '-': Console.WriteLine($"{a} - {b} = {a - b}"); break;
                case '*': Console.WriteLine($"{a} * {b} = {a * b}"); break;
                case '/':
                    if (b != 0) Console.WriteLine($"{a} / {b} = {a / b}");
                    else Console.WriteLine("Ошибка,деление на ноль");
                    break;
            }

            // задача 9
            Console.WriteLine("Выберите уровень сложности (1-3)");
            int lvl = int.Parse(Console.ReadLine());

            switch (lvl)
            {
                case 1:
                    Console.WriteLine("Легкий уровень сложности");
                    break;
                case 2:
                    Console.WriteLine("Средний уровень сложности");
                    break;
                case 3:
                    Console.WriteLine("Сложный уровень сложности");
                    break;
                default:
                    Console.WriteLine("Ошибка выберите от 1 до 3");
                    break;
            }

            // задача 10
            //static int hp = 100;// пременная для хранения здоровья 
            //static void Main(string[] args)
            //{
            //    Console.WriteLine($"Здоровье персонажа:{hp}"); // вывод здоровья персонажа
            //    takedamage(30); // вывод метода для нанесения урона 
            //}
            //static void takedamage(int damage)//обработка полученного урона
            //{
            //    hp -= damage;// уменьшение здоровья на урон
            //    Console.WriteLine($"Персонаж получил {damage} урона, текущее здоровье:{hp}");// вывод о уроне и текущем здоровье
            //}

            // задача 11
            Console.WriteLine("Выберите ваш класс (воин, маг, разбойник, паладин, варвар, охотник, друид, жрец)");
            string pclas = Console.ReadLine().ToLower();

            switch (pclas)
            {
                case "воин":
                case "варвар":
                case "разбойник":
                case "паладин":
                    Console.WriteLine("Ближний боец");
                    break;
                case "маг":
                case "охотник":
                case "жрец":
                case "друид":
                    Console.WriteLine("Дальнобойщик");
                    break;
                default:
                    Console.WriteLine("Введен неизвестный класс");
                    break;
            }
            // задача 12 
            Console.WriteLine("Введите первое число");
            int n1 = int.Parse(Console.ReadLine());

            Console.WriteLine("Введите второе число");
            int n2 = int.Parse(Console.ReadLine());

            Console.WriteLine("Введите третье число");
            int n3 = int.Parse(Console.ReadLine());

            int sum = 0;

            if (n1 > 0) sum += n1;
            if (n2 > 0) sum += n2;
            if (n3 > 0) sum += n3;

            Console.WriteLine(sum);

            // задача 13
            Console.WriteLine("выберете путь а или б");
            string choise = Console.ReadLine().ToLower();

            if (choise == "а")
            {
                Console.WriteLine("Кто не дышит, но живет; хоть не нужно — много пьет; и в жизни, и в смерти тело как лед.");
                Console.WriteLine("Ваш ответ ?");
                string quetion = Console.ReadLine().ToLower();

                if (quetion == "рыба")
                {
                    Console.WriteLine(" Дракон открыл дверь");
                    
                }
                else
                {
                    Console.WriteLine("Дракон съел вас");
                }
                if (choise == "б")
                {
                    Console.WriteLine("Выберите дверь 1 или 2");
                    string door = Console.ReadLine();

                    if (door == "1")
                    {
                        Console.WriteLine("вы нашли сокровище");
                    }
                    else if (door == "2")
                    {
                        Console.WriteLine("вы попали в ловушку");
                    }

                }



            }

        } 
    } 
} 