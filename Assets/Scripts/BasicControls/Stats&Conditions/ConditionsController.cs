using System;
using System.Collections.Generic;
using UnityEngine;

public class ConditionsController : MonoBehaviour
{
    [SerializeField]
    private StatsController stats;

    private List<Condition> conditions = new List<Condition>();

    //todo: maybe make it into a colossal global controller?
    
    private void Update()
    {
        for (int i = 0; i < conditions.Count; i++)
        {
            conditions[i].duration -= Time.deltaTime;
            if (conditions[i].duration <= 0f)
            {
                RemoveCondition(conditions[i]);
                conditions.RemoveAt(i);
                i--;
            }
        }
    }

    public void ApplyCondition(Condition condition)
    {
        conditions.Add(condition);
        stats.ModifyStat(condition.statID, condition.isFlat, condition.value);
    }

    private void RemoveCondition(Condition condition)
    {
        stats.ModifyStat(condition.statID, condition.isFlat, -condition.value);
    }
}