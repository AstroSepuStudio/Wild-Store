using UnityEngine;

[System.Serializable]
public class NPC_PedestrianState : INPCState
{
    private NPC_StateMachine _npcSM;
    private Vector3 _target;

    public NPC_PedestrianState(NPC_StateMachine npc)
    {
        _npcSM = npc;
    }

    public void Enter()
    {
        _target = GetFurthestPosition();
        _npcSM.Agent.SetDestination(_target);
    }

    public void Update()
    {
        float rand = Random.Range(0f, 100f);
        if (!_npcSM.wasBuyer && rand < _npcSM.Stats.ChanceToBecomeClient)
        {
            _npcSM.ChangeState(_npcSM.GetClientState());
        }
    }

    public void Exit() { }

    private Vector3 GetFurthestPosition()
    {
        Transform[] positions;
        if (_npcSM._side == 0)
            positions = _npcSM._manager.RightSideSpawnPositions;
        else
            positions = _npcSM._manager.LeftSideSpawnPositions;

        Transform furthest = null;
        float maxDist = -1;
        foreach (var pos in positions)
        {
            float dist = Vector3.Distance(_npcSM.transform.position, pos.position);
            if (dist > maxDist)
            {
                maxDist = dist;
                furthest = pos;
            }
        }
        return furthest.position;
    }

    public void TryLeaveStore()
    {
        _npcSM.wasBuyer = true;
    }
}
