using System;

namespace CSharpSpeedRush.Models
{
    /// <summary>
    /// Represents a race car with specific attributes
    /// </summary>
    public class Car
    {
        /// <summary>
        /// Gets the name of the car
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// Gets the car type
        /// </summary>
        public CarType Type { get; private set; }

        /// <summary>
        /// Gets the maximum speed of the car
        /// </summary>
        public int MaxSpeed { get; private set; }

        /// <summary>
        /// Gets the fuel consumption rate per action
        /// </summary>
        public double FuelConsumptionRate { get; private set; }

        /// <summary>
        /// Gets the maximum fuel capacity
        /// </summary>
        public double MaxFuel { get; private set; }

        /// <summary>
        /// Initializes a new instance of the Car class
        /// </summary>
        /// <param name="type">The type of car</param>
        public Car(CarType type)
        {
            Type = type;
            
            switch (type)
            {
                case CarType.Sports:
                    Name = "Sports Car";
                    MaxSpeed = 200;
                    FuelConsumptionRate = 15;
                    MaxFuel = 100;
                    break;
                case CarType.Eco:
                    Name = "Eco Car";
                    MaxSpeed = 120;
                    FuelConsumptionRate = 5;
                    MaxFuel = 80;
                    break;
                case CarType.Balanced:
                    Name = "Balanced Car";
                    MaxSpeed = 160;
                    FuelConsumptionRate = 10;
                    MaxFuel = 90;
                    break;
                default:
                    throw new ArgumentException("Invalid car type");
            }
        }
    }
}