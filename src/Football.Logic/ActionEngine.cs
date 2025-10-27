using Football.Core.Entities;
using Football.Core.Enums;

namespace Football.Logic;

public static class ActionEngine
{
    public static ActionResult Execute(ActionType type, Player player, Player target = null)
    {
        int effectiveness = player.Skill + player.Stamina / 2;
        int roll = Random.Shared.Next(0, 110);

        return type switch
        {
            ActionType.Pass => new ActionResult
            {
                Success = roll < effectiveness,
                Description = $"{player.Name} attemts a pass... {(roll < effectiveness ? "Success!" : "Intercepted!")}"
            },
            ActionType.Shoot => new ActionResult
            {
                Success = roll < effectiveness - 20,
                Description = $"{player.Name} shoots... {(roll < effectiveness - 20 ? "GOAL!" : "Misses!")}"
            },
            ActionType.Tackle => new ActionResult
            {
                Success = roll < effectiveness,
                Description = $"{player.Name} tackles {(target != null ? target.Name : "")}... {(roll < effectiveness ? "Clean tackle!" : "Foul!")}"
            },
            _ => new ActionResult { Success = false, Description = "Unknown action." }
        };
    }
}