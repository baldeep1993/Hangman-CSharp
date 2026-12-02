// System.Console.WriteLine("===================================");
// System.Console.WriteLine();
// System.Console.WriteLine(" WELCOME TO HANGMAN ");
// System.Console.WriteLine();
// System.Console.WriteLine("===================================");
// System.Console.WriteLine();
// System.Console.WriteLine($"A word has been choosen.\nYour brain has been summoned.\nYour survival depends on your vocabulary");
// System.Console.WriteLine();
// System.Console.WriteLine("You have limited attempts.");
// System.Console.WriteLine("Unlimited confidence is NOT recommended.");
// System.Console.WriteLine();
// System.Console.WriteLine("GOOD LUCK. You'll probably need it.");
// System.Console.WriteLine();
// System.Console.WriteLine("==================Let the Game Begin==========================");
// System.Console.WriteLine();

//Intializing Global Variables=============================================

using System.Linq.Expressions;
using System.Runtime.InteropServices;

int playerScore = 0;

bool playAgain = false;

//=========================================================================



do
{
    List<string> collection = new List<string> { "apple", "rabbit", "elephant" };

    int wordsInCollection = collection.Count;
    do
    {

        int playerChances = 6; //reset the playerChances

        string randomWord = DisplayRandomWord.RandomWord(collection);

        Console.WriteLine(randomWord);

        System.Console.WriteLine();

        int wordLength = randomWord.Length;

        string mysteryWord = DisplayMysteryWord.MysteryWord(randomWord);

        System.Console.WriteLine($"{wordLength} letters. Zero Clues. Maximum confidence required.");

        char[] randomWordCharArray = randomWord.ToCharArray(); //converting randomWord to Char Array
        char[] charArray = mysteryWord.ToCharArray();

        bool correctlyGuessed = false;

        //this do loop will check the characters that the player has guessed in the word

        do
        {
            string wordProgress = new string(charArray);

            System.Console.WriteLine($"Guess the letter: {wordProgress}");
            System.Console.WriteLine();
            string? userInput = Console.ReadLine();

            if (userInput != null)
            {
                int lengthOfUserInput = userInput.Length;

                if (lengthOfUserInput == 1)
                {
                    char convertToChar = Convert.ToChar(userInput);
                    if (randomWordCharArray.Contains(convertToChar))
                    {
                        System.Console.WriteLine("You guessed the correct letter. Let me fill it....");
                        for (int i = 0; i < charArray.Length; i++)
                        {
                            if (randomWord[i] == convertToChar)
                            {
                                charArray[i] = convertToChar;
                            }
                        }
                        wordProgress = new string(charArray);
                        System.Console.WriteLine(wordProgress);
                        System.Console.WriteLine();

                        if (wordProgress == randomWord)
                        {
                            System.Console.WriteLine($"You correctly guessed it 🙂. The word was {wordProgress}");
                            correctlyGuessed = true;
                            playerScore++;
                            break;
                        }
                    }
                    else
                    {
                        System.Console.WriteLine($"Your guess was wrong: Guessed letter: {userInput}");
                        playerChances--;
                        System.Console.WriteLine($"Chances Left: {playerChances}");
                        HangmanImage.DisplayHangman(playerChances);
                    }
                }
                else
                {
                    System.Console.WriteLine("Please enter a single letter..You lost a chance..");
                    playerChances--;
                    HangmanImage.DisplayHangman(playerChances);
                    System.Console.WriteLine($"Chances Left: {playerChances}");
                }
            }
            else
            {
                System.Console.WriteLine("You entered null...One chance deducated.");
                playerChances--;
                HangmanImage.DisplayHangman(playerChances);
                System.Console.WriteLine($"Chances Left: {playerChances}");
            }

        } while (correctlyGuessed == false && playerChances > 0);

        collection.Remove(randomWord);

        if (correctlyGuessed)
        {
            System.Console.WriteLine($"Your score: {playerScore}");
        }
        System.Console.WriteLine();
        System.Console.WriteLine("====================================");
        System.Console.WriteLine($"Words in Collection (Updated): {collection.Count}");


    } while (collection.Count > 0);

    System.Console.WriteLine("GAME ENDED..");
    System.Console.WriteLine();
    System.Console.WriteLine($"Player Score:{playerScore}/{wordsInCollection}");

    System.Console.WriteLine("Want to PLAY AGAIN ??...Enter Y or N");
    System.Console.WriteLine();
    string userPlayAgainInput = Console.ReadLine().ToUpper();

    if (userPlayAgainInput == "Y")
    {
        playAgain = true;
        Console.Clear();
    }
} while (playAgain == true);

