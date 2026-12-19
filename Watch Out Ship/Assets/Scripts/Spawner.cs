using UnityEngine;

public class Spawner : MonoBehaviour
{
    public Faller hazardPrefab;
    public Faller coinPrefab;

    [Header("Spawn rate")]
    public float startInterval = 0.8f;  
    public float minInterval = 0.2f;    

    [Header("Fall speed")]
    public float startFallSpeed = 6f;
    public float maxFallSpeed = 16f;

    [Header("Difficulty")]
    public float rampSeconds = 60f;     
    public float coinChance = 0.25f;     

    [Header("Area")]
    public float limitX = 4.5f;
    public float spawnY = 10f;

    float timer;

    void Update()
    {
        if (!GameManager.Instance.IsPlaying) return;

        timer -= Time.deltaTime;
        if (timer > 0f) return;

        float t = Mathf.Clamp01(GameManager.Instance.RunTime / rampSeconds);
        timer = Mathf.Lerp(startInterval, minInterval, t);

        float speed = Mathf.Lerp(startFallSpeed, maxFallSpeed, t);
        SpawnOne(speed);

        float extraChance = Mathf.Lerp(0f, 0.6f, t);
        if (Random.value < extraChance) SpawnHazard(speed);
    }

    void SpawnOne(float speed)
    {
        bool coin = Random.value < coinChance;
        if (coin) Spawn(coinPrefab, speed * 0.8f);
        else Spawn(hazardPrefab, speed);
    }

    void SpawnHazard(float speed)
    {
        Spawn(hazardPrefab, speed);
    }

    void Spawn(Faller prefab, float speed)
    {
        Vector3 pos = new Vector3(Random.Range(-limitX, limitX), spawnY, 0f);
        Faller f = Instantiate(prefab, pos, Quaternion.identity);
        f.fallSpeed = speed + Random.Range(-0.5f, 0.5f);
    }
}