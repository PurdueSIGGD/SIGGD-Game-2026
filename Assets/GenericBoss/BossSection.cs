using UnityEngine;

public class BossSection : MonoBehaviour
{
    private int pointsInUse = 0;
    public void AddPoint()
    {
        pointsInUse++;
    }

    // Update is called once per frame
    public void RemovePoint()
    {
        pointsInUse--;
    }

    public int GetPointsInUse()
    {
        return pointsInUse;
    }
}
