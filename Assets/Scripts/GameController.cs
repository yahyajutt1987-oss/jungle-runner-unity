using UnityEngine;

public class GameController : MonoBehaviour
{
    private const float FeetToCenterY = 0.24f;

    private PlayerController pipController;
    private Guard[] guards;
    private Chaser chaser;
    private Level level;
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
        chaser = FindAnyObjectByType<Chaser>();
        level = FindAnyObjectByType<Level>();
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

        if (chaser != null && chaser.Caught)
        {
            result = GameResult.Lost;
        }
        else if (hitGuard)
        {
            result = GameResult.Lost;
        }
        else if (guards.Length > 0)
        {
            Vector3 guardPos = guards[0].transform.position;
            float guardY = guardPos.y - FeetToCenterY;
            result = GameRules.Check(pipPos.x, pipY, guardPos.x, guardY, goalPos.x, goalY);
        }
        else
        {
            // No active guards: only the goal and LoseY can decide the result.
            result = GameRules.Check(pipPos.x, pipY, -1000f, 0f, goalPos.x, goalY);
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
            var pipPos = pipController.transform.position;
            float pipX = pipPos.x;

            int stage = RunnerState.Stage(pipX);
            string stageName = RunnerState.StageName(stage);
            int distance = (int)pipX;
            int coins = pipController.State.Coins;
            int stamina = (int)pipController.State.Stamina;

            string hud = string.Format("Stage {0} - {1}   Distance {2}/300   Coins {3}   Stamina {4}",
                stage, stageName, distance, coins, stamina);

            GUIStyle hudStyle = new GUIStyle(GUI.skin.label);
            hudStyle.alignment = TextAnchor.MiddleLeft;
            hudStyle.fontSize = 20;
            Rect hudRect = new Rect(10f, 10f, Screen.width - 20f, 30f);
            GUI.Label(hudRect, hud, hudStyle);

            return;
        }

        float caughtPipX = pipController != null ? pipController.transform.position.x : 0f;
        int coinCount = pipController != null ? pipController.State.Coins : 0;

        string message = result == GameResult.Won
            ? string.Format("You reached the lantern! Coins {0}. Press R", coinCount)
            : string.Format("The werewolf caught you! Distance {0}. Press R", (int)caughtPipX);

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
        if (chaser != null)
        {
            chaser.Restart();
        }
        if (level != null)
        {
            level.Restart();
        }
        Time.timeScale = 1f;
        result = GameResult.Playing;
    }
}
