# Testing Strategy

## Unit Testing Approach
Using xUnit framework for unit tests focusing on core game logic.

## Test Cases

### 1. Fuel Consumption Test
**Purpose**: Verify that speeding up consumes fuel
**Method**: `ProcessAction_SpeedUp_ConsumesFuel`
**Expected**: Fuel level decreases after Speed Up action

### 2. Pit Stop Refuel Test
**Purpose**: Verify pit stop refuels to maximum
**Method**: `ProcessAction_PitStop_RefuelsToMax`
**Expected**: Fuel returns to max capacity after pit stop

### 3. Race Completion Test
**Purpose**: Verify race completes after 5 laps
**Method**: `Race_CompletesAfterFiveLaps`
**Expected**: Race ends with winning message

### 4. Exception Test
**Purpose**: Verify invalid pit stop throws exception
**Method**: `ProcessAction_InvalidPitStop_ThrowsException`
**Expected**: InvalidOperationException when trying to refuel full tank

## Test Coverage
- Core game mechanics (fuel, speed, time)
- Race progression logic
- Exception handling
- Boundary conditions

## Running Tests
```bash
dotnet test src/CSharpSpeedRush.Tests