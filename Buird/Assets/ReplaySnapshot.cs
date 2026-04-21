using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ReplaySnapshot
{
    public Vector3 playerPosition;
    public Vector3 platformPosition;
    public Vector2 playerVelocity;
    public bool playerRbSimulated;

    public int score;
    public bool isGameOver;

    public float enemySpawnerTimer;
    public float pointSpawnerTimer;

    public List<SpawnedObjectState> enemies = new();
    public List<SpawnedObjectState> points = new();
}
