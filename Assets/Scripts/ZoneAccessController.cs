using UnityEngine;

public class ZoneAccessController : MonoBehaviour
{
    [SerializeField] private float zoneBoundaryPadding = 1f;

    private Vector3 lastAllowedPosition;
    private int lastBlockedZone;
    private float nextBlockMessageTime;

    private void Start()
    {
        lastAllowedPosition = transform.position;
    }

    private void LateUpdate()
    {
        int zoneNumber = GetZoneNumber(transform.position);
        if (GameManager.Instance == null || GameManager.Instance.CanHuntZone(zoneNumber))
        {
            lastAllowedPosition = transform.position;
            return;
        }

        transform.position = lastAllowedPosition;

        if (Time.time >= nextBlockMessageTime || lastBlockedZone != zoneNumber)
        {
            GameManager.Instance.ShowLockedZoneMessage(zoneNumber);
            lastBlockedZone = zoneNumber;
            nextBlockMessageTime = Time.time + 1.5f;
        }
    }

    private int GetZoneNumber(Vector3 position)
    {
        bool rightSide = position.x > zoneBoundaryPadding;
        bool leftSide = position.x < -zoneBoundaryPadding;
        bool upperSide = position.z > zoneBoundaryPadding;
        bool lowerSide = position.z < -zoneBoundaryPadding;

        if (rightSide && lowerSide)
        {
            return 2;
        }

        if (leftSide && upperSide)
        {
            return 3;
        }

        if (rightSide && upperSide)
        {
            return 4;
        }

        return 1;
    }
}
