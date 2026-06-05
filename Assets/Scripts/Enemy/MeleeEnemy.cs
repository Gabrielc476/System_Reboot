using UnityEngine;

public class MeleeEnemy : EnemyBase
{
    protected override void Move()
    {
        if (targetPlayer == null) return; // targetPlayer vem do EnemyBase!

        Vector3 myTarget = targetPlayer.position + surroundOffset;

        Vector3 pursuitDirection = (myTarget - transform.position).normalized;
        Vector3 separationDirection = CalculateSeparation();

        Vector3 finalDirection = (pursuitDirection + separationDirection).normalized;
        transform.position += finalDirection * currentSpeed * Time.deltaTime;

        if (finalDirection.x != 0) transform.localScale = new Vector3(Mathf.Sign(finalDirection.x), 1, 1);
    }
}