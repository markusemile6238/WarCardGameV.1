using WarCardGame.enums;
namespace WarCardGame.models;



public class GameCard
{
     private Queue<Card> _deck = new Queue<Card>();



     public List<char> AllColors = Enum.GetValues<CardColor>().Cast<CardColor>().Select(e=>(char)e).ToList();
     public List<(string, int)> AllValues = Enum.GetValues<CardValue>().Cast<CardValue>().Select(e=>(e.ToString(),(int)e)).ToList();

     public GameCard()
     {
         CreateDeck();
         this.ShuffleCard();
     }
     
    private void CreateDeck()
    {
        for(int i=0; i<AllColors.Count;i++)
        {
            for (int j = 0; j < AllValues.Count; j++)
            {
                Card card = new Card(v:AllValues[j].Item2,c:AllColors[i],n:AllValues[j].Item1);
                _deck.Enqueue(new Card(v:AllValues[j].Item2,c:AllColors[i],n:AllValues[j].Item1));
            }
        }
    }

    private void ShuffleCard()
    {
        List<Card> allValeurToList= _deck.ToList();
         this._deck.Clear();
        Random m = new Random();
        allValeurToList = allValeurToList.OrderBy(c=>Guid.NewGuid()).ToList();
        foreach (Card card in allValeurToList)
        {
            _deck.Enqueue(card);                                
        }
    }
    
    public void DiscardNumOfCard(int n)
    {
        int numberOfCarteToDiscard = _deck.Count() % n;
        for (int i = 0; i < numberOfCarteToDiscard; i++)
        {
            _deck.Dequeue();
        }
    }

    public Card GetNextCard()
    {
        return _deck.Dequeue();
    }

    public int CountCard()
    {
        return _deck.Count;
    }

    public  List<Queue<Card>> Distribute(int numberOfPlayer)
    {
        List<Queue<Card>> lqc = new List<Queue<Card>>();
        for (int i = 0; i < numberOfPlayer; i++)
        {
            lqc.Add(new Queue<Card>());
        }

        for (int i = 0; i <_deck.Count; i++)
        {
            int index = i % numberOfPlayer;
            lqc[index].Enqueue(_deck.ElementAt(i));
        }
        
        return lqc;
    }
}