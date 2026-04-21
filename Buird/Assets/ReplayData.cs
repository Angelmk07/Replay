using System;
using System.Collections.Generic;

[Serializable]
public class ReplayData
{
    public int tickRate;
    public int seed;
    public int totalTicks;
    public ReplaySnapshot snapshot;
    public List<ReplayCommand> commands = new();
}