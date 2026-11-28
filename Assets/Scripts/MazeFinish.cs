
using UnityEngine;
using UnityEngine.SceneManagement;

public class MazeFinish : MonoBehaviour
{
    private bool levelCompleted = false;
    private float startTime;
    private float completionTime;

    private void Start()
    {
        startTime = Time.time;
        Time.timeScale = 1f;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (levelCompleted)
            return;

        if (other.CompareTag("Player"))
        {
            CompleteLevel();
        }
    }

    private void CompleteLevel()
    {
        levelCompleted = true;
        completionTime = Time.time - startTime;

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("Maze Completed!");
    }

    private void OnGUI()
    {
        if (!levelCompleted)
            return;

        float width = 400f;
        float height = 260f;

        Rect panel = new Rect(
            (Screen.width - width) / 2,
            (Screen.height - height) / 2,
            width,
            height
        );

        GUI.Box(panel, "");

        GUIStyle title = new GUIStyle(GUI.skin.label);
        title.fontSize = 30;
        title.fontStyle = FontStyle.Bold;
        title.alignment = TextAnchor.MiddleCenter;
        title.normal.textColor = Color.yellow;

        GUI.Label(
            new Rect(panel.x, panel.y + 20, width, 50),
            "MAZE COMPLETED!",
            title
        );

        GUIStyle message = new GUIStyle(GUI.skin.label);
        message.fontSize = 18;
        message.alignment = TextAnchor.MiddleCenter;

        GUI.Label(
            new Rect(panel.x, panel.y + 85, width, 40),
            "Time: " + completionTime.ToString("F1") + " seconds",
            message
        );

        if (GUI.Button(
            new Rect(panel.x + 80, panel.y + 145, 240, 40),
            "Restart Game"))
        {
            Time.timeScale = 1f;

            SceneManager.LoadScene(
                SceneManager.GetActiveScene().name
            );
        }

        if (GUI.Button(
            new Rect(panel.x + 80, panel.y + 195, 240, 40),
            "Quit Game"))
        {
            Time.timeScale = 1f;
            Application.Quit();
        }
    }
}
