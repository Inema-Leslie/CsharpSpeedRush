using System;
using System.Windows;
using System.Windows.Controls;
using CSharpSpeedRush.Models;

namespace CSharpSpeedRush
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private RaceManager _raceManager;
        private Car _selectedCar;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void CarComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CarComboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                if (selectedItem.Tag != null)
                {
                    string carType = selectedItem.Tag.ToString();
                    _selectedCar = new Car((CarType)Enum.Parse(typeof(CarType), carType));
                    StartRaceButton.IsEnabled = true;
                    StatusLabel.Content = $"Selected: {_selectedCar.Name} - Click Start Race to begin!";
                }
            }
        }

        private void StartRaceButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedCar != null)
            {
                _raceManager = new RaceManager(_selectedCar);
                
                // Enable action buttons
                SpeedUpButton.IsEnabled = true;
                MaintainSpeedButton.IsEnabled = true;
                PitStopButton.IsEnabled = true;
                StartRaceButton.IsEnabled = false;
                CarComboBox.IsEnabled = false;

                UpdateUI();
                StatusLabel.Content = "Race started! Make your move...";
            }
        }

        private void SpeedUpButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_raceManager != null)
                {
                    _raceManager.ProcessAction(PlayerAction.SpeedUp);
                    UpdateUI();
                    CheckRaceOver();
                }
            }
            catch (Exception ex)
            {
                StatusLabel.Content = $"Error: {ex.Message}";
            }
        }

        private void MaintainSpeedButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_raceManager != null)
                {
                    _raceManager.ProcessAction(PlayerAction.MaintainSpeed);
                    UpdateUI();
                    CheckRaceOver();
                }
            }
            catch (Exception ex)
            {
                StatusLabel.Content = $"Error: {ex.Message}";
            }
        }

        private void PitStopButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_raceManager != null)
                {
                    _raceManager.ProcessAction(PlayerAction.PitStop);
                    UpdateUI();
                    CheckRaceOver();
                }
            }
            catch (Exception ex)
            {
                StatusLabel.Content = $"Error: {ex.Message}";
            }
        }

        private void UpdateUI()
        {
            if (_raceManager != null && _selectedCar != null)
            {
                LapLabel.Content = $"{_raceManager.CurrentLap}/{_raceManager.TotalLaps}";
                LapProgressBar.Value = _raceManager.LapProgress / 100;
                FuelProgressBar.Value = _raceManager.CurrentFuel / _selectedCar.MaxFuel;
                TimeProgressBar.Value = _raceManager.TimeRemaining / 100;
                SpeedLabel.Content = $"{_raceManager.CurrentSpeed} km/h";
            }
        }

        private void CheckRaceOver()
        {
            if (_raceManager != null && _raceManager.IsRaceOver)
            {
                SpeedUpButton.IsEnabled = false;
                MaintainSpeedButton.IsEnabled = false;
                PitStopButton.IsEnabled = false;
                CarComboBox.IsEnabled = true;
                StartRaceButton.IsEnabled = true;
                StatusLabel.Content = _raceManager.RaceResult;
            }
        }
    }
}