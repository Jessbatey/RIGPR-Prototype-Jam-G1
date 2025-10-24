using UnityEngine;

// Utilising a simple Pathfinding script for the prototype - will aim to get a proper System in using Unity's NavMesh AI over consolidation week.

public class NPCPathfinder : MonoBehaviour
{
    public float moveSpeed = 3f;
    private Vector3 targetPosition;
    private bool isMoving = false;

    private NPCController NPC;
    private void Awake()
    {
        NPC = GetComponent<NPCController>();
    }

    public void MoveTo(Vector3 destination)
    {
        targetPosition = destination;
        isMoving = true;
    }

    private void Update()
    {
        if (!isMoving) return;

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

        float distance = Vector3.Distance(transform.position, targetPosition);
        if (distance <= 0.05f)
        {
            isMoving = false;
            NPC.SetState(NPCState.InQueue);
        }
    }
}
