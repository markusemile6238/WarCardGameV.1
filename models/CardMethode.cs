namespace WarCardGame.models;

public interface ICardMethode
{
    public Card GetNextCard();
    public Queue<Card> AddCards();
   // public void ShuffleCard(Deck deck);

}



  