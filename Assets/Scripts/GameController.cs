using UnityEngine;

public class GameController : MonoBehaviour
{
    private const float FeetToCenterY = 0.24f;

    private PlayerController pipController;
    private Guard[] guards;
    private GameObject goal;

    private GameResult result = GameResult.Playing;

    private void Awake()
    {
        GameObject pip = GameObject.Find("Pip");
        GameObject goalObj = GameObject.Find("Goal");

        if (pip != null)
        {
            pipController = pip.GetComponent<PlayerController>();
        }
        guards = FindObjectsByType<Guard>();
        goal = goalObj;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            Restart();
            return;
        }

        if (result != GameResult.Playing)
        {
            return;
        }

        Vector3 pipPos = pipController.transform.position;
        float pipY = pipPos.y - FeetToCenterY;

        Vector3 goalPos = goal.transform.position;
        float goalY = goalPos.y - FeetToCenterY;

        bool hitGuard = false;
        foreach (var g in guards)
        {
            if (g == null)
            {
                continue;
            }
            Vector3 guardPos = g.transform.position;
            float guardY = guardPos.y - FeetToCenterY;
            if (GameRules.Overlaps(pipPos.x, pipY, guardPos.x, guardY))
            {
                hitGuard = true;
                break;
            }
        }

        if (hitGuard)
        {
            result = GameResult.Lost;
        }
        else if (guards.Length > 0)
        {
            Vector3 guardPos = guards[0].transform.position;
            float guardY = guardPos.y - FeetToCenterY;
            result = GameRules.Check(pipPos.x, pipY, guardPos.x, guardY, goalPos.x, goalY);
        }

        if (result != GameResult.Playing)
        {
            Time.timeScale = 0f;
        }
    }

    private void OnGUI()
    {
        if (result == GameResult.Playing)
        {
            return;
        }

        string message = result == GameResult.Won
            ? "You reached the lantern! Press R"
            : "The werewolf caught you! Press R";

        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.alignment = TextAnchor.MiddleCenter;
        style.fontSize = 40;

        Rect rect = new Rect(0f, Screen.height * 0.5f - 20f, Screen.width, 40f);
        GUI.Label(rect, message, style);
    }

    public void Restart()
    {
        if (pipController != null)
        {
            pipController.Restart();
        }
        foreach (var g in guards)
        {
            if (g != null)
            {
                g.Restart();
            }
        }
        Time.timeScale = 1f;
        result = GameResult.Playing;
    }
}
