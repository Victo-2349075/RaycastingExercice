using UnityEngine;
using UnityEngine.InputSystem;

public class PlacementRaycast : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject cubePrefab;

    [Header("Raycast")]
    public LayerMask layerMask;

    [Header("Couleur actuelle")]
    public Color currentColor = Color.red;

    private PlayerInputActions inputActions;

    void Awake()
    {
        // Créer une instance des Input Actions
        inputActions = new PlayerInputActions();
    }

    void OnEnable()
    {
        // IMPORTANT : Activer les actions
        inputActions.Enable();
       

        // S'abonner à l'événement "performed"
        inputActions.Player.Tap.performed += OnPlace;
        inputActions.Player.Delete.performed += OnDelete;

        // Changement de couleur selon les touches
        inputActions.Player.SelectColor1.performed += _ => ChangeColor(Color.red);
        inputActions.Player.SelectColor2.performed += _ => ChangeColor(Color.green);
        inputActions.Player.SelectColor3.performed += _ => ChangeColor(Color.blue);
        inputActions.Player.SelectColor4.performed += _ => ChangeColor(Color.yellow);
        inputActions.Player.SelectColor5.performed += _ => ChangeColor(Color.magenta);
    }

    void OnDisable()
    {
        // IMPORTANT : Se désabonner pour éviter les erreurs
        inputActions.Player.Tap.performed -= OnPlace;
        inputActions.Player.Delete.performed -= OnDelete;
        
        inputActions.Disable();

    }

    // Méthodes appelées par les événements
    void OnPlace(InputAction.CallbackContext context)
    {
        //  vérifier que la caméra et la souris existent
        if (Camera.main == null || Mouse.current == null) return;
        // Récupérer la position de la souris à l’écran
        Vector2 mousePos = Mouse.current.position.ReadValue();
        // Créer un rayon depuis la caméra vers la souris
        Ray ray = Camera.main.ScreenPointToRay(mousePos);

        //début du raycast
        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, layerMask))
        {
            if (hit.collider.name == "Sol")
            {
                GameObject cube = Instantiate(
                    cubePrefab,
                    hit.point,
                    
                    Quaternion.FromToRotation(Vector3.up, hit.normal)
                );

                cube.tag = "Cube";
                cube.GetComponent<Renderer>().material.color = currentColor;
            }
        }
        // Affiche le rayon en rouge dans la Scene (debug)
        Debug.DrawRay(ray.origin, ray.direction * 100f, Color.red, 1f);

    }

    void OnDelete(InputAction.CallbackContext context)
    {

        if (Camera.main == null || Mouse.current == null) return;

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mousePos);

        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, layerMask))
        {
            if (hit.collider.CompareTag("Cube"))
            {
                Destroy(hit.collider.gameObject);
            }
        }
        Debug.DrawRay(ray.origin, ray.direction * 100f, Color.red, 1f);

    }




    void ChangeColor(Color newColor)
    {
        // Met à jour la couleur actuelle
        currentColor = newColor;

        Debug.Log("Couleur changée : " + newColor);
    }
}
