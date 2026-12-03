public static class DisplayMysteryWord
{
    public static string MysteryWord(string randomWord)
    {
        int wordLength = randomWord.Length;

        string mysteryWord = new string('_',wordLength);

        return mysteryWord;
    }
}