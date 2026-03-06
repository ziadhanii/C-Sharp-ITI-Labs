namespace League_System;

public class Team
{
    public string CoachName { get; set; }

    Player[] Players;

    public Team(string coachName, Player[] players)
    {
        CoachName = coachName;
        Players = players;
    }

    public Player this[int tshirtNumber]
    {
        get
        {
            foreach (var p in Players)
            {
                if (p.TshirtNumber == tshirtNumber)
                    return p;
            }

            return null;
        }

        set
        {
            for (int i = 0; i < Players.Length; i++)
            {
                if (Players[i].TshirtNumber == tshirtNumber)
                {
                    Players[i] = value;
                }
            }
        }
    }

    public override string ToString()
    {
        string result = $"Coach: {CoachName}\n";

        foreach (var p in Players)
            result += p + "\n";

        return result;
    }
}