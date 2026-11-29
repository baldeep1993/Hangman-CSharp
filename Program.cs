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

int playerChances = 6;

//=========================================================================

List<string> collection = new List<string> { "apple", "banana", "sheep", "rabbit", "elephant" };

Random random = new Random();
int randomNumber = random.Next(0, collection.Count);

//System.Console.WriteLine(randomNumber); Showing the random Number

System.Console.WriteLine(collection[randomNumber]);

string randomWord = collection[randomNumber];

char[] randomWordCharArray = randomWord.ToCharArray();

// foreach (var item in randomWordCharArray)
// {
//     System.Console.WriteLine(item);
// }

int wordLength = randomWord.Length;

string mysteryWord = new string('_', wordLength);

System.Console.WriteLine("Your mystery Word:");
System.Console.WriteLine(mysteryWord);
System.Console.WriteLine($"{wordLength} letters. Zero Clues. Maximum confidence required.");

var userInput = Console.ReadLine();

char[] charArray = mysteryWord.ToCharArray();

foreach (var item in charArray)
{
    System.Console.WriteLine(item);
}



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
