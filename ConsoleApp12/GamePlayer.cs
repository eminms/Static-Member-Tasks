namespace ConsoleApp2
{
    internal class GamePlayer
    {
        public string PlayerName { get; set; }
        public int Score { get; set; }
        public int PlayerId { get; set; }
        public static int TotalPlayers = 0;
        public static int HighestScore = 0;
        public static int NextId = 1;

        public static GamePlayer[] players = new GamePlayer[0];

        public GamePlayer(string playerName, int score)
        {
            PlayerName = playerName;
            Score = score;
            PlayerId = NextId++;
            Array.Resize(ref players, players.Length + 1);
            players[players.Length - 1] = this;
            TotalPlayers++;
            if (score > HighestScore)
            {
                HighestScore = score;
            }
        }
        public void UpdateScore(int newScore)
        {
            Score = newScore;
            foreach (var player in players)
            {
                if (player.Score > HighestScore)
                    HighestScore = player.Score;
            }
        }
        public static void RemovePlayer()
        {
            if (TotalPlayers == 0) return;
            Array.Resize(ref players, players.Length - 1);
            TotalPlayers--;
            HighestScore = 0;
            foreach (var p in players)
            {
                if (p.Score > HighestScore)
                    HighestScore = p.Score;
            }

        }
        public static void ShowAllInfo()
        {
            Console.WriteLine($"Total Players: {TotalPlayers}");
            Console.WriteLine($"Highest Score: {HighestScore}");
            foreach (var player in players)
            {
                Console.WriteLine($"Player ID: {player.PlayerId}, Name: {player.PlayerName}, Score: {player.Score}");
            }
        }

    }
}
