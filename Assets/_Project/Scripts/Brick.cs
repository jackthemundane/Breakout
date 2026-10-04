using UnityEngine;

public class Brick : MonoBehaviour
{
    public static event System.Action BrickDestroyed;

    void OnCollisionEnter2D(Collision2D collision)
    {
        GameObject collisionObject = collision.gameObject;

        if (collisionObject.TryGetComponent(out Ball _))
        {
            Destroy(gameObject);
            BrickDestroyed();
        }
    }
}
