using System;

namespace Quiz_Game
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] questions =
            {
                "1️⃣ What is the capital of Italy?",
                "2️⃣ What is the red planet?",
                "3️⃣ What is the largest animal?"
            };

            string[] answers =
            {
                "Rome",
                "Mars",
                "Whale"
            };

            int correctAnswers = 0;

            Console.WriteLine("=================================");
            Console.WriteLine("🎯 Welcome to the Quiz Game!");
            Console.WriteLine("=================================\n");

            Console.WriteLine("Please answer the following questions:\n");

            for (int i = 0; i < questions.Length; i++)
            {
                Console.WriteLine(questions[i]);
                Console.Write("> ");
                string? userAnswer = Console.ReadLine();

                try
                {
                    bool isCorrect = CheckAnswer(userAnswer, answers[i]);

                    if (isCorrect)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("✅ Correct Answer!\n");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"❌ Incorrect! The correct answer is: {answers[i]}\n");
                    }

                    Console.ResetColor();

                    if (isCorrect)
                        correctAnswers++;
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"⚠️ {ex.Message}\n");
                    Console.ResetColor();
                    // إعادة نفس السؤال لو حابب المستخدم يجاوب تاني
                    i--;
                }
            }

            Console.WriteLine("---------------------------------");
            Console.WriteLine($"🏁 Your final score is: {correctAnswers} / {questions.Length}");
            Console.WriteLine("Thank you for playing! 🎉");
            Console.WriteLine("---------------------------------");
        }

        private static bool CheckAnswer(string? userAnswer, string correctAnswer)
        {
            if (string.IsNullOrWhiteSpace(userAnswer))
                throw new Exception("Answer can't be empty. Please try again.");

            // مقارنة بدون حساسية لحالة الأحرف (case-insensitive)
            return userAnswer.Trim().Equals(correctAnswer, StringComparison.OrdinalIgnoreCase);
        }
    }
}
