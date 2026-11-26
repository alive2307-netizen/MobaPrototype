using UnityEngine;
using UnityEngine.AI;

public class AllySpawner : MonoBehaviour
{
    public GameObject minionPrefab;
    public float spawnInterval = 4f;
    public int maxAllies = 6;
    public float spawnDistance = 3f;

    private float nextSpawn = 0f;

    void Update()
    {
        if (Time.timeScale == 0f) return;
        if (GameManager.Instance != null && GameManager.Instance.IsFinished) return;
        if (minionPrefab == null) return;
        if (Time.time < nextSpawn) return;
        if (AllyAI.All.Count >= maxAllies) return;

        Vector3 spawnPos = transform.position + transform.forward * spawnDistance;
        if (NavMesh.SamplePosition(spawnPos, out NavMeshHit hit, 3f, NavMesh.AllAreas))
        {
            spawnPos = hit.position;
        }

        GameObject ally = Instantiate(minionPrefab, spawnPos, Quaternion.identity);
        Strip<EnemyAI>(ally);
        Strip<EnemyAttack>(ally);
        ally.tag = "Untagged";
        ally.AddComponent<AllyAI>();
        MinionTint.Apply(ally, Color.blue);

        nextSpawn = Time.time + spawnInterval;
    }

    static void Strip<T>(GameObject go) where T : MonoBehaviour
    {
        T component = go.GetComponent<T>();
        if (component == null) return;
        component.enabled = false;
        Destroy(component);
    }
}
