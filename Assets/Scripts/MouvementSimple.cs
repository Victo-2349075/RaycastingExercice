using UnityEngine;

public class MouvementSimple : MonoBehaviour
{
    public float amplitude = 2f;
    public float vitesse = 2f;

    private Vector3 positionInitiale;

    void Start()
    {
        positionInitiale = transform.position;
    }

    void Update()
    {
        //  Calcule un décalage avec une fonction sinus
        // Time.time augmente continuellement
        float offset = Mathf.Sin(Time.time * vitesse) * amplitude;
        // Déplace l’objet sur l’axe X (droite et gauche)
        transform.position = positionInitiale + Vector3.right * offset;
    }
}
