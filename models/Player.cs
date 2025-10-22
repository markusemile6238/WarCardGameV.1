namespace WarCardGame.models;


public class Player
{
    public string name { get; set; }
    private readonly Queue<Card> _deck;
    private  Queue<Card> _discarded;
    

    public  string ControleDeck()
    {
        return String.Join(',',_deck.Select(c=>c.value.ToString()));
    }

        
    public Player(string name, Queue<Card> hands)
    {
        this.name = name;
        this._deck = hands;
        this._discarded = new Queue<Card>();

    }

    public void AddCards(params Card[] cards)
    {
        foreach (Card c in cards)
        {
          _deck.Enqueue(c);
        }
    }
        
    public Card PeekNextCard()
    {
        return _deck.Peek();
    }

    public Card DropNextCard()
    {
        return _deck.Dequeue();
    }

    public bool CheckZeroCard()
    {
        return _deck.Count == 0;
    }

    public int DeckSize()
    {
        return _deck.Count;
    }
    public void Discard(Card c)
    {
        _discarded.Enqueue(c);
    }

    public void ResetDiscard()
    {
        _discarded.Clear();
    }
    public Queue<Card> GetDiscarded()
    {
        return _discarded;
    }


    
}