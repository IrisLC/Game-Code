using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Assertions;

/// <summary>
/// The Monobehaviour for the basic enemy type
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
public class EnemyBody : MonoBehaviour, IControllable
{
    /// <summary>
    /// The EnemyBrain component that controls this body
    /// </summary>
    EnemyBrain Controller;
    /// <summary>
    /// The animation controller for this body
    /// </summary>
    Animator AnimationController;

    /// <summary>
    /// The list of StateTransitions that this Enemy can do
    /// </summary>
    [SerializeField] List<StateTransition> Transitions;

    /// <summary>
    /// How fast the body can move
    /// </summary>
    [Header("Navigation")]
    [SerializeField] float Speed;
    [SerializeField] float SlowSpeed;
    [SerializeField] float FastSpeed;
    public enum Speeds { Normal, Slow, Fast }
    public Speeds CurrentSpeed = Speeds.Normal;
    /// <summary>
    /// The NavMeshAgent on this body
    /// </summary>
    public NavMeshAgent Nav { get; private set; }

    /// <summary>
    /// The state the enemy will start in
    /// </summary>
    [SerializeReference] IState InitialState;

    [SerializeField] EnemyData Data;

    [SerializeField] AudioClip attackClip;
    private AudioSource audioSource;

    /// <summary>
    /// How much damage to deal to the player
    /// </summary>
    [SerializeField] float DamageAmount = 10;



    public bool UsesSpikes;
    public SpikePool spikePool;

    /// <summary>
    /// The player in the maze
    /// </summary>
    PlayerMain Player;

#if UNITY_EDITOR
    /// <summary>
    /// If Debug.Log commands should be called, modified with DebugCommands
    /// </summary>
    internal static bool isDebugging;
#endif

    [SerializeField] bool AttackWithoutAnimation;

    void Awake()
    {

        // Makes sure initialState has been set
        Assert.IsNotNull(InitialState);

        Nav = gameObject.GetComponent<NavMeshAgent>();
        AnimationController = GetComponent<Animator>();

        if (UsesSpikes)
        {
            // If the enemy uses spikes then they don't get affected by the slow
            int areaIndex = NavMesh.GetAreaFromName("Spike");
            if (areaIndex != -1)
            {
                Nav.SetAreaCost(areaIndex, 1);
            }
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        Player = ServiceLocator<PlayerMain>.GetService();
        // Create the controller
        Controller = new EnemyBrain(this, Data, InitialState, Transitions);
    }

    // Update is called once per frame
    void Update()
    {
        Controller?.Tick();
        Nav.speed = GetSpeed();
    }

    public void Move(Vector3 target)
    {
        Nav.SetDestination(target);
    }

    public Transform GetTransform() => transform;

    public void Attack()
    {
        if (AttackWithoutAnimation)
        {
            DamagePlayer();
        }
        else
        {
#if UNITY_EDITOR
            if (isDebugging) Debug.Log(AnimationController.GetBool("isAttacking?"));
#endif
            AnimationController.SetBool("isAttacking?", true);
            if (attackClip == null)
            {

            }
            else
            {
                audioSource.PlayOneShot(attackClip);
            }

        }

    }

    /// <summary>
    /// Damages the player and turns off attack animation
    /// </summary>
    public void DamagePlayer()
    {
#if UNITY_EDITOR
        if (isDebugging) Debug.Log("Attack");
#endif
        Player.damagePlayer(DamageAmount);
        AnimationController.SetBool("isAttacking?", false);
    }

    public float GetSpeed()
    {
        switch (CurrentSpeed)
        {
            case Speeds.Slow:
                return SlowSpeed;
            case Speeds.Fast:
                return FastSpeed;
            default:
                return Speed;
        }
    }
}
