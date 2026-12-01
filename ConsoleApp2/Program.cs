using System;

namespace Hangman
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            string[] words = {
                "ПРОГРАММА", "МАССИВ", "ПЕРЕМЕННАЯ", "КОМПИЛЯТОР",
                "АЛГОРИТМ", "ИНТЕРФЕЙС", "БИБЛИОТЕКА", "КОНСОЛЬ",
                "РАЗРАБОТЧИК", "КЛАВИАТУРА"
            };

            string[] gallows = {
                "",
                "",
                " +---+\n |   |\n     |\n     |\n     |\n     |\n=========",
                " +---+\n |   |\n O   |\n     |\n     |\n     |\n=========",
                " +---+\n |   |\n O   |\n |   |\n     |\n     |\n=========",
                " +---+\n |   |\n O   |\n/|   |\n     |\n     |\n=========",
                " +---+\n |   |\n O   |\n/|\\  |\n     |\n     |\n=========",
                " +---+\n |   |\n O   |\n/|\\  |\n/    |\n     |\n=========",
                " +---+\n |   |\n O   |\n/|\\  |\n/ \\  |\n     |\n========="
            };

            Random random = new Random();
            string secretWord = words[random.Next(words.Length)].ToUpper();

            char[] guessedWord = new char[secretWord.Length];
            for (int i = 0; i < guessedWord.Length; i++)
            {
                guessedWord[i] = '_';
            }

            string usedLetters = "";
            int errors = 0;
            const int maxErrors = 6;
            string statusMessage = "Угадайте слово по буквам!";

            while (errors < maxErrors && new string(guessedWord).Contains('_'))
            {
                Console.Clear();
                Console.WriteLine("=== ИГРА «ВИСЕЛИЦА» ===");
                Console.WriteLine(gallows[errors + 2]);
                Console.WriteLine();

                Console.Write("Слово: ");
                for (int i = 0; i < guessedWord.Length; i++)
                {
                    Console.Write(guessedWord[i] + " ");
                }
                Console.WriteLine("\n");

                Console.WriteLine($"Ошибок: {errors} из {maxErrors} (осталось попыток: {maxErrors - errors})");
                Console.WriteLine($"Использованные буквы: {(usedLetters.Length == 0 ? "нет" : string.Join(", ", usedLetters.ToCharArray()))}");
                Console.WriteLine($"\nСообщение: {statusMessage}");
                Console.Write("\nВведите русскую букву: ");

                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input) || input.Trim().Length != 1)
                {
                    statusMessage = "Ошибка! Введите ровно одну букву.";
                    continue;
                }

                char letter = char.ToUpper(input.Trim()[0]);

                bool isRussianLetter = (letter >= 'А' && letter <= 'Я') || letter == 'Ё';
                if (!isRussianLetter)
                {
                    statusMessage = "Ошибка! Разрешены только буквы русского алфавита.";
                    continue;
                }

                if (usedLetters.Contains(letter))
                {
                    statusMessage = $"Буква «{letter}» уже была!";
                    continue;
                }

                usedLetters += letter;

                if (secretWord.Contains(letter))
                {
                    for (int i = 0; i < secretWord.Length; i++)
                    {
                        if (secretWord[i] == letter)
                        {
                            guessedWord[i] = letter;
                        }
                    }
                    statusMessage = $"Отлично! Буква «{letter}» есть в слове.";
                }
                else
                {
                    errors++;
                    statusMessage = $"Увы, буквы «{letter}» в слове нет.";
                }
            }

            Console.Clear();
            Console.WriteLine("=== ИГРА «ВИСЕЛИЦА» ===");
            Console.WriteLine(gallows[errors + 2]);
            Console.WriteLine();

            if (!new string(guessedWord).Contains('_'))
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("ПОБЕДА! Вы отгадали слово!");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ПРОИГРЫШ! Закончились попытки.");
            }
            Console.ResetColor();

            Console.WriteLine($"Загаданное слово: {secretWord}");
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey(true);
        }
    }
}