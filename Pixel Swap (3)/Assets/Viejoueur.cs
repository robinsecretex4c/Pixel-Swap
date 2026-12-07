using UnityEngine;

public class Viejoueur : MonoBehaviour
{
    public int coeurs = 3;

    public void PerdreUnCoeur()
    {
        if (coeurs > 0 )
        {
            coeurs = (coeurs - 1);
        }
       
    }
}