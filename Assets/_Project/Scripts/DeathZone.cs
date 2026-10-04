using UnityEngine;

public class DeathZone : MonoBehaviour
{
    public static event System.Action BallLost;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Ball _))
        {
            BallLost();
        }
    }
}
