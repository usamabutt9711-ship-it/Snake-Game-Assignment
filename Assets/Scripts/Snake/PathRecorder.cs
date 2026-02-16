using System.Collections.Generic;
using UnityEngine;

public class PathRecorder : MonoBehaviour
{
    public List<Vector3> positions = new List<Vector3>();
    public float distance = 0.2f;

    void Update()
    {
        if (positions.Count == 0 ||
            Vector3.Distance(transform.position, positions[0]) > distance)
        {
            positions.Insert(0, transform.position);
        }
    }
}
