namespace GymTracker;

public class Exercise
{
    public Exercise(string name, int sets, int reps, double weightKg)
    {
        Name = name;
        Sets = sets;
        Reps = reps;
        WeightKg = weightKg;
    }

    public string Name { get; }
    public int Sets { get; }
    public int Reps { get; }
    public double WeightKg { get; }

    public double Volume => Sets * Reps * WeightKg;
}
