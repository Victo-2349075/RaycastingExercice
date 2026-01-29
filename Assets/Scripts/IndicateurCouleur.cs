using UnityEngine;

public class IndicateurCouleur : MonoBehaviour
{
    public PlacementRaycast placementRaycast;
    // Renderer de l’objet sur lequel ce script est attaché
    private Renderer rend;

    void Awake()
    {
        // Récupère automatiquement le Renderer de l’objet
        rend = GetComponent<Renderer>();
    }

    void Update()
    {
        if (placementRaycast != null)
        {
            // Met à jour la couleur du matériau
            // pour qu’elle corresponde à la couleur sélectionnée
            rend.material.color = placementRaycast.currentColor;
        }
    }
}
