using Football.Core.Entities;
using Football.Core.Enums;

namespace Football.Logic.Factories;

public static class TeamFactory
{
    public static List<Player> Generate()
    {
        var players = new List<Player>();

        // Define positions for a standard 4-4-2 formation
        var positions = new List<Position>()
        {
            Position.Goalkeeper,
            Position.Defender, Position.Defender, Position.Defender, Position.Defender,
            Position.Midfielder, Position.Midfielder, Position.Midfielder, Position.Midfielder,
            Position.Forward, Position.Forward
        };

        for (int i = 0; i < positions.Count; i++)
        {
            var player = new Player
            {
                Name = PlayerNames.Names[Random.Shared.Next(PlayerNames.Names.Count)],
                Skill = Random.Shared.Next(60, 100),
                Stamina = Random.Shared.Next(50, 100),
                Position = positions[i],
            };

            players.Add(player);
        }

        return players;
    }
}