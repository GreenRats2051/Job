using UnityEngine;

public class MovementVisualizer : MonoBehaviour
{
    [SerializeField] private CircularMovementSystem movementSystem;
    [SerializeField] private bool showPaths = true;

    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;

        for (int i = 0; i < movementSystem.ObjectCount; i++)
        {
            Vector3 center = movementSystem.StartPositions[i];
            Gizmos.DrawWireSphere(center, movementSystem.MovementRadius);
        }
    }
}