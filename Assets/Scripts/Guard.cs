using UnityEngine;

public class Guard : MonoBehaviour
{
    private GameObject pip;
    private Vector3 startPosition;
    private int direction = 1;
    private GuardAction currentAction = GuardAction.Patrol;
    public bool OnFloor;

    private void Start()
    {
        pip = GameObject.Find("Pip");
        startPosition = transform.position;
    }

    private void Update()
    {
        float dt = Time.deltaTime;

        Vector3 guardFeet = transform.position + new Vector3(0f, -Tuning.PlayerHeight * 0.5f, 0f);
        Vector3 pipFeet = pip.transform.position + new Vector3(0f, -Tuning.PlayerHeight * 0.5f, 0f);

        var senses = new Senses
        {
            DistToPlayer = Vector3.Distance(guardFeet, pipFeet),
            PlayerVisible = true,
            EdgeAhead = IsEdgeAhead(guardFeet)
        };

        currentAction = GuardBrain.Decide(senses, currentAction);

        switch (currentAction)
        {
            case GuardAction.Patrol:
                transform.position += new Vector3(direction * Tuning.PatrolSpeed * dt, 0f, 0f);
                break;
            case GuardAction.Chase:
                direction = (int)Mathf.Sign(pipFeet.x - guardFeet.x);
                if (IsEdgeAhead(guardFeet))
                {
                    break;
                }
                transform.position += new Vector3(direction * Tuning.ChaseSpeed * dt, 0f, 0f);
                break;
            case GuardAction.TurnBack:
                direction = -direction;
                break;
        }
    }

    public void Restart()
    {
        transform.position = startPosition;
        direction = 1;
        currentAction = GuardAction.Patrol;
    }

    private bool IsEdgeAhead(Vector3 feet)
    {
        float probeX = feet.x + direction * Tuning.PlayerWidth * 0.5f + direction * Tuning.EdgeProbe;
        Vector3 probe = new Vector3(probeX, feet.y - 0.01f, 0f);

        // Floor guard: hard boundary at patrol area limits (checked before probe.y)
        if (OnFloor && GameRules.OutsideLimits(probeX, Tuning.FloorGuardMinX, Tuning.FloorGuardMaxX))
        {
            return true;
        }

        if (probe.y < 0f)
        {
            return false;
        }

        return !IsInsideAnyPlatform(probe);
    }

    private bool IsInsideAnyPlatform(Vector3 point)
    {
        for (int i = 0; i < Tuning.PlatformLefts.Length; i++)
        {
            if (IsInsidePlatform(point, Tuning.PlatformLefts[i], Tuning.PlatformTops[i]))
            {
                return true;
            }
        }
        return false;
    }

    private bool IsInsidePlatform(Vector3 point, float left, float top)
    {
        float right = left + Tuning.PlatformWidth;
        float bottom = top - Tuning.PlatformHeight;
        return point.x >= left && point.x <= right && point.y >= bottom && point.y <= top;
    }
}
