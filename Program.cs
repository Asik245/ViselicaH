using System;

namespace Quiz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            string[] questions = {
                "Какой язык программирования мы изучаем?",
                "Сколько бит в одном байте?",
                "Столица Франции?",
                "Как называется главный метод в C#-программе?",
                "Что выведет Console.WriteLine(2 + 2)?",
                "Какой тип данных используется для хранения логических значений в C#?"
            };

            string[,] options = {
                { "1) Python", "2) C#", "3) Java", "4) C++" },
                { "1) 4", "2) 8", "3) 16", "4) 32" },
                { "1) Берлин", "2) Рим", "3) Париж", "4) Мадрид" },
                { "1) Start", "2) Begin", "3) Main", "4) Run" },
                { "1) 4", "2) 22", "3) Ошибку", "4) 44" },
                { "1) int", "2) string", "3) bool", "4) char" }
            };

            int[] correct = { 2, 2, 3, 3, 1, 3 };

            int totalQuestions = questions.Length;
            int score = 0;

            Console.WriteLine("=== ДОБРО ПОЖАЛОВАТЬ В ВИКТОРИНУ! ===");
            Console.WriteLine($"Вам предстоит ответить на {totalQuestions} вопросов.");
            Console.WriteLine("Для ответа введите номер правильного варианта (от 1 до 4).");
            Console.WriteLine("\nНажмите любую клавишу, чтобы начать...");
            Console.ReadKey(true);

            for (int i = 0; i < totalQuestions; i++)
            {
                Console.Clear();
                Console.WriteLine($"Вопрос {i + 1} из {totalQuestions}:");
                Console.WriteLine(questions[i]);
                Console.WriteLine();

                for (int j = 0; j < 4; j++)
                {
                    Console.WriteLine(options[i, j]);
                }
                Console.WriteLine();

                int userAnswer;
                bool isValid;

                do
                {
                    Console.Write("Ваш ответ (1-4): ");
                    string input = Console.ReadLine();
                    isValid = int.TryParse(input, out userAnswer) && userAnswer >= 1 && userAnswer <= 4;

                    if (!isValid)
                    {
                        Console.WriteLine("Ошибка! Пожалуйста, введите число от 1 до 4.");
                    }
                } while (!isValid);

                if (userAnswer == correct[i])
                {
                    score++;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\nВерно!");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    string rightOptionText = options[i, correct[i] - 1];
                    Console.WriteLine($"\nНеверно! Правильный ответ: {rightOptionText}");
                }
                Console.ResetColor();

                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey(true);
            }

            Console.Clear();
            double percentage = (double)score / totalQuestions * 100;
            string title;

            if (percentage < 40)
            {
                title = "Новичок";
            }
            else if (percentage < 70)
            {
                title = "Знаток";
            }
            else if (percentage < 90)
            {
                title = "Мастер";
            }
            else
            {
                title = "Гений";
            }

            Console.WriteLine("=== ИТОГИ ВИКТОРИНЫ ===");
            Console.WriteLine($"Правильных ответов: {score} из {totalQuestions}");
            Console.WriteLine($"Процент верных ответов: {percentage:F0}%");
            Console.WriteLine($"Ваш титул: {title}");
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey(true);
        }
    }
}