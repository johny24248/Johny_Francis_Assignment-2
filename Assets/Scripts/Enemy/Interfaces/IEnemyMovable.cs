using UnityEngine;

public interface IEnemyMovable
{
    Rigidbody rb { get; set; }
    bool IsFacingRight { get; set; }
    void MoveEnemy(Vector3 velocity);
    //void CheckForLeftOrRight(Vector3 velocity);
    void RotateTowardsMovement(Vector3 velocity);
}
