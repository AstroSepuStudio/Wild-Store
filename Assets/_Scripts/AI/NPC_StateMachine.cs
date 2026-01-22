using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class NPC_StateMachine : MonoBehaviour
{
    public Animator Animator_;
    public NavMeshAgent Agent;
    public StoreData Store_Data;
    public PO_Container Basket;
    public NPC_Stats Stats;
    public NPC_Manager _manager;
    public int _side; // 0 for right, 1 for left

    INPCState currentState;
    [SerializeField] NPC_PedestrianState pedestrianState;
    [SerializeField] NPC_ClientState clientState;
    [SerializeField] NPC_BuyerState buyerState;

    public bool wasBuyer = false;
    public bool payedItsBasket = false;

    void Awake()
    {
        pedestrianState = new NPC_PedestrianState(this);
        clientState = new NPC_ClientState(this);
        buyerState = new NPC_BuyerState(this);
    }

    public void SetUp(int side, NPC_Manager manager, StoreData storeData, NPC_Stats stats)
    {
        Store_Data = storeData;
        _manager = manager;
        _side = side;
        Stats = stats;

        gameObject.SetActive(true);
        ChangeState(pedestrianState);

        GameTick.OnTick += OnTick;
        DayNightCycleManager.OnShiftFinishes += TryLeaveStore;
        DayNightCycleManager.OnDayEnd += DespawnNPC;

        if (stats.ChanceToBecomeClient <= 0)
            Basket.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        GameTick.OnTick -= OnTick;
        DayNightCycleManager.OnShiftFinishes -= TryLeaveStore;
        DayNightCycleManager.OnDayEnd -= DespawnNPC;
    }

    void TryLeaveStore()
    {
        currentState?.TryLeaveStore();
    }

    void DespawnNPC()
    {
        if (!payedItsBasket)
            Basket.DropAllElements();
        GameTick.OnTick -= OnTick;
        DayNightCycleManager.OnShiftFinishes -= TryLeaveStore;
        DayNightCycleManager.OnDayEnd -= DespawnNPC;
        gameObject.SetActive(false);
    }

    void OnTick()
    {
        if (Agent.velocity.magnitude > 0)
            Animator_.SetBool("Walk", true);
        else
            Animator_.SetBool("Walk", false);

        currentState?.Update();
    }

    public void ChangeState(INPCState newState)
    {
        currentState?.Exit();
        currentState = newState;
        currentState.Enter();
    }

    public INPCState GetPedestrianState() => pedestrianState;
    public INPCState GetClientState() => clientState;
    public INPCState GetBuyerState() => buyerState;

    public void StartSmoothRotation(Vector3 targetForward, float duration = 0.3f)
    {
        StartCoroutine(RotateToQueueDirection(targetForward, duration));
    }

    private IEnumerator RotateToQueueDirection(Vector3 targetForward, float duration = 0.3f)
    {
        Quaternion startRotation = transform.rotation;
        Quaternion targetRotation = Quaternion.LookRotation(targetForward);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            transform.rotation = Quaternion.Slerp(startRotation, targetRotation, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.rotation = targetRotation;
    }
}

[System.Serializable]
public class NPC_QueuePosition
{
    public NPC_StateMachine Client;
    public Transform Position;
}
