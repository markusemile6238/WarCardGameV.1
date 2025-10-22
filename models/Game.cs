namespace WarCardGame.models;


public class Game
{
    private int _result;
    private int _numberOfPlayer;
    private GameCard _gameCards = new GameCard();
    private List<Player> players = new List<Player>();

    private Action<Player> noMoreCard;
    private Action gameOver;

    public Game()
    {
        noMoreCard = OnPlayerLost;
        gameOver = GameOver;
        StartGame();
    }

    private void OnPlayerLost(Player player)
    {
        Console.WriteLine($"{player.name} has no more cards and is eliminated");
        this.players.Remove(player);
    }



    private void StartGame()
    {

        do
        {
            Console.WriteLine("Please enter a number of player ! :");
        } while (!int.TryParse(Console.ReadLine(), out _result) || _result < 2);

        _numberOfPlayer = _result;

        // we calculate the number of cards to discard
        _gameCards.DiscardNumOfCard(_numberOfPlayer);

        // we distribute cards among the players
        List<Queue<Card>> playerDecks = _gameCards.Distribute(_numberOfPlayer);

        for (int i = 0; i < _numberOfPlayer; i++)
        {
            players.Add(new Player(name: $"Player{i + 1}", hands: playerDecks[i]));
        }






        while (players.Count > 1)
        {
            NextSleeve();

        }

    }

    private void GameOver()
    {
        Console.WriteLine($" GAME OVER !!! {players.ElementAt(0).name} won the game !");

    }

    private void CheckAllDeckBeforeNextSleeve()
    {
        List<Player> eliminedPlayer = players.Where(p => p.CheckZeroCard()).ToList();
        foreach (Player player in eliminedPlayer)
        {
            noMoreCard?.Invoke(player);
            players.Remove(player);
            if (players.Count == 1)
            {
                gameOver?.Invoke();
            }
        }
    }


    private void DisplayDecks()
    {
        
        foreach (Player player in players)
        {
            {
                Console.WriteLine($"{player.name} reste {player.ControleDeck()}");
            }
        }
    }
    private void DisplayDiscard()
    {
        Console.WriteLine("------------discard list -----------------");
        foreach (Player player in players)
        {
            {
                Console.WriteLine($"{player.name} à écarter {String.Join(',', player.GetDiscarded().ToList().Select(x => x.value.ToString()))}");
            }
        }
    }


    private void Discarding(List<Player> p)
    {
        foreach (Player player in p)
        {
            player.Discard(player.DropNextCard());
        }
    }

    private void PickUpDiscardingCards(Player p)
    {
        Console.WriteLine(p.name);
        DisplayDiscard();
       
        foreach (Player player in players)
        {
            p.AddCards(player.GetDiscarded().ToArray());
            player.ResetDiscard();
        }
    }

    private List<Player> CheckWhoWon(List<Player> lesPlayers = null)
    {

        lesPlayers = lesPlayers ?? players; ;
        Console.WriteLine($"NOMbre de check : {lesPlayers.Count}");


        foreach (Player player in lesPlayers)
        {
            Console.WriteLine($" {player.name} had {player.PeekNextCard().value}");
        }

        List<int> hands = lesPlayers.Select(x => x.PeekNextCard().value).ToList();

        /* affichage controle */

        int maxValue = hands.Max();

        List<Player> winners = players.Where(p => p.PeekNextCard().value == maxValue).ToList();

        return winners;
    }

    private void DropedCardOfPlayers()
    {
        foreach (Player player in players)
        {
            foreach (Card card in player.GetDiscarded())
            {
                Console.WriteLine($"{player.name} had discard [ {card.value} ]");
            }
        }
    }

    // Start sleeves
    private void NextSleeve(List<Player> p = null)
    {

        CheckAllDeckBeforeNextSleeve();

        List<Player> thePlayers = (p ?? players).ToList();

        foreach (Player player in thePlayers) {
            Console.WriteLine($"******* { player.name }");
        }

        Console.WriteLine("------------first deck list -----------------");
        List<Player> winners = CheckWhoWon(thePlayers);
        DisplayDecks();

        if (winners.Count == 1)
        {
            Player w = winners[0];
            Discarding(thePlayers);
            Console.WriteLine($"gagnant : {w.name}");
            PickUpDiscardingCards(w);

            Console.WriteLine("------------second deck list -----------------");
            DisplayDecks();
            Console.ReadLine(); 
            NextSleeve();

        }
        else
        {
            Console.WriteLine("\n----------------------------------- BATAILLE --------------------------------------\n");
            Discarding(thePlayers);

            foreach (Player winner in winners)
            {
                winner.Discard(winner.DropNextCard());
            }

            List<Player> loosers = thePlayers.Except(winners).ToList();
            foreach (Player looser in loosers)
            {
                thePlayers.Remove(looser);
            }

            DisplayDiscard();
            Console.WriteLine("------------in battle deck list -----------------");
            DisplayDecks();
            Console.ReadLine();
            Console.WriteLine($"nb de players{thePlayers.Count}");
            NextSleeve(thePlayers);
        }





    }





}