using System;
using System.Collections.Generic;

namespace CSharpSpeedRush.Models
{
    /// <summary>
    /// Manages the race logic and game state
    /// </summary>
    public class RaceManager
    {
        private Car _selectedCar;
        private Track _track;
        private double _currentFuel;
        private int _currentSpeed;
        private double _timeRemaining;
        private Queue<PlayerAction> _actionHistory;

        /// <summary>
        /// Gets the current fuel level
        /// </summary>
        public double CurrentFuel => _currentFuel;

        /// <summary>
        /// Gets the current speed
        /// </summary>
        public int CurrentSpeed => _currentSpeed;

        /// <summary>
        /// Gets the time remaining
        /// </summary>
        public double TimeRemaining => _timeRemaining;

        /// <summary>
        /// Gets the current lap
        /// </summary>
        public int CurrentLap => _track?.CurrentLap ?? 0;

        /// <summary>
        /// Gets the total laps
        /// </summary>
        public int TotalLaps => _track?.TotalLaps ?? 0;

        /// <summary>
        /// Gets the lap progress percentage
        /// </summary>
        public double LapProgress => _track?.LapProgress ?? 0;

        /// <summary>
        /// Gets whether the race is over
        /// </summary>
        public bool IsRaceOver { get; private set; }

        /// <summary>
        /// Gets the race result message
        /// </summary>
        public string RaceResult { get; private set; }

        /// <summary>
        /// Initializes a new instance of the RaceManager class
        /// </summary>
        /// <param name="car">The selected car</param>
        public RaceManager(Car car)
        {
            _selectedCar = car ?? throw new ArgumentNullException(nameof(car));
            _track = new Track(5);
            _currentFuel = car.MaxFuel;
            _currentSpeed = 0;
            _timeRemaining = 100; // Start with 100 time units
            _actionHistory = new Queue<PlayerAction>();
            IsRaceOver = false;
        }

        /// <summary>
        /// Processes a player action
        /// </summary>
        /// <param name="action">The action to perform</param>
        /// <exception cref="InvalidOperationException">Thrown when action is invalid</exception>
        public void ProcessAction(PlayerAction action)
        {
            if (IsRaceOver)
                throw new InvalidOperationException("Race is already over");

            _actionHistory.Enqueue(action);

            switch (action)
            {
                case PlayerAction.SpeedUp:
                    _currentSpeed = Math.Min(_currentSpeed + 20, _selectedCar.MaxSpeed);
                    _currentFuel -= _selectedCar.FuelConsumptionRate * 1.5;
                    _timeRemaining -= 2;
                    break;

                case PlayerAction.MaintainSpeed:
                    _currentFuel -= _selectedCar.FuelConsumptionRate;
                    _timeRemaining -= 1;
                    break;

                case PlayerAction.PitStop:
                    if (_currentFuel >= _selectedCar.MaxFuel)
                        throw new InvalidOperationException("Fuel tank is already full");
                    
                    _currentFuel = _selectedCar.MaxFuel;
                    _currentSpeed = 0;
                    _timeRemaining -= 5;
                    break;
            }

            // Update lap progress
            bool lapCompleted = _track.UpdateProgress(_currentSpeed);
            
            // Check race conditions
            if (_currentFuel <= 0)
            {
                IsRaceOver = true;
                RaceResult = "Race Over - Out of Fuel!";
            }
            else if (_timeRemaining <= 0)
            {
                IsRaceOver = true;
                RaceResult = "Race Over - Out of Time!";
            }
            else if (_track.IsRaceComplete)
            {
                IsRaceOver = true;
                RaceResult = "Congratulations! You won the race!";
            }
        }

        /// <summary>
        /// Gets the action history
        /// </summary>
        public Queue<PlayerAction> GetActionHistory()
        {
            return new Queue<PlayerAction>(_actionHistory);
        }
    }
}