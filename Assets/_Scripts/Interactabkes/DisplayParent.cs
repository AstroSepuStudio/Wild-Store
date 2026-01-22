using UnityEngine;

public class DisplayParent : MonoBehaviour
{
    public Int_Display[] _displayers;
    [SerializeField] NPC_QueuePosition[] _clientPositions;
    [SerializeField] NPC_QueuePosition[] _queuePositions;

    public bool HasElements()
    {
        foreach (var display in _displayers)
        {
            if (display.HasElements())
                return true;
        }

        return false;
    }

    public bool IsNPC_Queued(NPC_StateMachine npc)
    {
        foreach (var pos in _clientPositions)
        {
            if (pos.Client == npc)
                return true;
        }

        foreach (var pos in _queuePositions)
        {
            if (pos.Client == npc)
                return true;
        }

        return false;
    }

    public NPC_QueuePosition QueueToDisplay(NPC_StateMachine npc)
    {
        // Front positions
        foreach (var clientPos in _clientPositions)
        {
            if (clientPos.Client != null) continue;

            foreach (var queuePos in _queuePositions)
            {
                if (queuePos.Client != npc) continue;

                queuePos.Client = null;
            }

            clientPos.Client = npc;
            return clientPos;
        }

        return null;
    }

    public NPC_QueuePosition QueueToBackline(NPC_StateMachine npc)
    {
        // Back positions
        foreach (var queuePos in _queuePositions)
        {
            if (queuePos.Client != null) continue;

            queuePos.Client = npc;
            return queuePos;
        }

        return _queuePositions[_queuePositions.Length - 1];
    }

    public void RemoveFromClients(NPC_StateMachine npc)
    {
        foreach (var clientPos in _clientPositions)
        {
            if (clientPos.Client != npc) continue;

            clientPos.Client = null;
            return;
        }

        foreach (var queuePos in _queuePositions)
        {
            if (queuePos.Client != npc) continue;

            queuePos.Client = null;
            return;
        }
    }
}
