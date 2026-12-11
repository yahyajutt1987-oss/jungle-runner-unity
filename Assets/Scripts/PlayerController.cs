using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private const float FeetToCenterY = 0.24f;

    public RunnerState State;

    private Player player;

    private void Awake()
    {
        player = new Player();
        State = new RunnerState();
    }

    private void Update()
    {
        float dt = Time.deltaTime;

        State.Update(dt);

        player.Run(State.SpeedAt(player.Position.x), dt);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            player.Jump();
        }

        player.Update(dt);

        transform.position = new Vector3(player.Position.x, player.Position.y + FeetToCenterY, 0f);
    }

    public void Restart()
    {
        player.Restart();
        State.Reset();
        transform.position = new Vector3(0f, FeetToCenterY, 0f);
    }
}