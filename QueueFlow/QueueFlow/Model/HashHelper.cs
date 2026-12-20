namespace QueueFlow.Model
{
    // pomocne metode za citanje vrednosti iz Redis Hash-a
    public static class HashHelper
    {
        public static string Get(Dictionary<string, string> hash, string key)
        {
            if (hash.TryGetValue(key, out string value))
                return value;
            return "";
        }

        public static int GetInt(Dictionary<string, string> hash, string key, int defaultValue = 0)
        {
            if (int.TryParse(Get(hash, key), out int number))
                return number;
            return defaultValue;
        }
    }
}