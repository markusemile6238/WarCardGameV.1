using System.Text;

namespace WarCardGame.models;

public struct Card
{
    public int value;
    public char color;
    public string name;

    public string backCard ="╭────────╮\n│        │\n│  Deck  │\n│   NN   │\n│        │\n│        │\n╰────────╯\n";
    

    public Card( int v, char c, string n )
    {
        this.value = v;
        this.color = c;
        this.name = n;
    }
    
    /*
     * display card
     */
    public override string ToString()
    {
        List<string> cardVisual = new List<string>();
        cardVisual.Add("╭─────────╮\n│    *    │\n│         │\n│         │\n│         │\n│    *    │\n╰─────────╯");
        cardVisual.Add("╭─────────╮\n│ *       │\n│         │\n│    *    │\n│         │\n│       * │\n╰─────────╯");
        cardVisual.Add("╭─────────╮\n│ *     * │\n│         │\n│         │\n│         │\n│ *     * │\n╰─────────╯");
        cardVisual.Add("╭─────────╮\n│ *     * │\n│         │\n│    *    │\n│         │\n│ *     * │\n╰─────────╯");
        cardVisual.Add("╭─────────╮\n│ *     * │\n│         │\n│ *     * │\n│         │\n│ *     * │\n╰─────────╯");
        cardVisual.Add("╭─────────╮\n│ *     * │\n│    *    │\n│ *     * │\n│         │\n│ *     * │\n╰─────────╯");
        cardVisual.Add("╭─────────╮\n│ *     * │\n│    *    │\n│ *     * │\n│    *    │\n│ *     * │\n╰─────────╯");
        cardVisual.Add("╭─────────╮\n│ *     * │\n│ *     * │\n│    *    │\n│ *     * │\n│ *     * │\n╰─────────╯");
        cardVisual.Add("╭─────────╮\n│ *     * │\n│ *  *  * │\n│         │\n│ *  *  * │\n│ *     * │\n╰─────────╯");
        cardVisual.Add("╭─────────╮\n│ *     * │\n│ *     * │\n│ *     * │\n│   * *   │\n│    *    │\n╰─────────╯");
        cardVisual.Add("╭─────────╮\n│ *  *    │\n│ *     * │\n│ *     * │\n│ *     * │\n│ *  *    │\n╰─────────╯");
        cardVisual.Add("╭─────────╮\n│ *  *  * │\n│ *     * │\n│ *  *    │\n│ *    *  │\n│ *     * │\n╰─────────╯");
        cardVisual.Add("╭─────────╮\n│         │\n│         │\n│    *    │\n│         │\n│         │\n╰─────────╯");
        cardVisual.Add("╭─────────╮\n│         │\n│         │\n│         │\n│         │\n│         │\n╰─────────╯");
        string ca = cardVisual.ElementAt(value - 2).Replace('*', color);
        string[] lines = ca.Split('\n');
        // Console.OutputEncoding = Encoding.UTF8;
        return ca;


    }
}