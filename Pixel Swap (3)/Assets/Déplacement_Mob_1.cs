using PixelSwap;
using UnityEngine;

public class Déplacement_Mob_1 : MonoBehaviour
{
    public Transform pointStart;
    public Transform pointEnd;
    public float vitesse;
    private Vector3 destinationActuelle;
    bool versend;
    public BoxCollider2D corps;
    public Viejoueur vieDuHero;
    public BoxCollider2D zoneDuMob;
    public float CDHit = 1.5f;
    private float HitAutorise;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
     
        
        destinationActuelle = pointStart.position;
    }

    // Update is called once per frame
    void Update()
    {

        transform.position = Vector3.MoveTowards(transform.position, destinationActuelle, vitesse * Time.deltaTime);
        if (transform.position == destinationActuelle)
        {
            if (versend == false)
             {
                destinationActuelle = pointEnd.position;
                    versend = true;
             }
            else 
             {
                destinationActuelle = pointStart.position;
                versend = false;
             }
        }
    }
    void OnTriggerEnter2D(Collider2D Collision)
    {
        if (Collision.gameObject == vieDuHero.gameObject && Time.time >= HitAutorise && Collision.gameObject == vieDuHero.gameObject && Collision.attachedRigidbody.linearVelocityY >= 0)
        {
            vieDuHero.PerdreUnCoeur();
              HitAutorise = CDHit + Time.time;
        }
    }
}
