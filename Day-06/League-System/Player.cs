namespace League_System;

public class Player : IComparable
{
    public string Name { get; set; }
    public Role Role { get; set; }
    public int TshirtNumber { get; set; }

    public Player(string name, Role role, int tshirt)
    {
        Name = name;
        Role = role;
        TshirtNumber = tshirt;
    }

    public override string ToString()
    {
        return $"{Name} - {Role} - #{TshirtNumber}";
    }

    public int CompareTo(object? obj)
    {

        Player passed = (Player)obj;
        return TshirtNumber.CompareTo(passed.TshirtNumber);
    }
}

