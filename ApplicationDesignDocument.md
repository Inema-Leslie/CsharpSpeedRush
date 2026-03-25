# Application Design Document

## Architecture Overview
The application follows a Model-View-ViewModel (MVVM)-like pattern simplified for WPF:

### Models
- **Car**: Represents the player's vehicle with type-specific attributes
- **Track**: Manages lap progression and race state
- **RaceManager**: Core game logic and state management
- **Enums**: Defines car types and player actions

### View
- **MainWindow**: XAML-based UI with controls for game interaction

### Converters
- **ProgressConverter**: Converts double values for progress bar display

## Data Structures Justification

### Queue for Action History
- **Why Queue?** FIFO structure perfectly represents the sequential nature of player actions
- Maintains the order of moves for potential replay or undo features

### Enum for Car Types and Actions
- Provides type safety and prevents invalid values
- Makes code more readable and maintainable
- Easy to extend with new car types

### List for Car Options
- Simple collection for displaying available cars
- Easy to populate ComboBox in UI

## Design Patterns

### Factory Method (in Car constructor)
- Creates different car types based on enum parameter
- Encapsulates object creation logic

### State Management (RaceManager)
- Centralizes game state and business logic
- Provides clean interface for UI interaction

## UML Diagram
