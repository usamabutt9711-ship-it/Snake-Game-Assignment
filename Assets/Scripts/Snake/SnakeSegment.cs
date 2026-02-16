using UnityEngine;
using TMPro;

public class SnakeSegment : MonoBehaviour
{
    private int index;
    private PathRecorder recorder;
    private TMP_Text text;

    void Awake()
    {
        text = GetComponentInChildren<TMP_Text>();
    }

    public void Init(int index, PathRecorder recorder, int number)
    {
        this.index = index;
        this.recorder = recorder;
        text.text = number.ToString();
    }

    void Update()
    {
        int target = index * 10;

        if (recorder.positions.Count > target)
            transform.position = recorder.positions[target];
    }
}
