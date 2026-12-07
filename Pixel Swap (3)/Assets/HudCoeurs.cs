using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

public class HudCoeurs : MonoBehaviour
{
    public Image coeur1;
    public Image coeur2;
    public Image coeur3;

    public Viejoueur vieDuHero;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
            
    }

    // Update is called once per frame
    void Update()
    {
        coeur3.enabled = vieDuHero.coeurs >= 3;
        coeur2.enabled = vieDuHero.coeurs >= 2;
        coeur1.enabled = vieDuHero.coeurs >= 1;


    }
}
