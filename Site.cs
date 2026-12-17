namespace OfferSimulation;

public class Site
{
    /// <summary>
    /// Sets the site for the offers fetched from OGAds. This is used to fetch offers for a specific site.
    /// </summary>
    public static string GetInput()
    {
        while (true)
        {
            Console.Write("Enter in a site (default = example.com/postback-simulator):");
            var site = Console.ReadLine();
            if (site != null) return site;
            return "example.com/postback-simulator"; // Default site if none is provided
        }
    }
}