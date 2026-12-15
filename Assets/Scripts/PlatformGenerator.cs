using FishNet.Object;
using FishNet.Object.Synchronizing;
using UnityEngine;

public class PlatformGenerator : NetworkBehaviour
{
    [SerializeField] GameObject platformPrefab;
    [SerializeField] GameObject smallPlatformPrefab;
    [SerializeField] NetworkObject breakablePlatformPrefab;
    [SerializeField] GameObject finishPrefab;
    
    [SerializeField] int platformCount = 180;
    [SerializeField] float startY = -4f;
    [SerializeField] float xRange = 4f;
    
    [SerializeField] NetworkObject coinPrefab;
    [SerializeField] float coinChance = 0.5f; 
    
    [SerializeField] float gapMinEasy = 1.0f;
    [SerializeField] float gapMaxEasy = 1.8f;
    [SerializeField] float gapMinHard = 1.8f;
    [SerializeField] float gapMaxHard = 2.6f;
    
    [SerializeField] float maxDxEasy = 3f;
    [SerializeField] float maxDxHard = 5f;

    public readonly SyncVar<int> Seed = new SyncVar<int>();
    public float FinishY { get; private set; }
    bool generated;

    void Awake() => Seed.OnChange += OnSeedChanged;
    void OnDestroy() => Seed.OnChange -= OnSeedChanged;

    public override void OnStartServer()
    {
        base.OnStartServer();
        Seed.Value = Random.Range(1, int.MaxValue);
    }

    void SpawnNet(NetworkObject prefab, Vector3 pos)
    {
        if (!IsServerInitialized) return;
        NetworkObject nob = Instantiate(prefab, pos, Quaternion.identity);
        ServerManager.Spawn(nob);
    }

    void OnSeedChanged(int prev, int next, bool asServer)
    {
        if (generated || next == 0)
            return;
        
        generated = true;
        Generate(next);
    }

    void Generate(int seed)
    {
        var rng = new System.Random(seed);
        float y = startY;
        float x = 0f;

        for (int i = 0; i < platformCount; i++)
        {
            float t = (float) i / (platformCount - 1); 

            float gapMin = Mathf.Lerp(gapMinEasy, gapMinHard, t);
            float gapMax = Mathf.Lerp(gapMaxEasy, gapMaxHard, t);
            float gap = Mathf.Lerp(gapMin, gapMax, (float)rng.NextDouble());

            float maxDx = Mathf.Lerp(maxDxEasy, maxDxHard, t);
            float dx = ((float)rng.NextDouble() * 2f - 1f) * maxDx;

            x = Mathf.Clamp(x + dx, -xRange, xRange);
            y += gap;

            double roll = rng.NextDouble();
            if (i == 0) roll = 1.0;

            float pBreak = Mathf.Lerp(0.05f, 0.2f, t); 
            float pSmall = Mathf.Lerp(0.0f, 0.3f, t);   

            Vector3 pos = new Vector3(x, y, 0f);

            if (roll < pBreak)
                SpawnNet(breakablePlatformPrefab, pos);
            else if (roll < pBreak + pSmall)
                Instantiate(smallPlatformPrefab, pos, Quaternion.identity, transform);
            else
                Instantiate(platformPrefab, pos, Quaternion.identity, transform);
            
            if (i > 0 && Random.value < coinChance)
                SpawnNet(coinPrefab, new Vector3(x, y + 0.55f, 0f));
        }

        FinishY = y + gapMinHard;
        
        Instantiate(finishPrefab, new Vector3(0f, FinishY, 0f), Quaternion.identity);
    }
}