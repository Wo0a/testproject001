using UnityEngine;

public class SimpleMonsterAI : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float aggroRange = 8f;
    [SerializeField] private float stopDistance = 1.6f;
    [SerializeField] private int zoneNumber = 1;
    [SerializeField] private Transform target;

    private void Awake()
    {
        if (target == null)
        {
            GameObject player = GameObject.Find("Capsule");
            if (player != null)
            {
                target = player.transform;
            }
        }
    }

    private void Update()
    {
        if (target == null)
        {
            return;
        }

        if (GameManager.Instance != null && !GameManager.Instance.CanHuntZone(zoneNumber))
        {
            return;
        }

        Vector3 offset = target.position - transform.position;
        offset.y = 0f;

        float distance = offset.magnitude;
        if (distance > aggroRange || distance <= stopDistance)
        {
            return;
        }

        Vector3 direction = offset.normalized;
        transform.position += direction * moveSpeed * Time.deltaTime;
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            Quaternion.LookRotation(direction, Vector3.up),
            10f * Time.deltaTime);
    }
}
