using System;

namespace CSharpSpeedRush.Models
{
    /// <summary>
    /// Represents the race track
    /// </summary>
    public class Track
    {
        /// <summary>
        /// Gets the total number of laps
        /// </summary>
        public int TotalLaps { get; private set; }

        /// <summary>
        /// Gets the current lap number
        /// </summary>
        public int CurrentLap { get; private set; }

        /// <summary>
        /// Gets the lap progress (0-100%)
        /// </summary>
        public double LapProgress { get; private set; }

        /// <summary>
        /// Initializes a new instance of the Track class
        /// </summary>
        /// <param name="totalLaps">Number of laps in the race</param>
        public Track(int totalLaps)
        {
            TotalLaps = totalLaps;
            CurrentLap = 1;
            LapProgress = 0;
        }

        /// <summary>
        /// Updates lap progress based on speed
        /// </summary>
        /// <param name="speed">Current speed of the car</param>
        /// <returns>True if lap completed, false otherwise</returns>
        public bool UpdateProgress(int speed)
        {
            LapProgress += speed * 0.1; // Speed affects progress
            if (LapProgress >= 100)
            {
                LapProgress = 0;
                CurrentLap++;
                return true;
            }
            return false;
        }

        /// <summary>
        /// Checks if race is complete
        /// </summary>
        public bool IsRaceComplete => CurrentLap > TotalLaps;
    }
}