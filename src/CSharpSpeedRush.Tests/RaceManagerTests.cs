using System;
using Xunit;
using CSharpSpeedRush.Models;

namespace CSharpSpeedRush.Tests
{
    public class RaceManagerTests
    {
        [Fact]
        public void ProcessAction_SpeedUp_ConsumesFuel()
        {
            // Arrange
            var car = new Car(CarType.Sports);
            var manager = new RaceManager(car);
            double initialFuel = manager.CurrentFuel;

            // Act
            manager.ProcessAction(PlayerAction.SpeedUp);

            // Assert
            Assert.True(manager.CurrentFuel < initialFuel);
        }

        [Fact]
        public void ProcessAction_PitStop_RefuelsToMax()
        {
            // Arrange
            var car = new Car(CarType.Eco);
            var manager = new RaceManager(car);
            
            // First, consume some fuel
            manager.ProcessAction(PlayerAction.SpeedUp);
            double fuelAfterSpeed = manager.CurrentFuel;

            // Act
            manager.ProcessAction(PlayerAction.PitStop);

            // Assert
            Assert.Equal(car.MaxFuel, manager.CurrentFuel);
        }

        [Fact]
        public void Race_CompletesAfterFiveLaps()
        {
            // Arrange
            var car = new Car(CarType.Balanced);
            var manager = new RaceManager(car);

            // Act - Simulate completing 5 laps
            for (int i = 0; i < 30; i++) // Multiple actions to complete laps
            {
                if (!manager.IsRaceOver)
                {
                    manager.ProcessAction(PlayerAction.MaintainSpeed);
                }
            }

            // Assert
            Assert.True(manager.IsRaceOver);
            Assert.Contains("won", manager.RaceResult.ToLower());
        }

        [Fact]
        public void ProcessAction_InvalidPitStop_ThrowsException()
        {
            // Arrange
            var car = new Car(CarType.Sports);
            var manager = new RaceManager(car);

            // Act & Assert
            var exception = Assert.Throws<InvalidOperationException>(() => 
                manager.ProcessAction(PlayerAction.PitStop));
            Assert.Contains("full", exception.Message);
        }
    }
}