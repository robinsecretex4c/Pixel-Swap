using PixelSwap;
using UnityEngine;

public class ZoneTeteMob : MonoBehaviour
{
public Viejoueur vieDuHero;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void OnTriggerEnter2D(Collider2D Collision)
    {
        if(Collision.gameObject == vieDuHero.gameObject && Collision.attachedRigidbody.linearVelocityY < 0 )
        {
            Debug.Log("tête toucher");
            Destroy(transform.parent.gameObject);

        }
    }
}
