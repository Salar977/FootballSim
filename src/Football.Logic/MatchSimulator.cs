using Football.Core.Entities;
using static System.Formats.Asn1.AsnWriter;

namespace Football.Logic;

public class MatchSimulator
{
    private readonly Team _home;
    private readonly Team _away;
    private readonly List<MatchEvent> _commentary = new();

    public MatchSimulator(Team home, Team away)
    {
        _home = home;
        _away = away;
    }

    public void SimulateMatch()
    {
        for (int minute = 1; minute <= 90; minute++)
        {
            SimulateMinute(minute);
        }
        if (_home.Goals > _away.Goals)
        {
            _commentary.Add(new MatchEvent
            {
                Minute = 95,
                Description = $"{_home.Name} Wins the Game!"
            });
        }
        else if (_away.Goals > _home.Goals)
        {
            _commentary.Add(new MatchEvent
            {
                Minute = 95,
                Description = $"{_away.Name} Wins the Game!"
            });
        }
        else
        {
            _commentary.Add(new MatchEvent
            {
                Minute = 95,
                Description = $"It's a tie between {_home.Name} and {_away.Name}!"
            });
        }
    }

    private void SimulateMinute(int minutes)
    {
        var action = Random.Shared.Next(0, 100);

        if (_home.Players.Count == 0 || _away.Players.Count == 0) return;

        if (action < 10)
        {
            var scorer = _home.Players[Random.Shared.Next(_home.Players.Count)];
            
            _commentary.Add(new MatchEvent
            {
                Minute = minutes,
                Description = $"'{minutes}' GOAL! {_home.Name} scores! {scorer.Name} finds the net!"
            });
            _home.Goals++;
            _commentary.Add(new MatchEvent
            {
                Minute = minutes,
                Description = $"'{minutes}' {_home.Name} {_home.Goals}:{_away.Goals} {_away.Name}"
            });

        }
        else if (action < 20)
        {
            var scorer = _away.Players[Random.Shared.Next(_away.Players.Count)];
            _commentary.Add(new MatchEvent
            {
                Minute = minutes,
                Description = $"'{minutes}' GOAL! {_away.Name} scores! {scorer.Name} with a brilliant strike."
            });
            _away.Goals++;
            _commentary.Add(new MatchEvent
            {
                Minute = minutes,
                Description = $"'{minutes}' {_home.Name} {_home.Goals}:{_away.Goals} {_away.Name}"
            });
            
        }
        else if (action < 25)
        {
            var foul = _home.Players[Random.Shared.Next(_home.Players.Count)];
            var victim = _away.Players[Random.Shared.Next(_away.Players.Count)];
            _commentary.Add(new MatchEvent
            {
                Minute = minutes,
                Description = $"'{minutes}' FOUL! {foul.Name} takes down {victim.Name}! The Referee has given a yellow card!"
            });
        }
        else if (action < 30)
        {
            var foul = _away.Players[Random.Shared.Next(_away.Players.Count)];
            var victim = _home.Players[Random.Shared.Next(_home.Players.Count)];
            _commentary.Add(new MatchEvent
            {
                Minute = minutes,
                Description = $"'{minutes}' FOUL! {foul.Name} takes down {victim.Name}! The Referee has given a yellow card!"
            });
        }
    }

    public IEnumerable<MatchEvent> GetCommentary() => _commentary;
}