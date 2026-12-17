namespace OfferSimulation;

public class Language
{
    /// <summary>
    /// Sets the language for the offers fetched from OGAds. This is used to fetch offers in a specific language.
    /// </summary>
    public static string GetInput()
    {
        while (true)
        {
            Console.Write("Enter in a language (default = en-CA,en-US;q=0.9,en;q=0.8):");
            var language = Console.ReadLine();
            if (language != null) return language;
            return "en-CA,en-US;q=0.9,en;q=0.8"; // Default language if none is provided
        }
    }
}