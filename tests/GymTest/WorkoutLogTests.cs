using GymTracker;
using Xunit;
namespace GymTracker.Tests;

//Unit tests for the WorkoutLog class.
//Each test follows the arrange act assert pattern:
//Arrange  set up a new WorkoutLog and any data the test needs
//Act      call the method being tested
//Assert   check the result is what we expect

public class WorkoutLogTests
{
    // Checks that a valid exercise is saved to the log with the right details.
    [Fact]
    public void AddExercise_ValidInput_AddsToLog()
    {
        // arrange
        var log = new WorkoutLog();

        // act
        var exercise = log.AddExercise("Squat", 3, 10, 60);

        // assert
        Assert.Single(log.Exercises);
        Assert.Equal("Squat", exercise.Name);
        Assert.Equal(60, exercise.WeightKg);
    }

    // xtra spaces typed by the user should be removed from the exercise name.
    [Fact]
    public void AddExercise_NameWithSpaces_IsTrimmed()
    {

        var log = new WorkoutLog();
        var exercise = log.AddExercise("  Deadlift  ", 1, 5, 100);
        Assert.Equal("Deadlift", exercise.Name);
    }

    // thopry runs this test once for each inlinedata value,
    // so one test checks empty, whitespace only and null names.
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void AddExercise_EmptyName_ThrowsArgumentException(string? name)
    {
        var log = new WorkoutLog();

        //adding an exercise with no name should be rejected
        Assert.Throws<ArgumentException>(() => log.AddExercise(name!, 3, 10, 50));
    }

    // You can't do zero or negative sets or reps, so these should all be rejected
    [Theory]
    [InlineData(0, 10)]
    [InlineData(-1, 10)]
    [InlineData(3, 0)]
    [InlineData(3, -5)]
    public void AddExercise_InvalidSetsOrReps_ThrowsOutOfRange(int sets, int reps)
    {
        var log = new WorkoutLog();
        Assert.Throws<ArgumentOutOfRangeException>(() => log.AddExercise("Bench Press", sets, reps, 40));
    }

    //negative weight, so it should be rejected.
    [Fact]
    public void AddExercise_NegativeWeight_ThrowsOutOfRange()
    {
        var log = new WorkoutLog();

        Assert.Throws<ArgumentOutOfRangeException>(() => log.AddExercise("Bench Press", 3, 10, -20));
    }

    // An dge case, bodyweight exercises like press ups have no added weight,
    // so 0 kg should be allowed even though negative weight isn't.
    [Fact]
    public void AddExercise_ZeroWeight_IsAllowedForBodyweight()
    {
        var log = new WorkoutLog();
        var exercise = log.AddExercise("Press-ups", 3, 15, 0);
        Assert.Equal(0, exercise.WeightKg);
    }


    //a workout with nothing logged should have a volume of 0
    [Fact]
    public void GetTotalVolume_EmptyLog_ReturnsZero()
    {
        var log = new WorkoutLog();
        Assert.Equal(0, log.GetTotalVolume());
    }

    // Volume = sets x reps x weight, added up across every exercise.
    [Fact]
    public void GetTotalVolume_MultipleExercises_ReturnsSum()
    {

        var log = new WorkoutLog();
        log.AddExercise("Squat", 3, 10, 50);       // 3 x 10 x 50 = 1500
        log.AddExercise("Bench Press", 4, 8, 60);  // 4 x 8 x 60  = 1920
        log.AddExercise("Press-ups", 3, 15, 0);    // bodyweight  = 0
        var total = log.GetTotalVolume();

        //1500 + 1920 + 0
        Assert.Equal(3420, total);
    }


    // The personal best is the heaviest weight logged for that exercise,
    // regardless of the order the sets were added in.
    [Fact]
    public void GetPersonalBest_ReturnsHeaviestWeight()
    {

        var log = new WorkoutLog();
        log.AddExercise("Bench Press", 3, 10, 50);
        log.AddExercise("Bench Press", 3, 5, 70);
        log.AddExercise("Bench Press", 3, 8, 60);
        var best = log.GetPersonalBest("Bench Press");
        Assert.Equal(70, best);
    }

    // Users shouldn't have to match capital letters to find exercise.
    [Fact]
    public void GetPersonalBest_IsCaseInsensitive()
    {
        var log = new WorkoutLog();
        log.AddExercise("Bench Press", 3, 5, 70);
        var best = log.GetPersonalBest("bench press");
        Assert.Equal(70, best);
    }

    // Asking for an exercise that was never logged should give a clear error.
    [Fact]
    public void GetPersonalBest_UnknownExercise_ThrowsKeyNotFound()
    {
        var log = new WorkoutLog();
        log.AddExercise("Squat", 3, 10, 60);
        Assert.Throws<KeyNotFoundException>(() => log.GetPersonalBest("Deadlift"));
    }
}
