using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

public class CircularMovementSystem : MonoBehaviour
{
    public GameObject objectPrefab;
    public int objectCount = 100;
    public float spawnRadius = 10f;
    public float rotationSpeed = 1f;
    public float movementRadius = 5f;
    public float verticalAmplitude = 0.5f;
    public bool enableLogging = false;
    public int batchSize = 32;

    private TransformAccessArray transformAccessArray;
    private NativeArray<float> rotationAngles;
    private NativeArray<float3> startPositions;
    private NativeArray<float> individualSpeeds;

    public bool isInitialized = false;
    private float frameTimer = 0f;
    private const float LOG_INTERVAL = 2f;
    private int framesProcessed = 0;
    private int totalFrames = 0;
    private float totalFrameTime = 0f;

    void Start()
    {
        SpawnObjects();
        isInitialized = true;

        Debug.Log($"CircularMovementSystem initialized with {objectCount} objects");
    }

    void SpawnObjects()
    {
        var transforms = new Transform[objectCount];
        rotationAngles = new NativeArray<float>(objectCount, Allocator.Persistent);
        startPositions = new NativeArray<float3>(objectCount, Allocator.Persistent);
        individualSpeeds = new NativeArray<float>(objectCount, Allocator.Persistent);

        for (int i = 0; i < objectCount; i++)
        {
            float angle = i * (2 * math.PI / objectCount);
            Vector3 spawnPosition = new Vector3(math.cos(angle) * spawnRadius, 0f, math.sin(angle) * spawnRadius);

            GameObject obj = Instantiate(objectPrefab, spawnPosition, Quaternion.identity);
            obj.name = $"MovingObject_{i}";
            transforms[i] = obj.transform;

            rotationAngles[i] = angle;
            startPositions[i] = spawnPosition;
            individualSpeeds[i] = 0.8f + 0.4f * (i % 10) / 10f;
        }

        transformAccessArray = new TransformAccessArray(transforms);

        Debug.Log($"Spawned {objectCount} objects. TransformAccessArray length: {transformAccessArray.length}");
    }

    void Update()
    {
        if (!isInitialized)
            return;

        var movementJob = new CircularMovementJob
        {
            rotationAngles = rotationAngles,
            startPositions = startPositions,
            individualSpeeds = individualSpeeds,
            movementRadius = movementRadius,
            verticalAmplitude = verticalAmplitude,
            baseRotationSpeed = rotationSpeed,
            deltaTime = Time.deltaTime,
            time = Time.time
        };

        JobHandle jobHandle = movementJob.Schedule(transformAccessArray);
        jobHandle.Complete();

        MonitorPerformance();
    }

    void MonitorPerformance()
    {
        framesProcessed++;
        totalFrames++;
        frameTimer += Time.deltaTime;
        totalFrameTime += Time.deltaTime;

        if (frameTimer >= LOG_INTERVAL && enableLogging)
        {
            float avgFPS = framesProcessed / frameTimer;
            float totalAvgFPS = totalFrames / totalFrameTime;

            frameTimer = 0f;
            framesProcessed = 0;
        }
    }

    private float GetMemoryUsage()
    {
        long totalMemory = rotationAngles.Length * sizeof(float) + startPositions.Length * sizeof(float) * 3 + individualSpeeds.Length * sizeof(float);

        return totalMemory / (1024f * 1024f);
    }

    public void UpdateMovementParameters(float newSpeed, float newRadius, float newAmplitude)
    {
        rotationSpeed = newSpeed;
        movementRadius = newRadius;
        verticalAmplitude = newAmplitude;
    }

    void OnDestroy()
    {
        Cleanup();
    }

    void OnApplicationQuit()
    {
        Cleanup();
    }

    private void Cleanup()
    {
        if (transformAccessArray.isCreated)

        if (rotationAngles.IsCreated)
            rotationAngles.Dispose();

        if (startPositions.IsCreated)
            startPositions.Dispose();

        if (individualSpeeds.IsCreated)
            individualSpeeds.Dispose();

        isInitialized = false;
    }

    void OnGUI()
    {
        GUI.Box(new Rect(10, 10, 350, 160), "Circular Movement System - Performance Info");

        GUIStyle labelStyle = new GUIStyle(GUI.skin.label);
        labelStyle.fontSize = 12;

        GUI.Label(new Rect(20, 40, 330, 20), $"Objects: {objectCount}", labelStyle);
        GUI.Label(new Rect(20, 60, 330, 20), $"FPS: {1f / Time.deltaTime:F1}", labelStyle);
        GUI.Label(new Rect(20, 80, 330, 20), $"Frame Time: {Time.deltaTime * 1000:F2}ms", labelStyle);
        GUI.Label(new Rect(20, 100, 330, 20), $"Using IJobParallelForTransform: YES", labelStyle);
        GUI.Label(new Rect(20, 120, 330, 20), $"Rotation Speed: {rotationSpeed:F2}", labelStyle);
        GUI.Label(new Rect(20, 140, 330, 20), $"Movement Radius: {movementRadius:F2}", labelStyle);

        if (GUI.Button(new Rect(200, 170, 150, 30), enableLogging ? "Disable Logging" : "Enable Logging"))
        {
            enableLogging = !enableLogging;
            Debug.Log($"Performance logging {(enableLogging ? "enabled" : "disabled")}");
        }
    }

    public NativeArray<float3> StartPositions => startPositions;
    public int ObjectCount => objectCount;
    public float MovementRadius => movementRadius;
}