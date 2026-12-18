using System.Globalization;

namespace GymTracker;

// Entry point for the console version of the gym tracker.
// All the real logic lives in WorkoutLog. This file just handles the menu
// and turning whatever the user types into something WorkoutLog can use.
public static class Program
{
    public static void Main()
    {
        var log = new WorkoutLog();
        var running = true;

        Console.WriteLine("=== Gym Tracker ===");

        while (running)
        {
            ShowMenu();
            var choice = Console.ReadLine();

            // ReadLine gives back null if the input stream ends (Ctrl+Z, or input piped in).
            // Without this check the loop would spin forever printing "not a valid option".
            if (choice == null)
            {
                break;
            }

            switch (choice.Trim())
            {
                case "1":
                    LogExercise(log);
                    break;
                case "2":
                    ShowTotalVolume(log);
                    break;
                case "3":
                    ShowPersonalBest(log);
                    break;
                case "4":
                    ListExercises(log);
                    break;
                case "5":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Not a valid option, pick 1-5.");
                    break;
            }
        }

        Console.WriteLine("Good session. See you next time!");
    }

    private static void ShowMenu()
    {
        Console.WriteLine();
        Console.WriteLine("1. Log an exercise");
        Console.WriteLine("2. View total volume");
        Console.WriteLine("3. View personal best");
        Console.WriteLine("4. List exercises");
        Console.WriteLine("5. Exit");
        Console.Write("Choose an option: ");
    }

    private static void LogExercise(WorkoutLog log)
    {
        var name = Ask("Exercise name: ");
        var sets = AskForInt("Sets: ");
        var reps = AskForInt("Reps: ");
        var weight = AskForWeight("Weight in kg (0 for bodyweight): ");

        // Any of these being null means the input ended halfway through, so just bail out
        if (name == null || sets == null || reps == null || weight == null)
        {
            return;
        }

        try
        {
            var exercise = log.AddExercise(name, sets.Value, reps.Value, weight.Value);
            Console.WriteLine($"Logged {exercise.Name}: {exercise.Sets} x {exercise.Reps} @ {exercise.WeightKg} kg");
        }
        catch (ArgumentException ex)
        {
            // WorkoutLog does the real validation (empty name, 0 sets, negative weight).
            // ArgumentOutOfRangeException inherits from ArgumentException, so this catches both.
            Console.WriteLine($"Couldn't log that: {ex.Message}");
        }
    }

    private static void ShowTotalVolume(WorkoutLog log)
    {
        Console.WriteLine($"Total volume: {log.GetTotalVolume():N1} kg");
    }

    private static void ShowPersonalBest(WorkoutLog log)
    {
        var name = Ask("Which exercise? ");
        if (name == null)
        {
            return;
        }

        try
        {
            var best = log.GetPersonalBest(name);
            Console.WriteLine($"Personal best for {name.Trim()}: {best} kg");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (KeyNotFoundException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private static void ListExercises(WorkoutLog log)
    {
        if (log.Exercises.Count == 0)
        {
            Console.WriteLine("Nothing logged yet.");
            return;
        }

        for (var i = 0; i < log.Exercises.Count; i++)
        {
            var e = log.Exercises[i];
            Console.WriteLine($"{i + 1}. {e.Name}: {e.Sets} x {e.Reps} @ {e.WeightKg} kg (volume {e.Volume:N1})");
        }
    }

    private static string? Ask(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine();
    }

    // Keeps asking until it gets a whole number. Returns null only if input runs out.
    private static int? AskForInt(string prompt)
    {
        while (true)
        {
            var input = Ask(prompt);
            if (input == null)
            {
                return null;
            }

            if (int.TryParse(input, out var value))
            {
                return value;
            }

            Console.WriteLine("That needs to be a whole number, try again.");
        }
    }

    private static double? AskForWeight(string prompt)
    {
        while (true)
        {
            var input = Ask(prompt);
            if (input == null)
            {
                return null;
            }

            // InvariantCulture so "62.5" always works, whatever the PC's region settings are.
            // Sneaky one: double.TryParse happily accepts "NaN" and "Infinity", which would
            // slip past the negative-weight check and wreck the totals, so IsFinite blocks them.
            if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
                && double.IsFinite(value))
            {
                return value;
            }

            Console.WriteLine("That needs to be a number like 60 or 62.5, try again.");
        }
    }
}