using System;
using System.Collections.Generic;
using UnityEngine;

public class NPC_Manager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] StoreData _storeData;
    [SerializeField] DayNightCycleManager _dayNightCycleManager;

    [Header("Spawning")]
    [SerializeField] GameObject _npcPrefab;
    [SerializeField] Transform[] _rightSideSpawnPositions;
    [SerializeField] Transform[] _leftSideSpawnPositions;
    [SerializeField] Transform[] _crossingPositions;

    [Range(0f, 1f)]
    [SerializeField] float _baseSpawnChance = 0.01f;

    [Range(0f, 1f)]
    [SerializeField] float _maxSpawnChance = 0.05f;

    [Header("Pooling")]
    [SerializeField] int _initialPoolSize = 10;

    List<NPC_StateMachine> _npcPool = new();

    public Transform[] RightSideSpawnPositions => _rightSideSpawnPositions;
    public Transform[] LeftSideSpawnPositions => _leftSideSpawnPositions;
    public Transform[] CrossingPositions => _crossingPositions;

    private void Start()
    {
        _npcPool = new();
        for (int i = 0; i < _initialPoolSize; i++)
        {
            GameObject npc = Instantiate(_npcPrefab);
            NPC_StateMachine sm = npc.GetComponent<NPC_StateMachine>();
            npc.SetActive(false);
            npc.name = $"NPC ({i})";

            _npcPool.Add(sm);
        }

        DayNightCycleManager.OnShiftFinishes += StopGeneration;
        DayNightCycleManager.OnDayStart += StartGeneration;
        StartGeneration();
    }

    private void OnDestroy()
    {
        GameTick.OnTick -= OnTick;
        DayNightCycleManager.OnShiftFinishes -= StopGeneration;
        DayNightCycleManager.OnDayStart -= StartGeneration;
    }

    void StopGeneration()
    {
        GameTick.OnTick -= OnTick;
    }

    void StartGeneration()
    {
        GameTick.OnTick += OnTick;
    }

    private void OnTick()
    {
        float spawnChance = CalculateSpawnChance();
        
        if (UnityEngine.Random.value < spawnChance)
        {
            SpawnNPC();
        }
    }

    private float CalculateSpawnChance()
    {
        float hour = _dayNightCycleManager.GetCurrentHour();

        if (hour < 8f || hour >= 24f) 
            return -1;

        if (hour >= 22f)
            return _baseSpawnChance;

        if (hour >= 8f && hour < 16f)
        {
            float t = (hour - 8f) / (16f - 8f);
            return Mathf.Lerp(_baseSpawnChance, _maxSpawnChance, t);
        }
        else if (hour >= 16f && hour < 22f)
        {
            float t = (hour - 16f) / (22f - 16f);
            return Mathf.Lerp(_maxSpawnChance, _baseSpawnChance, t);
        }

        return _baseSpawnChance;
    }

    private void SpawnNPC()
    {
        Debug.Log(name);
        NPC_StateMachine npc = GetPooledNPC();
        if (npc == null)
        {
            GameObject tmp = Instantiate(_npcPrefab);
            npc = tmp.GetComponent<NPC_StateMachine>();
            tmp.name = $"NPC ({_npcPool.Count})";
            _npcPool.Add(npc);
        }

        Transform[] positions;
        int side = UnityEngine.Random.Range(0, 2);
        positions = side == 0 ? _rightSideSpawnPositions : _leftSideSpawnPositions;
        Transform spawnPoint = positions[UnityEngine.Random.Range(0, positions.Length)];

        // --- Buy list logic ---
        float buyChance = UnityEngine.Random.Range(-3, 3);
        NPC_Stats stats;

        if (buyChance <= 0)
            stats = new(-1, null);
        else
        {
            List<BuyListElement> buyList = new();
            Array allElements = Enum.GetValues(typeof(PO_StoreElement.StoreElement));

            List<PO_StoreElement.StoreElement> availableElements = new();
            foreach (PO_StoreElement.StoreElement el in allElements)
                availableElements.Add(el);

            availableElements = ShuffleList(availableElements);

            int maxTotalQuantity = 12;
            int remainingQuantity = maxTotalQuantity;

            for (int i = 0; i < availableElements.Count && remainingQuantity > 0; i++)
            {
                PO_StoreElement.StoreElement element = availableElements[i];

                int quantity = UnityEngine.Random.Range(1, remainingQuantity + 1);
                buyList.Add(new BuyListElement(element, quantity));
                remainingQuantity -= quantity;
            }

            stats = new(buyChance, buyList.ToArray());
        }
        
        npc.transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);
        npc.SetUp(side, this, _storeData, stats);
    }

    private List<T> ShuffleList<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int randIndex = UnityEngine.Random.Range(i, list.Count);
            (list[i], list[randIndex]) = (list[randIndex], list[i]);
        }
        return list;
    }

    private NPC_StateMachine GetPooledNPC()
    {
        foreach (var npc in _npcPool)
        {
            if (npc == null) continue;

            if (!npc.gameObject.activeInHierarchy)
                return npc;
        }
        return null;
    }
}
