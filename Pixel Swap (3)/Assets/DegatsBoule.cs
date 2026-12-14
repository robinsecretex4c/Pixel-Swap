using UnityEngine;

public class DegatsBoule : MonoBehaviour
{
    public Viejoueur vieDuHero;






    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      
    }
    private void OnTriggerEnter2D(Collider2D collision )
    {
        vieDuHero = collision.GetComponent<Viejoueur>();
        if (vieDuHero != null)
        {
            vieDuHero.PerdreUnCoeur();
                 Destroy(gameObject);
                
        }

    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
