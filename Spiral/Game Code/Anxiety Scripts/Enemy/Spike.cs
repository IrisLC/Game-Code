using UnityEngine;

[RequireComponent(typeof(CapsuleCollider))]
public class Spike : MonoBehaviour
{
    [SerializeField] float damageAmount = 1;
    [SerializeField] float damageInterval = 1.5f;
    [SerializeField] float timeAlive = 10;
    PlayerMain player;
    public SpikePool Parent;

    void Awake()
    {
        // remove the parent so the spikes don't follow the enemy around
        transform.SetParent(null);

    }

    void OnEnable()
    {
        Invoke(nameof(DisableTimer), timeAlive);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = ServiceLocator<PlayerMain>.GetService();
    }

    void OnDisable()
    {
        CancelInvoke(nameof(DisableTimer));
    }

    void DisableTimer()
    {
        gameObject.SetActive(false);
        Parent.DespawnSpike(this);
    }

    public void ResetTimer()
    {
        CancelInvoke(nameof(DisableTimer));
        Invoke(nameof(DisableTimer), timeAlive);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            CancelInvoke(nameof(DealDamage));
            InvokeRepeating(nameof(DealDamage), 0, damageInterval);
        }
        else if (other.CompareTag("Enemy"))
        {
            EnemyBody body = other.gameObject.GetComponent<EnemyBody>();
            if (!body.UsesSpikes)
            {
                body.CurrentSpeed = EnemyBody.Speeds.Slow;
            }
        }
    }

    void OnTriggerStay(Collider other)
    {
        player.isSlow = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            CancelInvoke(nameof(DealDamage));
            player.isSlow = false;
        }
        else if (other.CompareTag("Enemy"))
        {
            EnemyBody body = other.gameObject.GetComponent<EnemyBody>();
            if (!body.UsesSpikes)
            {
                body.CurrentSpeed = EnemyBody.Speeds.Normal;
            }
        }
    }

    void DealDamage()
    {
        player.damagePlayer(damageAmount);
    }
}
