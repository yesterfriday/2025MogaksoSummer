using UnityEngine;

public class HoopSpawner : MonoBehaviour
{
    public Transform hoopTransform;   // ∞Ò¥Î
    public Vector2 zRange = new Vector2(3f, 6f);
    public Vector2 xRange = new Vector2(-1.5f, 1.5f);          // ∞Ò¥Î ≥Ù¿Ã¥¬ ∞Ì¡§

    public void RandomizeHoop()
    {
        float randX = Random.Range(xRange.x, xRange.y);
        float randZ = Random.Range(zRange.x, zRange.y);
        hoopTransform.position = new Vector3(randX, hoopTransform.position.y, randZ);
    }
}