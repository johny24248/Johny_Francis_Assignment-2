using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ITriggerCheckable
{
    bool IsChaseArea { get; set; }
    bool IsWithinStrikingDistance { get; set; }
    void SetChaseArea(bool isChaseArea);
    void SetStrikingDistanceBool(bool isWithinStrikingDistance);
}


