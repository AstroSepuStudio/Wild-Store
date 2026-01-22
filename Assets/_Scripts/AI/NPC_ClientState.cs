using System.Collections.Generic;
using UnityEngine;

public class NPC_ClientState : INPCState
{
    NPC_StateMachine _npcSM;
    float idleTimer = 0f;
    DisplayParent _currentTarget;
    NPC_QueuePosition _currentQueuePos;
    bool _reachedDestination = false;
    List<DisplayParent> _checkedDisplayers = new();
    bool _looted = false;
    bool _waitingForDisplay;

    public NPC_ClientState(NPC_StateMachine npc)
    {
        _npcSM = npc;
    }

    public void Enter()
    {
        idleTimer = 0;
        GoToRandomPoint();
    }

    public void TryLeaveStore()
    {
        if (!_npcSM.Basket.HasElements()) // No items
        {
            _npcSM.ChangeState(_npcSM.GetPedestrianState());
            _npcSM.wasBuyer = true;
            return;
        }

        // (20% to just drop eveything and leave)
        float rand = Random.Range(0f, 100f);
        if (rand < 20)
        {
            _npcSM.Basket.DropAllElements();
            _npcSM.ChangeState(_npcSM.GetPedestrianState());
            return;
        }

        // Try buy
        _npcSM.Agent.updateRotation = true;
        if (_currentTarget != null)
            _currentTarget.RemoveFromClients(_npcSM);
        _npcSM.ChangeState(_npcSM.GetBuyerState());
    }

    public void Update()
    {
        if (!_reachedDestination &&
            !_npcSM.Agent.pathPending &&
            _npcSM.Agent.remainingDistance <= _npcSM.Agent.stoppingDistance &&
            (!_npcSM.Agent.hasPath || _npcSM.Agent.velocity.sqrMagnitude == 0f))
        {
            _npcSM.Agent.updateRotation = false;
            _npcSM.StartSmoothRotation(_currentQueuePos.Position.forward);
            _reachedDestination = true;
        }

        if (_waitingForDisplay)
        {
            CheckForDisplayAvailability();
            return;
        }

        if (!_reachedDestination)
            return;
        
        idleTimer += GameTick.TickRate;

        if (idleTimer >= 5f)
        {
            if (BoughtEverything() && Random.value <= 0.5f)
            {
                _npcSM.Agent.updateRotation = true;
                _currentTarget.RemoveFromClients(_npcSM);
                _npcSM.ChangeState(_npcSM.GetBuyerState());
                return;
            }

            GoToRandomPoint();
            idleTimer = 0f;
        }
        else if (idleTimer >= 3f && !_looted)
        {
            TakeItemsFromDisplay();
            _looted = true;
        }
    }

    public void Exit() { }

    private void CheckForDisplayAvailability()
    {
        NPC_QueuePosition queuePos = _currentTarget.QueueToDisplay(_npcSM);

        if (queuePos != null)
        {
            _waitingForDisplay = false;
            _reachedDestination = false;
            _npcSM.Agent.SetDestination(queuePos.Position.position);
        }
    }

    private void GoToRandomPoint()
    {
        _npcSM.Agent.updateRotation = true;
        if (_currentTarget != null)
            _currentTarget.RemoveFromClients(_npcSM);

        DisplayParent[] allDisplayers = _npcSM.Store_Data.GetDisplayers();
        List<DisplayParent> unvisitedDisplayers = new();

        foreach (var displayer in allDisplayers)
        {
            if (!displayer.HasElements())
            {
                _checkedDisplayers.Add(displayer);
                continue;
            }

            if (!_checkedDisplayers.Contains(displayer))
                unvisitedDisplayers.Add(displayer);
        }

        DisplayParent target;
        if (unvisitedDisplayers.Count > 0)
            target = unvisitedDisplayers[Random.Range(0, unvisitedDisplayers.Count)];
        else
        {
            float chanceToKeepLooking = 0.2f;

            if (Random.value < chanceToKeepLooking)
            {
                target = allDisplayers[Random.Range(0, allDisplayers.Length)];
            }
            else
            {
                if (!_npcSM.Basket.HasElements()) // No items
                {
                    _npcSM.ChangeState(_npcSM.GetPedestrianState());
                    _npcSM.wasBuyer = true;
                }
                else
                    _npcSM.ChangeState(_npcSM.GetBuyerState());
                return;
            }
        }

        _currentTarget = target;
        if (_currentTarget == null)
        {
            _npcSM.ChangeState(_npcSM.GetPedestrianState());
            _npcSM.wasBuyer = true;
            Debug.Log("No displayer found");
            return;
        }
        if (!_currentTarget.IsNPC_Queued(_npcSM))
        {
            _currentQueuePos = _currentTarget.QueueToDisplay(_npcSM);

            if (_currentQueuePos == null)
            {
                _waitingForDisplay = true;
                _currentQueuePos = _currentTarget.QueueToBackline(_npcSM);
            }
        }
        else
            Debug.Log($"{_npcSM.name} was almost queued again!");

        _reachedDestination = false;
        _npcSM.Agent.SetDestination(_currentQueuePos.Position.position);
        _looted = false;

        if (!_checkedDisplayers.Contains(_currentTarget))
            _checkedDisplayers.Add(_currentTarget);
    }

    private void TakeItemsFromDisplay()
    {
        foreach (var displayer in _currentTarget._displayers)
        {
            foreach (var element in displayer._displayedElements)
            {
                if (element == null) continue;

                for (int i = 0; i < _npcSM.Stats.BuyList.Length; i++)
                {
                    if (_npcSM.Stats.BuyList[i].Quantity <= 0) continue;

                    if (_npcSM.Stats.BuyList[i].Store_Element.Equals(element.Store_Element))
                    {
                        displayer.NPC_TakeElement(_npcSM.Basket, element);
                        _npcSM.Stats.BuyList[i].Quantity--;
                    }
                }
            }
        }
    }

    private bool BoughtEverything()
    {
        foreach (var item in _npcSM.Stats.BuyList)
        {
            if (item.Quantity > 0)
                return false;
        }

        return true;
    }
}
