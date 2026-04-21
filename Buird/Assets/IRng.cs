public interface IRng
{
    int Seed { get; }
    float Range(float min, float max);
    int Range(int minInclusive, int maxExclusive);
}