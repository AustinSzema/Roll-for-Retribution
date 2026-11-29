using System;
using TMPro;
using UnityEngine;

public class SetObjectiveText : MonoBehaviour
{
    [SerializeField] private TMP_Text objectiveText;

    private int objectiveCount;

    private int enemiesKilled = 0;

    public void KilledAnEnemy()
    {
        enemiesKilled++;
    }
    
    private void Awake()
    {
        objectiveCount = FindObjectsByType<EnemyBase>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
    }
    
    void Update()
    {
        // TODO: fix this trash code
        objectiveText.text = $"Enemies Cleared: {enemiesKilled}/{objectiveCount}";
    }
}
