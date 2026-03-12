using UnityEngine;

public class PositionPanel : MonoBehaviour
{
    [Space]
    public bool updateHeight = true;

    [Space]
    public bool updatePosition = true;
    public float distanceToPlayer;
    public Vector2 deltaToMiddlePoint;


    [Header("This will not be used unless updatePosition is marked")]
    public bool usePivot = false;
    public Vector3 pivotPosition;

    public bool updateRotation = true;

    [Space]
    public bool onlyInAwake;


    private float fixedHeight;
    private GameObject middle;


    private void Start()
    {
        middle = GameObject.FindGameObjectWithTag("Chest");

        // Cache the initial height if we are not updating it later
        if (!updateHeight)
        {
            fixedHeight = transform.position.y;
        }

        SetPositionAndRotation();
    }

    private void Update()
    {
        if (onlyInAwake || (!updateHeight && !updatePosition))
        {
            enabled = false;
            return;
        }

        SetPositionAndRotation();
    }

    private void SetPositionAndRotation()
    {
        Vector3 newPosition = CalculateNewPosition();

        // Update rotation only if specified
        if (updateRotation)
        {
            UpdateRotation(newPosition);
        }

        // Set the position of the panel
        transform.position = newPosition;
    }

    private Vector3 CalculateNewPosition()
    {
        Vector3 middlePosition = middle.transform.position;
        Vector3 newPosition = transform.position;

        // Update Y coordinate to match the middle object, unless height is fixed
        newPosition.y = updateHeight ? middlePosition.y : fixedHeight;

        if (updatePosition)
        {
            Vector3 forwardDirection = usePivot ? pivotPosition - transform.position : middle.transform.forward;
            forwardDirection.y = 0;  // Flatten the vector to the XZ plane
            forwardDirection.Normalize();

            // Position the panel a specified distance away from the middle object
            newPosition = middlePosition + (forwardDirection * distanceToPlayer);

            // Apply delta offset
            newPosition += new Vector3(deltaToMiddlePoint.x, deltaToMiddlePoint.y, 0);
        }

        return newPosition;
    }

    private void UpdateRotation(Vector3 newPosition)
    {
        Vector3 forwardDirection = usePivot ? pivotPosition - newPosition : middle.transform.forward;
        forwardDirection.y = 0;  // Flatten to XZ plane
        forwardDirection.Normalize();
        transform.forward = forwardDirection;
    }
}

