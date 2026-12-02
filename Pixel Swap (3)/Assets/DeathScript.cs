using UnityEngine;

public class DeathScript : MonoBehaviour
{
    public CollisionChecker Check;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Check.isHit == true)
        {
            Destroy(gameObject);
        }
    }
}
