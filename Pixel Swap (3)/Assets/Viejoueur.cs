using UnityEngine;

public class Viejoueur : MonoBehaviour
{
    public int coeurs = 3;
    public Transform Spawn;
    public Vector3 positionRespawn;
    public Viejoueur vieDuHero;

    void Start()
    {
        positionRespawn = Spawn.position;
    }
    public void PerdreUnCoeur()
    {
        if (coeurs > 0)
        {
            coeurs = (coeurs - 1);
            if (coeurs == 0)
            {
                Debug.Log("héros mort");
                transform.position = positionRespawn;
                coeurs = 3;
            }
        }
    }
    
    void Update()
    {
        if (transform.position.y < -6)
        {
            Debug.Log("héros a cassé sa pipe");
            transform.position = positionRespawn;
            coeurs = 3;
        }
    }   
}