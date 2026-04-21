using TMPro;
using UnityEngine;

public class ReplayHud : MonoBehaviour
{
    [SerializeField] private TMP_Text stateText;

    private void Update()
    {
        if (ReplayManager.Instance == null || stateText == null)
            return;

        string mode = "Idle";

        if (ReplayManager.Instance.IsRecording)
            mode = "Recording";
        else if (ReplayManager.Instance.IsPlaying)
            mode = "Playback";

        stateText.text =
            $"Replay: {mode}\n" +
            $"Tick: {ReplayManager.Instance.CurrentTick}\n" +
            $"F1 Start Record\n" +
            $"F2 Stop Record\n" +
            $"F3 Play Last";
    }
}