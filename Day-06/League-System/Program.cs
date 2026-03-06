using League_System;

Player p1 = new Player("ziad", Role.Defender, 3);
Player p2 = new Player("Nour", Role.Striker, 9);
Player p3 = new Player("Khaled", Role.Midfielder, 8);

Player p4 = new Player("Youssef", Role.Defender, 5);
Player p5 = new Player("Mahmoud", Role.Striker, 10);
Player p6 = new Player("Hassan", Role.GoalKeeper, 1);

Team team1 = new Team("ahly", new Player[] { p1, p2, p3 });
Team team2 = new Team("zamalek", new Player[] { p4, p5, p6 });

League league = new League("Egypt League", new Team[] { team1, team2 });

Team selectedTeam = league["ahly"];

Console.WriteLine("Selected Team:");

Console.WriteLine(selectedTeam);

Player player = selectedTeam[9];

Console.WriteLine("Player with T shirt 9:");

Console.WriteLine(player);

selectedTeam[9] = new Player("Mohamed Salah", Role.Striker, 11);

Console.WriteLine();
Console.WriteLine("League After Update:");
Console.WriteLine(league);