using UnityEngine;

public class HaloManager : MonoBehaviour
{
    public static HaloManager Instance;

    [SerializeField]
    Transform objective;
    [SerializeField]
    GameObject haloObject;

    [SerializeField]
    [Range(0f, 180f)]
    [Tooltip("Rotation which will start to fade")]
    float rotationStartOpacity;

    [SerializeField]
    [Range(0f, 180f)]
    [Tooltip("Rotation which opacity must be 0")]
    float rotationTurnOff;

    [SerializeField]
    [Range(0f, 1f)]
    float speed;

    Material material;


    private void Awake()
    {
        if (Instance != null)
        {
            DestroyImmediate(gameObject);
            return;
        }

        Instance = this;
        material = haloObject.GetComponent<Renderer>().material;

        if (objective != null)
        {
            SetObjective(objective.gameObject);
        }
    }

    /// <summary>
    /// Set Objective to be seen
    /// </summary>
    /// <param name="obj">Object to be seen</param>
    public void SetObjective(GameObject obj)
    {
        SetObjective(obj.transform);
    }

    /// <summary>
    /// Set Objective to be seen
    /// </summary>
    /// <param name="obj">Object to be seen</param>
    public void SetObjective(Transform obj)
    {
        if (objective == obj) return;

        objective = obj;

        if (obj != null)
        {
            haloObject.SetActive(true);
        }
    }

    /// <summary>
    /// Turn Off the halo
    /// </summary>
    public void TurnOff()
    {
        objective = null;
    }
    
    /// <summary>
    /// Used to set rotations
    /// </summary>
    /// <param name="rotationTurnOff"> If delta is lower than this, the halo will not display </param>
    /// <param name="rotationStartOpacity">If delta is bigger than this, the halo will start fading</param>
    public void SetRotation (float rotationTurnOff, float rotationStartOpacity)
    {
        this.rotationTurnOff = rotationTurnOff;
        this.rotationStartOpacity = rotationStartOpacity;
    }

 
 
    void Update()
    {
        if (objective == null)
        {
            if (haloObject.activeInHierarchy)
            {
                haloObject.SetActive(false);
            }

            return;
        }

        Vector3 forwardXZ = new Vector3(haloObject.transform.right.x, 0, haloObject.transform.right.z);
        Vector3 toObjectiveXZ = new Vector3(objective.position.x - haloObject.transform.position.x, 0, objective.position.z - haloObject.transform.position.z);

        // Calculamos el ángulo en el plano XZ (ignorando el eje Y)
        float angles = Vector3.SignedAngle(forwardXZ, toObjectiveXZ, Vector3.up);
        float anglesAbs = Mathf.Abs(angles);
        
        if (anglesAbs < rotationTurnOff)
        {
            if (haloObject.activeInHierarchy)
            {
                haloObject.SetActive(false);
            }
        }
        else
        {
            if (!haloObject.activeInHierarchy)
            {
                haloObject.SetActive(true);
            }

            if (angles > 0)
            {
                //Izquierda
                material.mainTextureScale = -Vector2.one;
            }
            else
            {
                //Derecha
                material.mainTextureScale = Vector2.one;
            }

            if (anglesAbs < rotationStartOpacity)
            {
                float opacity = (anglesAbs - rotationTurnOff) / (rotationStartOpacity - rotationTurnOff);

                Color color = material.color;
                color.a = opacity;

                material.color = color;
            }

            material.mainTextureOffset = new Vector2(material.mainTextureOffset.x - (Time.deltaTime * speed), 1);
        }
    }
}
