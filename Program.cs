// ==========================================
// КОНСОЛЬНЫЙ КАЛЬКУЛЯТОР С ИСТОРИЕЙ
// Автор: Лев Савельев
// Описание: Простой калькулятор с сохранением истории в файл
// ==========================================

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Calculator
{
    class Program
    {
        // Путь к файлу с историей (сохраняется в папке с программой)
        static string historyFile = "history.txt";

        // Список для хранения истории в памяти (чтобы быстро показывать)
        static List<string> historyList = new List<string>();

        static void Main(string[] args)
        {
            // Загружаем сохранённую историю из файла при запуске
            LoadHistory();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔════════════════════════════════════╗");
            Console.WriteLine("║     КАЛЬКУЛЯТОР С ИСТОРИЕЙ          ║");
            Console.WriteLine("║     Автор: Лев Савельев             ║");
            Console.WriteLine("╚════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();

            bool running = true;

            while (running)
            {
                // Показываем меню
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n┌─────────────── МЕНЮ ───────────────┐");
                Console.WriteLine("│ 1. Выполнить вычисление            │");
                Console.WriteLine("│ 2. Показать историю                 │");
                Console.WriteLine("│ 3. Очистить историю                 │");
                Console.WriteLine("│ 4. Выйти                            │");
                Console.WriteLine("└────────────────────────────────────┘");
                Console.ResetColor();

                Console.Write("\n➜ Выберите действие (1-4): ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Calculate();
                        break;
                    case "2":
                        ShowHistory();
                        break;
                    case "3":
                        ClearHistory();
                        break;
                    case "4":
                        running = false;
                        Console.WriteLine("\nДо свидания! Спасибо, что пользовались калькулятором :)");
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Ошибка: выберите число от 1 до 4!");
                        Console.ResetColor();
                        break;
                }
            }
        }

        // ==========================================
        // ОСНОВНАЯ ФУНКЦИЯ ВЫЧИСЛЕНИЯ
        // ==========================================
        static void Calculate()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=== НОВОЕ ВЫЧИСЛЕНИЕ ===\n");
            Console.ResetColor();

            try
            {
                // Ввод первого числа
                Console.Write("Введите первое число: ");
                double num1 = Convert.ToDouble(Console.ReadLine());

                // Ввод оператора
                Console.Write("Введите оператор (+, -, *, /): ");
                string operatorSign = Console.ReadLine();

                // Ввод второго числа
                Console.Write("Введите второе число: ");
                double num2 = Convert.ToDouble(Console.ReadLine());

                double result = 0;
                bool validOperation = true;

                // Выполняем действие в зависимости от оператора
                switch (operatorSign)
                {
                    case "+":
                        result = num1 + num2;
                        break;
                    case "-":
                        result = num1 - num2;
                        break;
                    case "*":
                        result = num1 * num2;
                        break;
                    case "/":
                        // Проверка деления на ноль
                        if (num2 == 0)
                        {
                            throw new DivideByZeroException("Нельзя делить на ноль!");
                        }
                        result = num1 / num2;
                        break;
                    default:
                        validOperation = false;
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Ошибка: неверный оператор! Используйте +, -, * или /");
                        Console.ResetColor();
                        break;
                }

                if (validOperation)
                {
                    // Формируем строку результата
                    string operation = $"{num1} {operatorSign} {num2} = {result}";
                    string timestampedOperation = $"{DateTime.Now:HH:mm:ss} | {operation}";

                    // Показываем результат
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"\n✓ Результат: {operation}");
                    Console.ResetColor();

                    // Сохраняем в историю (в память и в файл)
                    historyList.Add(timestampedOperation);
                    SaveHistory(timestampedOperation);
                }
            }
            catch (FormatException)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ошибка: введите корректное число (целое или дробное через запятую)!");
                Console.ResetColor();
            }
            catch (DivideByZeroException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Ошибка: {ex.Message}");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Неизвестная ошибка: {ex.Message}");
                Console.ResetColor();
            }

            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
            Console.Clear();
        }

        // ==========================================
        // РАБОТА С ИСТОРИЕЙ
        // ==========================================

        // Загрузка истории из файла при запуске
        static void LoadHistory()
        {
            if (File.Exists(historyFile))
            {
                // Читаем все строки из файла
                historyList = File.ReadAllLines(historyFile).ToList();
            }
            else
            {
                // Если файла нет — создаём пустой список
                historyList = new List<string>();
            }
        }

        // Сохранение новой операции в файл (добавление в конец)
        static void SaveHistory(string operation)
        {
            // AppendAllText — добавляет строку в конец файла
            File.AppendAllText(historyFile, operation + Environment.NewLine);
        }

        // Показать всю историю
        static void ShowHistory()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== ИСТОРИЯ ВЫЧИСЛЕНИЙ ===\n");
            Console.ResetColor();

            if (historyList.Count == 0)
            {
                Console.WriteLine("История пуста. Выполните хотя бы одно вычисление.");
            }
            else
            {
                // Показываем последние 10 операций (чтобы не было слишком много)
                int startIndex = Math.Max(0, historyList.Count - 10);
                for (int i = startIndex; i < historyList.Count; i++)
                {
                    Console.WriteLine($"  {i + 1}. {historyList[i]}");
                }

                Console.WriteLine($"\nВсего операций в истории: {historyList.Count}");
            }

            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
            Console.Clear();
        }

        // Очистить историю как по мне не особо полезно
        static void ClearHistory()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("Вы уверены, что хотите очистить всю историю? (да/нет): ");
            Console.ResetColor();

            string confirm = Console.ReadLine();

            if (confirm.ToLower() == "да")
            {
                // Очищаем список в памяти
                historyList.Clear();
                // Перезаписываем файл пустым содержимым
                File.WriteAllText(historyFile, string.Empty);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("✓ История успешно очищена!");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("Очистка отменена.");
            }

            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
            Console.Clear();
        }
    }
}

