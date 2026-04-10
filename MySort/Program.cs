using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySort
{
    public class InvalidSortChoiceException : Exception
    {
        public InvalidSortChoiceException() : base("Ошибка: введите 1 (А-Я) или 2 (Я-А)") { }

        public InvalidSortChoiceException(string message) : base(message) { }
    }

    class Program
    {
        public static event Action<List<string>, bool> OnSortRequested;

        static void Main()
        {
            var surnames = new List<string>
        {
            "Смирнов",
            "Васильев",
            "Павлов",
            "Фёдоров",
            "Алексеев"
        };

            OnSortRequested += HandleSorting;

            Console.WriteLine("=== Программа сортировки фамилий ===");
            DisplaySurnames(surnames, "Исходный список фамилий:");

            
            while (true)
            {
                try
                {
                    Console.WriteLine("\nВыберите вариант сортировки:");
                    Console.WriteLine("1 — Сортировка по алфавиту (А-Я)");
                    Console.WriteLine("2 — Сортировка в обратном порядке (Я-А)");
                    Console.Write("Ваш выбор (1 или 2): ");

                    string input = Console.ReadLine();

                    if (!int.TryParse(input, out int choice))
                    {
                        throw new InvalidSortChoiceException("Введено не число!");
                    }

                    if (choice != 1 && choice != 2)
                    {
                        throw new InvalidSortChoiceException();
                    }
                    OnSortRequested?.Invoke(surnames, choice == 1);

                    string sortDirection = choice == 1 ? "по алфавиту (А-Я)" : "в обратном порядке (Я-А)";

                    DisplaySurnames(surnames, $"Список после сортировки {sortDirection}:");
                }
                catch (InvalidSortChoiceException ex)
                {
                    Console.WriteLine($"Ошибка ввода: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Произошла непредвиденная ошибка: {ex.Message}");
                }
                finally
                {
                    Console.WriteLine(new string('-', 40));
                }
            }
        }

        private static void HandleSorting(List<string> list, bool ascending)
        {
            if (ascending)
            {
                list.Sort(StringComparer.Ordinal);
            }
            else
            {
                list.Sort((x, y) => y.CompareTo(x));
            }
        }

        private static void DisplaySurnames(List<string> surnames, string title)
        {
            Console.WriteLine($"\n{title}");
            for (int i = 0; i < surnames.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {surnames[i]}");
            }
        }
    }
}