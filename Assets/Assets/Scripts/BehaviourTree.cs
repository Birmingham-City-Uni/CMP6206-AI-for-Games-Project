using UnityEngine;

//States
public enum NodeState { Running, Success, Failure }

public abstract class BTNode
{
    public abstract NodeState Tick();
}

//Sequence
public class Sequence : BTNode
{
    BTNode[] children;

    //parameters
    public Sequence(params BTNode[] children)
    {
        this.children = children;
    }

    public override NodeState Tick()
    {
        foreach (BTNode child in children)
        {
            NodeState result = child.Tick();

            //failure
            if (result == NodeState.Failure) return NodeState.Failure;

            //running
            if (result == NodeState.Running) return NodeState.Running;

        }
        //success
        return NodeState.Success;
    }
}

//Selector
public class Selector : BTNode
{
    BTNode[] children;

    public Selector(params BTNode[] children)
    {
        this.children = children;
    }

    public override NodeState Tick()
    {
        foreach (BTNode child in children)
        {
            NodeState result = child.Tick();

            //success, return success
            if (result == NodeState.Success) return NodeState.Success;

            //running, return running
            if (result == NodeState.Running) return NodeState.Running;
        }

        //failure, rerun
        return NodeState.Failure;
    }
}