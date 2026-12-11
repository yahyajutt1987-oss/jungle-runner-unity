using UnityEngine;

public class Chaser : MonoBehaviour
{
    private const float FeetToCenterY = 0.24f;

    private PlayerController pipController;
    private ChaserBrain brain = new ChaserBrain();
    private float x;

    private void Awake()
    {
        FindPip();
        x = transform.position.x;
    }

    private void Update()
    {
        if (pipController == null)
        {
            FindPip();
            if (pipController == null)
            {
                return;
            }
        }

        float dt = Time.deltaTime;
        float pipX = pipController.transform.position.x;
        float stamina = pipController.State.Stamina;

        brain.Update(dt, stamina);

        float targetX = pipX - brain.TargetGap();
        x = Mathf.MoveTowards(x, targetX, Tuning.ChaserMoveSpeed * dt);
        transform.position = new Vector3(x, FeetToCenterY, 0f);

        // TEMP: remove when hurdles exist
        if (Input.GetKeyDown(KeyCode.H))
        {
            Hit();
        }
    }

    public void Hit()
    {
        brain.Hit();
    }

    public void Fall()
    {
        brain.Fall();
    }

    public bool Caught => brain.Caught;

    public void Restart()
    {
        FindPip();
        float startX = pipController != null ? pipController.transform.position.x : 0f;
        brain.Reset();
        x = startX - Tuning.FollowGaps[0];
        transform.position = new Vector3(x, FeetToCenterY, 0f);
    }

    private void FindPip()
    {
        GameObject pip = GameObject.Find("Pip");
        pipController = pip != null ? pip.GetComponent<PlayerController>() : null;
    }
}