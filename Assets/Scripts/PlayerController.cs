using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private const float FeetToCenterY = 0.24f;

    private Player player;

    private void Awake()
    {
        player = new Player();
    }

    private void Update()
    {
        float dt = Time.deltaTime;

        float horizontal = 0f;
        if (Input.GetKey(KeyCode.RightArrow)) horizontal += 1f;
        if (Input.GetKey(KeyCode.LeftArrow)) horizontal -= 1f;

        player.Move(horizontal, dt);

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
        transform.position = new Vector3(0f, FeetToCenterY, 0f);
    }
}