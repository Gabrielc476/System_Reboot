using UnityEngine;

public class PredictiveEnemy : EnemyBase
{
    public float maxPredictionTime = 1.5f;

    private Vector3 targetLastPos;
    private Vector3 smoothedVelocity;
    private Vector3 currentTargetPos;
    private Transform lastTargetPlayer;

    public override void Initialize(float statMultiplier, UnityEngine.Pool.IObjectPool<GameObject> poolReference)
    {
        base.Initialize(statMultiplier, poolReference);
        surroundOffset = Vector3.zero;
        smoothedVelocity = Vector3.zero;
        lastTargetPlayer = null;
    }

    protected override void Move()
    {
        if (targetPlayer == null) { lastTargetPlayer = null; return; }
        if (Time.deltaTime <= 0f || Time.timeScale == 0f) return;
        if (targetPlayer != lastTargetPlayer) { targetLastPos = targetPlayer.position; lastTargetPlayer = targetPlayer; }

        Vector3 rawVelocity = (targetPlayer.position - targetLastPos) / Time.deltaTime;
        targetLastPos = targetPlayer.position;
        smoothedVelocity = Vector3.Lerp(smoothedVelocity, rawVelocity, Time.deltaTime * 10f);

        float distance = Vector3.Distance(transform.position, targetPlayer.position);
        float time = Mathf.Min(distance / currentSpeed, maxPredictionTime);
        currentTargetPos = targetPlayer.position + (smoothedVelocity * time);

        Vector3 finalDirection = ((currentTargetPos - transform.position).normalized + CalculateSeparation()).normalized;
        transform.position += finalDirection * currentSpeed * Time.deltaTime;

        if (finalDirection.x != 0) transform.localScale = new Vector3(Mathf.Sign(finalDirection.x), 1, 1);
    }

    private void OnDrawGizmos()
    {
        if (Application.isPlaying && targetPlayer != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, currentTargetPos);
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(currentTargetPos, 0.3f);
        }
    }
}