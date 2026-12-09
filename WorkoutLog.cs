namespace GymTracker;

public class WorkoutLog
{
    private readonly List<Exercise> exercises = new();

    public IReadOnlyList<Exercise> Exercises => exercises;

    public Exercise AddExercise(string name, int sets, int reps, double weightKg)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Exercise name cannot be empty.", nameof(name));
        }

        if (sets <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(sets), "Sets must be greater than zero.");
        }

        if (reps <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(reps), "Reps must be greater than zero.");
        }

        if (weightKg < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(weightKg), "Weight cannot be negative.");
        }

        var exercise = new Exercise(name.Trim(), sets, reps, weightKg);
        exercises.Add(exercise);
        return exercise;
    }

    public double GetTotalVolume()
    {
        return exercises.Sum(e => e.Volume);
    }

    public double GetPersonalBest(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Exercise name cannot be empty.", nameof(name));
        }

        var matching = exercises
            .Where(e => e.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (matching.Count == 0)
        {
            throw new KeyNotFoundException($"No exercise called '{name}' has been logged.");
        }

        return matching.Max(e => e.WeightKg);
    }
}
