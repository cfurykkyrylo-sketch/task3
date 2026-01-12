using System;
using System.Text;

namespace WarehouseSystem
{
    // 1. Створення структури даних (згідно п. 2 опису)
    struct Product
    {
        public string Name;     // Назва товару
        public string Category; // Категорія
        public double Price;    // Вартість
        public int Quantity;    // Кількість
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Налаштування консолі
            Console.OutputEncoding = Encoding.UTF8;
            Console.Title = "Лабораторна робота №3 | Фурик К.В. | КН-21";

            // Оголошення змінних (згідно п. 2 опису)
            Product[] products = new Product[5]; // Масив для зберігання 5 товарів
            string login, pass;
            int attempts = 3;
            bool isAuthenticated = false;
            int itemsCount = 0; // Лічильник фактично введених товарів

            // 2. Система авторизації (цикл do-while)
            Console.WriteLine("=== СИСТЕМА УПРАВЛІННЯ СКЛАДОМ ===");

            do
            {
                Console.Write($"Введіть логін (спроб {attempts}): ");
                login = Console.ReadLine();

                Console.Write("Введіть пароль: ");
                pass = Console.ReadLine();

                // Перевірка облікових даних (admin / 1234)
                if (login == "admin" && pass == "1234")
                {
                    isAuthenticated = true;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Авторизація успішна!");
                    Console.ResetColor();
                    break; // Вихід з циклу авторизації (оператор break)
                }
                else
                {
                    attempts--;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Невірні дані!");
                    Console.ResetColor();
                }

            } while (attempts > 0);

            if (!isAuthenticated)
            {
                Console.WriteLine("Вичерпано ліміт спроб. Роботу завершено.");
                return;
            }

            // 3. Головне меню (цикл while)
            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n--- ГОЛОВНЕ МЕНЮ ---");
                Console.WriteLine("1. Ввести дані про товари (масив)");
                Console.WriteLine("2. Показати список товарів");
                Console.WriteLine("3. Статистика (сума, макс, фільтр)");
                Console.WriteLine("0. Вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        // 4. Введення масиву даних через цикл for
                        Console.WriteLine("\n--- ВВЕДЕННЯ ДАНИХ ---");
                        for (int i = 0; i < products.Length; i++)
                        {
                            Console.WriteLine($"Товар №{i + 1}:");

                            Console.Write("Назва: ");
                            products[i].Name = Console.ReadLine();

                            Console.Write("Категорія: ");
                            products[i].Category = Console.ReadLine();

                            // Валідація ціни (цикл while(true) + TryParse, як у висновках)
                            while (true)
                            {
                                Console.Write("Ціна (грн): ");
                                if (double.TryParse(Console.ReadLine(), out double p) && p > 0)
                                {
                                    products[i].Price = p;
                                    break; // Вихід з циклу валідації
                                }
                                else
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("Помилка! Введіть коректне число.");
                                    Console.ResetColor();
                                }
                            }

                            // Валідація кількості
                            while (true)
                            {
                                Console.Write("Кількість: ");
                                if (int.TryParse(Console.ReadLine(), out int q) && q >= 0)
                                {
                                    products[i].Quantity = q;
                                    break;
                                }
                                else
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("Помилка! Введіть ціле число.");
                                    Console.ResetColor();
                                }
                            }
                        }
                        itemsCount = 5; // Позначаємо, що масив заповнено
                        Console.WriteLine("Дані успішно збережено!");
                        break;

                    case "2":
                        Console.WriteLine("\n--- СПИСОК ТОВАРІВ ---");
                        if (itemsCount == 0)
                        {
                            Console.WriteLine("Список порожній.");
                        }
                        else
                        {
                            for (int i = 0; i < itemsCount; i++)
                            {
                                Console.WriteLine($"{i + 1}. {products[i].Name} ({products[i].Category}) - {products[i].Price} грн | {products[i].Quantity} шт.");
                            }
                        }
                        break;

                    case "3":
                        // Використання continue для пропуску, якщо масив порожній
                        if (itemsCount == 0)
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("Увага: Дані відсутні. Спочатку додайте товари.");
                            Console.ResetColor();
                            continue; // Повернення до початку циклу while (меню)
                        }

                        // 5. Блок статистики
                        double totalSum = 0;
                        double maxPrice = double.MinValue;
                        double minPrice = double.MaxValue;
                        string maxProduct = "";
                        int expensiveCount = 0;

                        for (int i = 0; i < itemsCount; i++)
                        {
                            // Сума
                            totalSum += products[i].Price * products[i].Quantity;

                            // Пошук макс
                            if (products[i].Price > maxPrice)
                            {
                                maxPrice = products[i].Price;
                                maxProduct = products[i].Name;
                            }

                            // Пошук мін
                            if (products[i].Price < minPrice)
                            {
                                minPrice = products[i].Price;
                            }

                            // Умова (ціна > 500)
                            if (products[i].Price > 500)
                            {
                                expensiveCount++;
                            }
                        }

                        // Середнє значення
                        double average = totalSum / itemsCount; // Це середня вартість запасів на позицію

                        Console.WriteLine("\n--- СТАТИСТИКА СКЛАДУ ---");
                        Console.WriteLine($"Загальна вартість складу: {totalSum} грн");
                        Console.WriteLine($"Найдорожчий товар: {maxProduct} ({maxPrice} грн)");
                        Console.WriteLine($"Найдешевший товар: {minPrice} грн");
                        Console.WriteLine($"Кількість товарів дорожче 500 грн: {expensiveCount}");
                        break;

                    case "0":
                        exit = true;
                        Console.WriteLine("Програма завершує роботу.");
                        break;

                    default:
                        Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
                        break;
                }
            }
        }
    }
}