using System;
using System.Collections.Generic;

/// <summary>
/// Класс для хранения информации о человеке: имя, возраст и балл.
/// Нужен для анализа введенных данных и вычисления статистики.
/// </summary>
class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
    public int Score { get; set; }
}

class Program
{
    /// <summary>
    /// Программа анализатор строковых данных.
    /// Пользователь вводит строки в формате "Name,Age,Score".
    /// Программа проверяет корректность данных:
    /// - Name: любая строка
    /// - Age: целое число от 0 до 120
    /// - Score: целое число от 0 до 100
    /// Если данные корректны, они сохраняются в список.
    /// Если данные некорректны, выводится сообщение об ошибке с указанием
    /// номера строки и причины ошибки.
    /// В конце программа выводит количество корректных записей,
    /// средний возраст и средний балл по всем корректным записям.
    /// Как работает программа:
    /// 1. Пользователь вводит строки по одной. Пустая строка завершает ввод.
    /// 2. Каждая строка разбивается на части по запятой.   
    /// 3. Проверяется количество частей и корректность каждой части.
    /// 4. Корректные записи сохраняются, некорректные - регистрируются с ошибкой.
    /// 5. После завершения ввода выводится статистика по корректным записям и список ошибок.
    /// </summary>
    static void Main()
    {
        List<Person> people = new List<Person>();
        List<string> errors = new List<string>();
        int lineNumber = 1; // номер текущей строки ввода

        while (true)
        {
            Console.WriteLine($"Enter data (Name,Age,Score) or empty line to finish (line {lineNumber}):");
            string input = Console.ReadLine(); // Читаем ввод пользователя (чтобы завершить, введите пустую строку)

            if (string.IsNullOrWhiteSpace(input)) break; // если введена пустая строка, завершаем ввод

            try // обработка ввода с возможными ошибками
            {
                string[] parts = input.Split(','); // разделение строки на части по запятой

                if (parts.Length != 3) // если частей не 3, формат неверен
                {
                    errors.Add($"Line {lineNumber}: Invalid format, expected 3 parts separated by commas."); // Индекс строки и ошибка
                    lineNumber++; // увеличиваем номер строки
                    continue;
                }

                string name = parts[0].Trim(); // имя - любая строка

                if (!int.TryParse(parts[1].Trim(), out int age) || age < 0 || age > 120) // если возраст не число или вне диапазона
                {
                    errors.Add($"Line {lineNumber}: Invalid age '{parts[1].Trim()}', must be 0-120."); // точка ошибки
                    lineNumber++; // увеличиваем номер строки
                    continue;
                }

                if (!int.TryParse(parts[2].Trim(), out int score) || score < 0 || score > 100) // если балл не число или вне диапазона
                {
                    errors.Add($"Line {lineNumber}: Invalid score '{parts[2].Trim()}', must be 0-100."); // пункт ошибки
                    lineNumber++; // увеличиваем номер строки
                    continue;
                }

                people.Add(new Person { Name = name, Age = age, Score = score }); // добавляем корректную запись в список
            }
            catch (Exception ex) // общий обработчик ошибок
            {
                errors.Add($"Line {lineNumber}: {ex.Message}");
            }

            lineNumber++; // увеличиваем номер строки
        }

        Console.WriteLine($"Number of valid entries: {people.Count}"); // количество корректных записей

        if (people.Count > 0) // количество корректных записей больше нуля
        {
            double avgAge = people.Average(p => p.Age); // средний возраст
            double avgScore = people.Average(p => p.Score); // средний балл

            Console.WriteLine($"Average age: {avgAge:F2}"); // средний возраст с двумя знаками после запятой
            Console.WriteLine($"Average score: {avgScore:F2}"); // средний балл с двумя знаками после запятой
        }

        if (errors.Count > 0) // количество ошибок больше нуля
        {
            Console.WriteLine("Errors:");
            foreach (string error in errors) // вывод каждой ошибки
            {
                Console.WriteLine(error);
            }
        }
    }
}