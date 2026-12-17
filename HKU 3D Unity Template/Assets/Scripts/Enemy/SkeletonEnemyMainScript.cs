using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;

public class SkeletonEnemyMainScript : MonoBehaviour
{
    private enum skeletonEnemyState
    {
        Inactive,
        Roaming,
        Chasing,
        Orbit,
        Attacking,
        Dead
    }

    private NavMeshAgent skeleNavMeshAgent;
    private Animator skeleAnimator;

    private float attackDistance;
    private float pathUpdateDelay = 0.2f;
    private float pathUpdateDeadline;

    private float nextAttackIn;

    [Header("EnemyStats")] //Ye Ye Ye move all this to some other script idgaf rn
    [SerializeField] private Vector2 attackSpeedRange; //Min And Max time to do next attack

    [SerializeField] private Transform target;
    [SerializeField] private Collider weaponCollider;
    [SerializeField] private HittableComponent hittableComponent;
    [SerializeField] private AudioEventSO attackSFX;

    [SerializeField] private skeletonEnemyState currentState = skeletonEnemyState.Inactive;

    [Header("HealthStats")]
    [SerializeField] private int maxHealth;
    [SerializeField] private GameObject igniteVFX;
    [SerializeField] private Transform igniteVFXLocation;

    private int currentHealth;

    private bool isIgnited;
    

    private void Awake()
    {
        skeleNavMeshAgent = GetComponent<NavMeshAgent>();
        skeleAnimator = GetComponent<Animator>();
    }

    private void Start()
    {
        attackDistance = skeleNavMeshAgent.stoppingDistance;
        currentHealth = maxHealth;
        isIgnited = false;
    }

    private void OnEnable()
    {
        if (hittableComponent)
        {
            hittableComponent.OnHit += HandleHit;
        }
    }

    private void OnDisable()
    {
        if (hittableComponent)
        {
            hittableComponent.OnHit -= HandleHit;
        }
    }

    private void Update()
    {
        UpdateAnimatorStats();

        switch (currentState)
        {
            case skeletonEnemyState.Inactive:
                HandleInactive();
                break;
            case skeletonEnemyState.Roaming:
                HandleRoaming();
                break;
            case skeletonEnemyState.Chasing:
                HandleChasing();
                break;
            case skeletonEnemyState.Orbit:
                HandleOrbit();
                break;
            case skeletonEnemyState.Attacking:
                HandleAttacking();
                break;
            case skeletonEnemyState.Dead:
                HandleDead();
                break;
        }
    }

    private void UpdateAnimatorStats()
    {
        skeleAnimator.SetFloat("Speed", skeleNavMeshAgent.desiredVelocity.sqrMagnitude);
    }

    private void HandleInactive()
    {

    }

    private void HandleRoaming()
    {

    }

    private void HandleChasing()
    {
        if (inRange())
        {
            ChangeState(skeletonEnemyState.Orbit);
            return;
        }
        LookAtTarget();
        UpdatePath();
    }

    private void HandleOrbit()
    {
        if (!inRange())
        {
            ChangeState(skeletonEnemyState.Chasing);
        }

        LookAtTarget();

        if (Time.time >= nextAttackIn)
        {
            ChangeState(skeletonEnemyState.Attacking);
            ExecuteAttack();
        }
    }

    private void HandleAttacking()
    {

    }

    private void HandleDead()
    {

    }

    private void ExecuteAttack()
    {
        nextAttackIn = 5f; //Just a simple delay so the enemy doesnt try again?
        int attack = UnityEngine.Random.Range(0, 2);

        if (attack != 0)
        {
            skeleAnimator.SetTrigger("Slash");
        }
        else
        {
            skeleAnimator.SetTrigger("Stab");
        }
    }

    private void LookAtTarget()
    {
        Vector3 lookPosition = target.position - transform.position;
        lookPosition.y = 0f;
        Quaternion rotation = Quaternion.LookRotation(lookPosition);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotation, 0.2f);
    }

    private void UpdatePath()
    {
        if (Time.time >= pathUpdateDeadline)
        {
            pathUpdateDeadline = Time.time + pathUpdateDelay;
            skeleNavMeshAgent.SetDestination(target.position);
        }
    }

    private bool inRange()
    {
        return Vector3.Distance(transform.position, target.position) < attackDistance;
    }

    private void HandleHit(int damage)
    {
        currentHealth -= damage;

        if (!isIgnited)
        {
            isIgnited = true;
            //Instantiate(igniteVFX, igniteVFXLocation.transform);
        }

        if(currentHealth <= 0 && currentState != skeletonEnemyState.Dead)
        {
            GetComponent<Collider>().enabled = false; //Niet clean but its fine
            skeleAnimator.SetTrigger("Die");
            ChangeState(skeletonEnemyState.Dead);
            CombatTargetFinder.RemoveFromTargetPool(this.transform);
            CombatTargetFinder.Instance.RetryCombatLock();
        }
    }

    private void ChangeState(skeletonEnemyState newState)
    {
        if(currentState == skeletonEnemyState.Dead)
        {
            return;
        }
        currentState = newState;
    }

    public void PlayerIndistance(Transform player)
    {
        target = player;
        ChangeState(skeletonEnemyState.Chasing);
    }

    public void EnableWeaponCollider() //Yucky this shouldnt be in this script either but who gaf
    {
        weaponCollider.enabled = true;
    }

    public void DisableWeaponCollider()
    {
        weaponCollider.enabled = false;
    }

    public void ReturnToOrbit()
    {
        nextAttackIn = Time.time + UnityEngine.Random.Range(attackSpeedRange.x, attackSpeedRange.y);
        
        ChangeState(skeletonEnemyState.Orbit);
    }
}
