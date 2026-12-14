using UnityEngine;
using PixelSwap;

public class Sentinelle : MonoBehaviour

{
    public Transform pointStart;
    public Transform Hero;
    public Transform pointEnd;
    public float vitesse;
    private Vector3 destinationActuelle;
    bool versend;
    public BoxCollider2D corps;
    
    public BoxCollider2D zoneDuMob;
    public float CDfire = 1.5f;
    private float HitAutorise;
    public bool attaqueDeclenchee;
    private float momentDuDepart;
    public float distanceX;
    public float ecartY;
    public GameObject BDF;
    public float distanceY;
    public float ecartX;
    public float dureePause = 1f;
    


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
     ecartX = (transform.position.x - Hero.position.x);
     distanceX = Mathf.Abs(ecartX);
     ecartY = (transform.position.y - Hero.position.y);
     distanceY = Mathf.Abs(ecartY);
     if (distanceY < 2 && distanceX < 5 && Time.time >= momentDuDepart)
     {
            GameObject bouleTiree = Instantiate(BDF, transform.position, Quaternion.identity);
            Vector2 directionTir =( Hero.position - bouleTiree.transform.position).normalized;
            Rigidbody2D corpsBoule = bouleTiree.GetComponent<Rigidbody2D>();
            corpsBoule.linearVelocity = directionTir * 6;
            momentDuDepart = dureePause + Time.time;
            attaqueDeclenchee = true;
     }
    }
}
