// FootballGame.ConsoleUI/Program.cs
using Football.Core.Entities;
using Football.Logic;
using Football.Logic.Factories;

var teamA = new Team { Name = "Barcelona", Players = TeamFactory.Generate() };
var teamB = new Team { Name = "Real Madrid", Players = TeamFactory.Generate() };

var match = new MatchSimulator(teamA, teamB);
match.SimulateMatch();

var events = match.GetCommentary().OrderBy(e => e.Minute).ToList();

for (int i = 0; i < events.Count; i++)
{
    Console.WriteLine(events[i].Description);

    if (i < events.Count - 1)
    {
        int delaySeconds = events[i + 1].Minute - events[i].Minute;
        Thread.Sleep(delaySeconds * 1000);
    }
}