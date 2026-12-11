using UnityEngine;

public class Chaser : MonoBehaviour
{
    private const float FeetToCenterY = 0.24f;

    private PlayerController pipController;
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

        float pipX = pipController.transform.position.x;
        int stage = RunnerState.Stage(pipX);
        x = ChaserBrain.NextX(x, pipX, stage, Time.deltaTime);
        transform.position = new Vector3(x, FeetToCenterY, 0f);
    }

    public void Restart()
    {
        FindPip();
        float startX = pipController != null ? pipController.transform.position.x : 0f;
        x = startX - Tuning.ChaserStartGap;
        transform.position = new Vector3(x, FeetToCenterY, 0f);
    }

    private void FindPip()
    {
        GameObject pip = GameObject.Find("Pip");
        pipController = pip != null ? pip.GetComponent<PlayerController>() : null;
    }
}