using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AllyAI : MonoBehaviour
{
    public static readonly List<AllyAI> All = new List<AllyAI>();

    public float detectRadius = 1000f;
    public float attackRange = 2.5f;
    public float damage = 5f;
    public float attackCooldown = 1f;

    private NavMeshAgent agent;
    private Transform enemyBase;
    private float nextAttackTime = 0f;

    public static AllyAI Nearest(Vector3 position, float radius)
    {
        AllyAI best = null;
        float bestDist = radius;
        foreach (AllyAI ally in All)
        {
            if (ally == null) continue;
            float d = Vector3.Distance(position, ally.transform.position);
            if (d <= bestDist)
            {
                best = ally;
                bestDist = d;
            }
        }
        return best;
    }

    void OnEnable()
    {
        All.Add(this);
    }

    void OnDisable()
    {
        All.Remove(this);
    }

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.stoppingDistance = attackRange * 0.9f;
        enemyBase = BaseHealth.FindEnemyBase();
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsFinished) return;

        Transform enemy = NearestEnemy(detectRadius);
        Transform goal = enemy != null ? enemy : enemyBase;
        if (goal == null) return;

        agent.SetDestination(goal.position);

        if (Time.time < nextAttackTime) return;

        Transform enemyInReach = NearestEnemy(attackRange);
        if (enemyInReach != null)
        {
            EnemyHealth enemyHealth = enemyInReach.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
                nextAttackTime = Time.time + attackCooldown;
            }
        }
        else if (enemyBase != null && Vector3.Distance(transform.position, enemyBase.position) <= attackRange)
        {
            BaseHealth baseHealth = enemyBase.GetComponent<BaseHealth>();
            if (baseHealth != null)
            {
                baseHealth.TakeDamage(damage);
                nextAttackTime = Time.time + attackCooldown;
            }
        }
    }

    Transform NearestEnemy(float radius)
    {
        Transform best = null;
        float bestDist = radius;
        foreach (GameObject enemy in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            float d = Vector3.Distance(transform.position, enemy.transform.position);
            if (d <= bestDist)
            {
                best = enemy.transform;
                bestDist = d;
            }
        }
        return best;
    }
}
