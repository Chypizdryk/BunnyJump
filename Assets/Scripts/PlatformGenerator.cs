using FishNet.Object;
using FishNet.Object.Synchronizing;
using UnityEngine;

public class PlatformGenerator : NetworkBehaviour
{
    [SerializeField] GameObject platformPrefab;

    [Header("Level")]
    [SerializeField] int platformCount = 80;
    [SerializeField] float startY = -4f;
    [SerializeField] float xRange = 4f;

    [Header("Abstand zwischen Plattformen (leicht -> schwer)")]
    [SerializeField] float gapMinEasy = 1.0f;
    [SerializeField] float gapMaxEasy = 1.8f;
    [SerializeField] float gapMinHard = 1.8f;
    [SerializeField] float gapMaxHard = 2.6f;

    [Header("Max. Verschiebung nach links/rechts")]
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

    void OnSeedChanged(int prev, int next, bool asServer)
    {
        if (generated || next == 0) return;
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
            float t = (float)i / (platformCount - 1); // 0 = leicht, 1 = schwer

            float gapMin = Mathf.Lerp(gapMinEasy, gapMinHard, t);
            float gapMax = Mathf.Lerp(gapMaxEasy, gapMaxHard, t);
            float gap = Mathf.Lerp(gapMin, gapMax, (float)rng.NextDouble());

            float maxDx = Mathf.Lerp(maxDxEasy, maxDxHard, t);
            float dx = ((float)rng.NextDouble() * 2f - 1f) * maxDx;

            x = Mathf.Clamp(x + dx, -xRange, xRange);
            y += gap;

            Instantiate(platformPrefab, new Vector3(x, y, 0f), Quaternion.identity, transform);
        }

        FinishY = y + gapMinHard;
    }
}