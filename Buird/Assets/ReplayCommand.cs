using System;

[Serializable]
public struct ReplayCommand
{
    public int tick;
    public ReplayCommandType type;
    public float valueX;
    public float valueY;

    public ReplayCommand(int tick, ReplayCommandType type, float valueX = 0f, float valueY = 0f)
    {
        this.tick = tick;
        this.type = type;
        this.valueX = valueX;
        this.valueY = valueY;
    }
}