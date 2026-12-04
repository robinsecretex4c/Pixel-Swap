using UnityEngine;

public class CollisionChecker : MonoBehaviour
{
    public bool isHit = false;
    public BoxCollider2D hitbox;
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        isHit = true;
    }
}
