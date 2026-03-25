using System;

namespace CSharpSpeedRush.Models
{
    /// <summary>
    /// Represents the possible car types in the game
    /// </summary>
    public enum CarType
    {
        Sports,
        Eco,
        Balanced
    }

    /// <summary>
    /// Represents the possible player actions
    /// </summary>
    public enum PlayerAction
    {
        SpeedUp,
        MaintainSpeed,
        PitStop
    }
}