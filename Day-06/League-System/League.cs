namespace League_System;

public class League
{
    public string LeagueName { get; set; }

    Team[] Teams;

    public League(string name, Team[] teams)
    {
        LeagueName = name;
        Teams = teams;
    }

    public Team this[string coachName]
    {
        get
        {
            foreach (var t in Teams)
            {
                if (t.CoachName == coachName)
                    return t;
            }

            return null;
        }
    }

    public override string ToString()
    {
        string result = $"League: {LeagueName}\n";

        foreach (var t in Teams)
            result += t + "\n";

        return result;
    }
}