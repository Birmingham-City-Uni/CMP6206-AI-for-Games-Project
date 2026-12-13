using System.Collections.Generic;
using UnityEngine;

public class Survivor : MonoBehaviour
{
    //Toggle
    public bool aiControlled = true;

    [Header("References")]
    public Transform keycard;
    public Pathfinding pathfinding;
    public LayerMask wallMask;

    [Header("Movement")]
    public float walkSpeed = 3f;
    public float stopDistance = 1f;
    public float bodyRadius = 0.5f;

    CharacterController cc;
    PlayerMove playerMove;
    BTNode root;

    //Start
    void Start()
    {
        cc = GetComponent<CharacterController>();
        playerMove = GetComponent<PlayerMove>();

        //build the tree
        root = new ActionNode(GoToKeycard);
    }

    //Update
    void Update()
    {
        //Human player
        if (!aiControlled) return;
        //run the behaviour tree once
        root.Tick();
    }

    //Actions
    NodeState GoToKeycard()
    {
        bool arrived = MoveTo(keycard.position, walkSpeed);

        if (arrived) return NodeState.Success;
        return NodeState.Running;
    }

    //Movement
    bool MoveTo(Vector3 target, float moveSpeed)
    {
        Vector3 toTarget = target - transform.position;
        toTarget.y = 0;
        if (toTarget.magnitude <= stopDistance)
        {
            playerMove.noiseRadius = 0f;
            return true;
        }

        List<Node> path = pathfinding.FindPath(transform.position, target);

        if (path == null || path.Count == 0)
        {
            return false;
        }

        Vector3 nextStep = path[0].worldPosition;

        //Smoothing & AgentBody
        for (int i = path.Count - 1; i >= 0; i--)
        {
            Vector3 candidate = path[i].worldPosition;
            candidate.y = transform.position.y;

            Vector3 toCandidate = candidate - transform.position;
            float dist = toCandidate.magnitude;

            if (!Physics.SphereCast(transform.position, bodyRadius, toCandidate.normalized, out RaycastHit hit, dist, wallMask))
            {
                nextStep = candidate;
                break;
            }
        }

        Vector3 toStep = nextStep - transform.position;
        toStep.y = 0;

        Vector3 direction = toStep.normalized;
        cc.Move(direction * moveSpeed * Time.deltaTime);
        Quaternion targetRot = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 8f * Time.deltaTime);
        playerMove.noiseRadius = playerMove.walkNoise;
        return false;
    }
}
