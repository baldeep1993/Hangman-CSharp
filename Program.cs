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

int playerChances = 6;

//=========================================================================

List<string> collection = new List<string> { "apple", "banana", "sheep", "rabbit", "elephant" };

Random random = new Random();
int randomNumber = random.Next(0, collection.Count);

string randomWord = collection[randomNumber];

System.Console.WriteLine(randomWord);

char[] randomWordCharArray = randomWord.ToCharArray();

int wordLength = randomWord.Length;

string mysteryWord = new string('_', wordLength);

System.Console.WriteLine("Your mystery Word:");
System.Console.WriteLine(mysteryWord);
System.Console.WriteLine($"{wordLength} letters. Zero Clues. Maximum confidence required.");


char[] charArray = mysteryWord.ToCharArray();

bool correctlyGuessed = false;

do
{
    System.Console.WriteLine("Guess the letter");
    System.Console.WriteLine();
    var userInput = Convert.ToChar(Console.ReadLine());
    string wordProgress = "";

    if (randomWordCharArray.Contains(userInput))
    {
        System.Console.WriteLine("You guessed the correct letter. Let me fill it....");
        for(int i = 0; i < charArray.Length; i++)
        {
            if(randomWord[i] == userInput)
            {
                charArray[i] = userInput;
            }
        }
        wordProgress = new string(charArray);
        System.Console.WriteLine(wordProgress);
    }
    else
    {
        System.Console.WriteLine($"Your guess was wrong: Guessed letter: {userInput}");
        playerChances--;
        System.Console.WriteLine($"Chances Left: {playerChances}");
        HangmanImage.DisplayHangman(playerChances);
    }

    if(wordProgress == randomWord)
    {
        System.Console.WriteLine($"You correctly guessed it 🙂. The word was {wordProgress}");
        correctlyGuessed = true;
    }
} while (correctlyGuessed == false && playerChances > 0);



// System.Console.WriteLine();

// do
// {
//     System.Console.WriteLine("Guess the letter. Remember: One letter at a time.");
//     var userInput = Console.ReadLine();

//     System.Console.WriteLine($"Your first guess is Letter {userInput}");

//     userInput = userInput.ToLower();

//     if (randomWord.Contains(userInput))
//     {
//         System.Console.WriteLine("You guessed the letter");
//         int guessedCharPositioninOriginalWord = randomWord.IndexOf(userInput);
//         mysteryWord = mysteryWord.Insert(guessedCharPositioninOriginalWord, userInput);
//         System.Console.WriteLine(mysteryWord);
//     }
//     else
//     {
//         System.Console.WriteLine($"The word that you guessed {userInput} doesn't match any letter in the word.");
//         playerChances--;
//         System.Console.WriteLine($"You now have {playerChances} chances left");
//     }
// } while (playerChances > 0);
