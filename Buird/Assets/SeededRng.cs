using System;

public class SeededRng : IRng
{
    private readonly System.Random random;
    public int Seed { get; }

    public SeededRng(int seed)
    {
        Seed = seed;
        random = new System.Random(seed);
    }

    public float Range(float min, float max)
    {
        double t = random.NextDouble();
        return (float)(min + (max - min) * t);
    }

    public int Range(int minInclusive, int maxExclusive)
    {
        return random.Next(minInclusive, maxExclusive);
    }
}