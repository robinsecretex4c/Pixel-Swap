using UnityEngine;

public class bombercomportement : MonoBehaviour
{
    public Transform Hero;
    public Viejoueur vieDuHero;
    public float ecartX;
    public float distanceX;
    public float ecartY;
    public float distanceY;
    public bool attaqueDeclenchee;
    public bool chargeCommence;
    public float dureePause = 1f;
    private float momentDuDepart;
    private float directionCharge;
    public Rigidbody2D corps;
    public float vitesseCharge;
    public bool SpriteRenderer = false;
    public Transform effetMort;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame
    void Update()
    {
        ecartX = (transform.position.x - Hero.position.x);
        distanceX = Mathf.Abs(ecartX);

        ecartY = (transform.position.y - Hero.position.y);
        distanceY = Mathf.Abs(ecartY);
        if (distanceY < 2 && distanceX < 5 && (attaqueDeclenchee == false))
        {
            Debug.Log("héros détecté");
            momentDuDepart = dureePause + Time.time;
            attaqueDeclenchee = true;
        }
        if (attaqueDeclenchee == true && Time.time >= momentDuDepart && (chargeCommence == false))
        {
            if (ecartX < 0)
            {
                directionCharge = 1;
            }
            else
            {
                directionCharge = -1;
            }
            Debug.Log("Le bomber part");
            chargeCommence = true;
        }
    }
    void FixedUpdate()
    {
        if (chargeCommence == true)
        {
            corps.linearVelocityX = (vitesseCharge * (directionCharge));
        }

    }
    void OnCollisionEnter2D(Collision2D Collision)
    {
        if (Collision.gameObject == Hero.gameObject)
        {
            Debug.Log("Le héro est toucher");
            vieDuHero.PerdreUnCoeur();
            Debug.Log("il reste" + vieDuHero.coeurs + "coeurs");
            effetMort.SetParent(null);
            effetMort.position = transform.position + Vector3.up * 0.5f;
            
            effetMort.gameObject.SetActive(true);
            Destroy(effetMort.gameObject,1f);
            Destroy(gameObject);
           
        }
    }

}
