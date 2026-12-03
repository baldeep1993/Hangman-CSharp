public static class DisplayRandomWord
{
    public static string RandomWord(List<string> collection)
    {
        Random random = new Random();
        int randomNumber = random.Next(0,collection.Count);

        string randomWord = collection[randomNumber];

        return randomWord;
    }
}