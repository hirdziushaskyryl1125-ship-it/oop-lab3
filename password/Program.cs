
using System;
using System.IO;
using System.Text.RegularExpressions;

class Program
{
    static string file = "users.txt";

    static void Main(string[] args)
    {
        int key = 1;
        while (key > 0)
        {
            Console.WriteLine("1 - Реєстрація");
            Console.WriteLine("2 - Вхід");
            Console.WriteLine("0 - Вихід");
            Console.Write("Ваш вибір: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Register();
                    break;

                case "2":
                    Login();
                    break;

                case "0":
                    key = 0;
                    return;

                default:
                    Console.WriteLine("Невірний вибір!");
                    break;
            }
        }
    }

    static void Register()
    {
        Console.Write("Логін: ");
        string login = Console.ReadLine();

        if (!Regex.IsMatch(login, @"^[a-zA-Z0-9]{4,}$"))
        {
            Console.WriteLine("Логін повинен містити мінімум 4 англійські літери або цифри!");
            return;
        }

        Console.Write("Пароль: ");
        string password = Console.ReadLine();

        if (!Regex.IsMatch(password, @"^[a-zA-Z0-9]{8}$"))
        {
            Console.WriteLine("Пароль повинен містити рівно 8 англійських літер або цифр!");
            return;
        }

        Console.Write("Електронна пошта: ");
        string email = Console.ReadLine();

        if (!Regex.IsMatch(email, @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"))
        {
            Console.WriteLine("Неправильний формат електронної пошти!");
            return;
        }

        if (File.Exists(file))
        {
            string[] users = File.ReadAllLines(file);

            foreach (string user in users)
            {
                string[] data = user.Split(';');

                if (data[0] == login)
                {
                    Console.WriteLine("Такий логін вже існує!");
                    return;
                }

                if (data[2].Equals(email, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Така електронна пошта вже зареєстрована!");
                    return;
                }
            }
        }

        File.AppendAllText(file, login + ";" + password + ";" + email + Environment.NewLine);

        Console.WriteLine("Реєстрація успішна!");
    }

    static void Login()
    {
        Console.Write("Логін: ");
        string login = Console.ReadLine();

        Console.Write("Пароль: ");
        string password = Console.ReadLine();

        if (File.Exists(file))
        {
            string[] users = File.ReadAllLines(file);

            foreach (string user in users)
            {
                string[] data = user.Split(';');

                if (data.Length == 3 && data[0] == login &&  data[1] == password)
                {
                    Console.WriteLine("Вхід успішний!");
                    Console.WriteLine("Вітаємо, " + login + "!");
                    return;
                }
            }
        }

        Console.WriteLine("Неправильний логін або пароль!");
    }
}
