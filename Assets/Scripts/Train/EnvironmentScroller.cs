using UnityEngine;

public class EnvironmentScroller : MonoBehaviour
{
    public TrainController train;
    public Transform[] pieces;
    public float speedMultiplier = 1f;
    public float zMin = -75f;
    public float zMax = 75f;

    void Update()
    {
        if (train == null || train.CurrentSpeed <= 0f)
        {
            return;
        }

        float distance = train.CurrentSpeed * speedMultiplier * Time.deltaTime;
        float loopLength = zMax - zMin;

        for (int i = 0; i < pieces.Length; i++)
        {
            Transform piece = pieces[i];
            if (piece == null)
            {
                continue;
            }

            Vector3 pos = piece.localPosition;
            pos.z -= distance;

            if (pos.z < zMin)
            {
                pos.z += loopLength;
            }

            piece.localPosition = pos;
        }
    }
}