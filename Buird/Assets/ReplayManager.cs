using System;
using System.Collections.Generic;
using UnityEngine;

public class ReplayManager : MonoBehaviour
{
    public static ReplayManager Instance { get; private set; }

    [Header("Tick")]
    [SerializeField] private int tickRate = 50;
    [SerializeField] private int maxReplaySeconds = 30;

    [Header("Scene refs")]
    [SerializeField] private PlayerController player;
    [SerializeField] private GameObject platform;
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private PointSpawner pointSpawner;
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private GameObject pointPrefab;

    public int CurrentTick { get; private set; }
    public bool IsRecording { get; private set; }
    public bool IsPlaying { get; private set; }
    public bool LiveInputEnabled => !IsPlaying;
    public IRng Rng { get; private set; }

    private ReplayData currentRecording;
    private ReplayData lastReplay;
    private int playbackCommandIndex;
    private int maxTicks;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        maxTicks = tickRate * maxReplaySeconds;
        Time.fixedDeltaTime = 1f / tickRate;
    }

    private void Start()
    {
        ResetSimulationWithSeed(Environment.TickCount);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1))
            StartRecording();

        if (Input.GetKeyDown(KeyCode.F2))
            StopRecording();

        if (Input.GetKeyDown(KeyCode.F3))
            PlayLastReplay();
    }

    private void FixedUpdate()
    {
        if (player == null) return;

        CurrentTick++;

        if (IsRecording && currentRecording != null && CurrentTick >= maxTicks)
            StopRecording();

        if (IsPlaying)
        {
            ExecutePlaybackCommandsForCurrentTick();

            if (lastReplay != null && CurrentTick >= lastReplay.totalTicks)
                StopReplay();
        }
    }

    public void StartRecording()
    {
        if (IsPlaying)
            return;

        int seed = Environment.TickCount;

        currentRecording = new ReplayData
        {
            tickRate = tickRate,
            seed = seed,
            totalTicks = 0,
            snapshot = CaptureSnapshot(),
            commands = new List<ReplayCommand>()
        };

        IsRecording = true;
        CurrentTick = 0;
        ResetSimulationWithSeed(seed);

        Debug.Log($"[Replay] Recording started from current state. Seed={seed}");
    }

    public void StopRecording()
    {
        if (!IsRecording || currentRecording == null)
            return;

        currentRecording.totalTicks = CurrentTick;
        lastReplay = currentRecording;
        currentRecording = null;
        IsRecording = false;

        Debug.Log($"[Replay] Recording stopped. Ticks={lastReplay.totalTicks}, Commands={lastReplay.commands.Count}");
    }

    public void RecordCommand(ReplayCommandType type, float valueX = 0f, float valueY = 0f)
    {
        if (!IsRecording || currentRecording == null)
            return;

        currentRecording.commands.Add(new ReplayCommand(CurrentTick, type, valueX, valueY));
    }

    public void PlayLastReplay()
    {
        if (lastReplay == null)
        {
            Debug.LogWarning("[Replay] No replay available.");
            return;
        }

        RestoreSnapshot(lastReplay.snapshot);
        ResetSimulationWithSeed(lastReplay.seed);

        CurrentTick = 0;
        playbackCommandIndex = 0;
        IsPlaying = true;

        Debug.Log("[Replay] Playback started from recorded snapshot.");
    }

    private void StopReplay()
    {
        IsPlaying = false;
        Debug.Log("[Replay] Playback finished.");
    }

    private void ExecutePlaybackCommandsForCurrentTick()
    {
        if (lastReplay == null || player == null)
            return;

        while (playbackCommandIndex < lastReplay.commands.Count &&
               lastReplay.commands[playbackCommandIndex].tick == CurrentTick)
        {
            player.ExecuteReplayCommand(lastReplay.commands[playbackCommandIndex]);
            playbackCommandIndex++;
        }
    }

    private void ResetSimulationWithSeed(int seed)
    {
        Rng = new SeededRng(seed);
    }

    private ReplaySnapshot CaptureSnapshot()
    {
        ReplaySnapshot snapshot = new ReplaySnapshot();

        Rigidbody2D playerRb = player.GetComponent<Rigidbody2D>();
        snapshot.playerPosition = player.transform.position;
        snapshot.platformPosition = platform.transform.position;
        snapshot.playerVelocity = playerRb.linearVelocity;
        snapshot.playerRbSimulated = playerRb.simulated;

        snapshot.score = GameManager.Instance.Score;
        snapshot.isGameOver = GameManager.Instance.IsGameOver;

        snapshot.enemySpawnerTimer = enemySpawner.Timer;
        snapshot.pointSpawnerTimer = pointSpawner.Timer;

        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        foreach (Enemy enemy in enemies)
        {
            SpawnedObjectState state = new SpawnedObjectState
            {
                position = enemy.transform.position,
                velocity = Vector2.zero,
                magnetActive = false
            };
            snapshot.enemies.Add(state);
        }

        PointItem[] points = FindObjectsByType<PointItem>(FindObjectsSortMode.None);
        foreach (PointItem point in points)
        {
            SpawnedObjectState state = new SpawnedObjectState
            {
                position = point.transform.position,
                velocity = Vector2.zero,
                magnetActive = point.MagnetActive
            };
            snapshot.points.Add(state);
        }

        return snapshot;
    }

    private void RestoreSnapshot(ReplaySnapshot snapshot)
    {
        ClearRuntimeObjects();

        GameManager.Instance.ResetGameState();
        GameManager.Instance.SetScore(snapshot.score);
        GameManager.Instance.SetGameOverState(snapshot.isGameOver);

        Rigidbody2D playerRb = player.GetComponent<Rigidbody2D>();
        player.transform.position = snapshot.playerPosition;
        platform.transform.position = snapshot.platformPosition;
        playerRb.linearVelocity = snapshot.playerVelocity;
        playerRb.simulated = snapshot.playerRbSimulated;

        enemySpawner.Timer = snapshot.enemySpawnerTimer;
        pointSpawner.Timer = snapshot.pointSpawnerTimer;

        foreach (SpawnedObjectState enemyState in snapshot.enemies)
        {
            Instantiate(enemyPrefab, enemyState.position, Quaternion.identity);
        }

        foreach (SpawnedObjectState pointState in snapshot.points)
        {
            GameObject go = Instantiate(pointPrefab, pointState.position, Quaternion.identity);
            if (go.TryGetComponent(out PointItem item))
            {
                item.GetInfoPlayer(player.transform);
                item.MagnetActive = pointState.magnetActive;
            }
        }
    }

    private void ClearRuntimeObjects()
    {
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        foreach (Enemy enemy in enemies)
            Destroy(enemy.gameObject);

        PointItem[] points = FindObjectsByType<PointItem>(FindObjectsSortMode.None);
        foreach (PointItem point in points)
            Destroy(point.gameObject);
    }
}