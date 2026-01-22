using UnityEngine;

public class NPC_BuyerState : INPCState
{
    private NPC_StateMachine _npcSM;
    public NPC_StateMachine GetStateMachine() {  return _npcSM; }

    Int_ConveyorBelt _currentCashRegister;
    bool _reachedDestination;
    Transform _currentQueuePos;

    public NPC_BuyerState(NPC_StateMachine npc)
    {
        _npcSM = npc;
    }

    public void Enter()
    {
        _reachedDestination = false;

        if (LookForAvalaibleCashRegister()) // Found avalaible pay box
        {
            _currentQueuePos = _currentCashRegister.EnterQueue(this);
            _npcSM.Agent.SetDestination(_currentQueuePos.position);
        }
        else // No pay box avalaible
        {
            _npcSM.Basket.DropAllElements();
            _npcSM.ChangeState(_npcSM.GetPedestrianState());
        }
    }

    public void TryLeaveStore()
    {

    }

    public void Update()
    {
        if (!_reachedDestination &&
            !_npcSM.Agent.pathPending &&
            _npcSM.Agent.remainingDistance <= _npcSM.Agent.stoppingDistance &&
            (!_npcSM.Agent.hasPath || _npcSM.Agent.velocity.sqrMagnitude == 0f))
        {
            _reachedDestination = true;
            _npcSM.Agent.updateRotation = false;
            _npcSM.StartSmoothRotation(_currentQueuePos.forward);
            _currentCashRegister.NPC_ReachedSpot(this);
        }
    }

    public void Exit() 
    {
        _npcSM.Agent.updateRotation = true;
    }

    private bool LookForAvalaibleCashRegister()
    {
        Int_ConveyorBelt[] registers = _npcSM.Store_Data.GetCashRegisters();

        bool foundAvalaible = false;
        _currentCashRegister = null;
        float minDist = float.PositiveInfinity;
        foreach (var reg in registers)
        {
            if (reg.IsFull())
                continue;

            foundAvalaible = true;
            if (_currentCashRegister == null)
            {
                _currentCashRegister = reg;
                minDist = Vector3.Distance(_npcSM.transform.position, reg.transform.position);
                continue;
            }

            float dist = Vector3.Distance(_npcSM.transform.position, reg.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                _currentCashRegister = reg;
            }
        }

        return foundAvalaible;
    }

    public void UpdateTargetPosition(Transform position)
    {
        _currentQueuePos = position;
        _npcSM.Agent.SetDestination(_currentQueuePos.position);
        _reachedDestination = false;
        _npcSM.Agent.updateRotation = true;
    }

    public void OnFinishedBuying()
    {
        _npcSM.wasBuyer = true;
        _npcSM.payedItsBasket = true;
        _npcSM.ChangeState(_npcSM.GetPedestrianState());
    }
}

