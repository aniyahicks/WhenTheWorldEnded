using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySub1 : EnemyBase
{
    protected UnityEngine.AI.NavMeshAgent agent;

    public float walkSpeed = 1f;
    public float attackDamage = 10f;
    public float attackRange = 1.5f;

    private Animator animator;
    private GameObject player;
    private HealthUI playerHealth;

    void Start()
    {

        agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        animator = GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player");
        playerHealth = player.GetComponent<HealthUI>();
    }

    void Update()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);

        if (distanceToPlayer <= attackRange)
        {
            // Attack player if within range
            Attack();
        }
        else
        {
            // Move towards the player
            WalkTowardsPlayer();
        }
    }
    void WalkTowardsPlayer()
    {
        animator.SetBool("isWalking", true);
        transform.LookAt(player.transform);
        transform.position += transform.forward * walkSpeed * Time.deltaTime;
    }

    void Attack()
    {
        animator.SetBool("isWalking", false);
        animator.SetTrigger("isAttack");

        // Deal damage to player
        playerHealth.TakeDamage(attackDamage);


    }

}


   