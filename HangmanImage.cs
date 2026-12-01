public static class HangmanImage
{

    public static void DisplayHangman(int integer)
    {
        string[] hangmanStages =
{
    // Stage 0 - No incorrect guesses
    @"
  +---+
  |   |
      |
      |
      |
      |
=========",

    // Stage 1 - Head
    @"
  +---+
  |   |
  O   |
      |
      |
      |
=========",

    // Stage 2 - Body
    @"
  +---+
  |   |
  O   |
  |   |
      |
      |
=========",

    // Stage 3 - Left arm
    @"
  +---+
  |   |
  O   |
 /|   |
      |
      |
=========",

    // Stage 4 - Right arm
    @"
  +---+
  |   |
  O   |
 /|\  |
      |
      |
=========",

    // Stage 5 - Left leg
    @"
  +---+
  |   |
  O   |
 /|\  |
 /    |
      |
=========",

    // Stage 6 - Right leg (Game over)
    @"
  +---+
  |   |
  O   |
 /|\  |
 / \  |
      |
========="
};

        System.Console.WriteLine(hangmanStages[hangmanStages.Length - integer]);
    }

}