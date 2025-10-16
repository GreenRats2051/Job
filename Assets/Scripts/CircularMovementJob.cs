using Unity.Collections;
using Unity.Mathematics;
using UnityEngine.Jobs;

public struct CircularMovementJob : IJobParallelForTransform
{
    [ReadOnly] public NativeArray<float3> startPositions;
    [ReadOnly] public NativeArray<float> individualSpeeds;
    [ReadOnly] public float movementRadius;
    [ReadOnly] public float verticalAmplitude;
    [ReadOnly] public float baseRotationSpeed;
    [ReadOnly] public float deltaTime;
    [ReadOnly] public float time;

    public NativeArray<float> rotationAngles;

    public void Execute(int index, TransformAccess transform)
    {
        float speed = individualSpeeds[index] * baseRotationSpeed;
        rotationAngles[index] += speed * deltaTime;

        if (rotationAngles[index] > 2 * math.PI)
            rotationAngles[index] -= 2 * math.PI;

        float currentAngle = rotationAngles[index];

        float3 basePosition = startPositions[index];
        float3 offset = new float3(
            math.cos(currentAngle) * movementRadius,
            math.sin(currentAngle * 2f + time) * verticalAmplitude,
            math.sin(currentAngle) * movementRadius
        );

        float3 newPosition = basePosition + offset;

        transform.position = newPosition;

        float3 eulerRotation = new float3( currentAngle * 15f, currentAngle * 30f, currentAngle * 10f);

        eulerRotation.x += math.sin(time + index) * 5f;
        eulerRotation.z += math.cos(time * 0.5f + index) * 3f;

        transform.rotation = quaternion.Euler(math.radians(eulerRotation));

        float scale = 1.0f + math.sin(currentAngle * 3f + time) * 0.1f;
        transform.localScale = new float3(scale, scale, scale);
    }
}