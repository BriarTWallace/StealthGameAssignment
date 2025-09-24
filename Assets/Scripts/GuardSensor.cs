using UnityEngine;

public class GuardSensor : MonoBehaviour
{
    private Navigator guard;
    private float hearCooldown = 0.5f;
    private float hearTimer = 0f;

    void Awake()
    {
        guard = GetComponentInParent<Navigator>();
        SphereCollider sc = GetComponent<SphereCollider>();
        sc.isTrigger = true;
    }

    void Update()
    {
        if (hearTimer > 0f) hearTimer -= Time.deltaTime;
    }

    void OnTriggerStay(Collider other)
    {
        if (guard == null) return;

        if (other.CompareTag("Player"))
        {
            if (other.TryGetComponent<PlayerController>(out var pc))
            {
                if (!pc.IsSneaking)
                {
                    Vector3 guardEarPos = guard.transform.position + Vector3.up * 1.5f;
                    Vector3 toPlayer = (other.transform.position - guardEarPos);
                    float dist = toPlayer.magnitude;

                    if (Physics.Raycast(guardEarPos, toPlayer.normalized, out RaycastHit hit, dist))
                    {
                        if (hit.collider.CompareTag("Player"))
                        {
                            guard.OnHeard(other.transform.position);
                            hearTimer = hearCooldown;
                        }
                        else
                        {
                            Debug.Log("Sound blocked by " + hit.collider.name);
                        }
                    }
                }
            }
        }
    }
}
