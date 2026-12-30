using System;
using System.Transactions;
namespace NumberGuessingGame
{
    class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            int number;
            int guess;
            bool playAgain = true;
            int guessCount;
            while (playAgain)
            {
                guess = 0;
                guessCount = 0;
                number = random.Next(1, 101);

                Console.WriteLine("Enter the number between 1 and 100");
                Console.WriteLine("Enter your guess");
                while (number != guess)
                {
                    guess = Convert.ToInt32(Console.ReadLine());
                    if (number > guess)
                    {
                        Console.WriteLine("Enter higher number please!");
                    }
                    else if (number < guess)
                    {
                        Console.WriteLine("Enter lower number please!");
                    }
                    else
                    {
                        Console.WriteLine("Congratulations you won the game!");
                    }
                    guessCount++;
                }

                Console.WriteLine("You guessed the number in " + guessCount + " times");

                Console.WriteLine("Do you want to playagain?");
                Console.WriteLine("Enter Y/N");
                string input = Console.ReadLine();
                input = input.ToUpper();
                
                    if (input == "Y")
                    {
                        playAgain = true;
                        
                    }
                    else if (input == "N")
                    {
                        playAgain = false;
                      

                    }
                    else
                    {
                        Console.WriteLine("Please enter valid input");
                    playAgain = false;

                    }
                
            }

        }

    }
}