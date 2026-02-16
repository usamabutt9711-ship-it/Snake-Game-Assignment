using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class SnakeController : MonoBehaviour
{
    public GameObject segmentPrefab;

    private List<SnakeSegment> segments = new List<SnakeSegment>();
    private PathRecorder recorder;
    private TMP_Text headText;
    private int value = 1;

    void Awake()
    {
        recorder = GetComponent<PathRecorder>();
        headText = GetComponentInChildren<TMP_Text>();
        headText.text = value.ToString();
    }

    void OnEnable()
    {
        GameEvents.OnNumberCollected += AddValue;
    }

    void OnDisable()
    {
        GameEvents.OnNumberCollected -= AddValue;
    }

    void AddValue(int amount)
    {
        value += amount;
        headText.text = value.ToString();
        RebuildSnake();
    }

    void RebuildSnake()
    {
        foreach (var s in segments)
            Destroy(s.gameObject);

        segments.Clear();

        for (int i = 1; i < value; i++)
        {
            GameObject obj = Instantiate(segmentPrefab);
            SnakeSegment seg = obj.GetComponent<SnakeSegment>();
            seg.Init(i, recorder, value - i);
            segments.Add(seg);
        }
    }
}