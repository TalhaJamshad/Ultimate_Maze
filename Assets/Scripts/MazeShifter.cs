
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MazeShifter : MonoBehaviour
{
    [Header("References")]
    public Transform mazeEnvironment;
    public Transform player;

    [Header("Shift Settings")]
    public float shiftInterval = 30f;
    public float warningDuration = 5f;
    public float shiftDuration = 1.5f;
    public int wallsPerShift = 3;
    public float wallDropDistance = 3.5f;
    public float playerSafeDistance = 3f;

    private float countdown;
    private bool isShifting;
    private bool warning;

    private Transform wallsRoot;

    private List<Transform> availableWalls =
        new List<Transform>();

    private Dictionary<Transform, Vector3> originalPositions =
        new Dictionary<Transform, Vector3>();

    private List<Transform> openedWalls =
        new List<Transform>();

    private IEnumerator Start()
    {
        countdown = shiftInterval;

        yield return null;

        if (mazeEnvironment == null)
            mazeEnvironment = transform;

        wallsRoot = mazeEnvironment.Find(
            "GeneratedMaze/Walls"
        );

        if (wallsRoot == null)
        {
            Debug.LogError("Generated maze walls not found!");
            enabled = false;
            yield break;
        }

        CollectWalls();
    }

    private void CollectWalls()
    {
        MazeGenerator generator =
            mazeEnvironment.GetComponent<MazeGenerator>();

        if (generator == null)
        {
            enabled = false;
            return;
        }

        float size = generator.cellSize;

        float min = -size / 2f;

        float maxX =
            (generator.width - 1) * size + size / 2f;

        float maxZ =
            (generator.length - 1) * size + size / 2f;

        foreach (Transform wall in wallsRoot)
        {
            Vector3 pos = mazeEnvironment.InverseTransformPoint(
                wall.position
            );

            bool boundary =
                Mathf.Abs(pos.x - min) < 0.1f ||
                Mathf.Abs(pos.z - min) < 0.1f ||
                Mathf.Abs(pos.x - maxX) < 0.1f ||
                Mathf.Abs(pos.z - maxZ) < 0.1f;

            if (boundary)
                continue;

            availableWalls.Add(wall);
            originalPositions[wall] = wall.localPosition;
        }
    }

    private void Update()
    {
        if (isShifting || wallsRoot == null)
            return;

        countdown -= Time.deltaTime;

        warning = countdown <= warningDuration;

        if (countdown <= 0f)
        {
            StartCoroutine(ShiftMaze());
        }
    }

    private IEnumerator ShiftMaze()
    {
        isShifting = true;
        warning = false;

        // Close previously opened shortcuts.
        for (int i = openedWalls.Count - 1; i >= 0; i--)
        {
            Transform wall = openedWalls[i];

            if (!IsPlayerSafe(wall))
                continue;

            yield return StartCoroutine(
                MoveWall(wall, originalPositions[wall], true)
            );

            if (wall.localPosition ==
                originalPositions[wall])
            {
                openedWalls.RemoveAt(i);
            }
        }

        List<Transform> candidates =
            new List<Transform>();

        foreach (Transform wall in availableWalls)
        {
            if (!openedWalls.Contains(wall) &&
                IsPlayerSafe(wall))
            {
                candidates.Add(wall);
            }
        }

        int amount = Mathf.Min(
            Mathf.Max(0, wallsPerShift - openedWalls.Count),
            candidates.Count
        );

        for (int i = 0; i < amount; i++)
        {
            int index = Random.Range(0, candidates.Count);

            Transform wall = candidates[index];

            candidates.RemoveAt(index);

            Vector3 target =
                originalPositions[wall] -
                Vector3.up * wallDropDistance;

            openedWalls.Add(wall);

            yield return StartCoroutine(
                MoveWall(wall, target, false)
            );
        }

        countdown = shiftInterval;
        isShifting = false;
    }

    private bool IsPlayerSafe(Transform wall)
    {
        if (player == null)
            return false;

        Vector3 position = wall.parent.TransformPoint(
            originalPositions[wall]
        );

        Vector3 difference = player.position - position;

        difference.y = 0f;

        return difference.magnitude > playerSafeDistance;
    }

    private IEnumerator MoveWall(
        Transform wall,
        Vector3 target,
        bool closing)
    {
        Vector3 start = wall.localPosition;

        float elapsed = 0f;

        while (elapsed < shiftDuration)
        {
            if (closing && !IsPlayerSafe(wall))
            {
                wall.localPosition = start;
                Physics.SyncTransforms();
                yield break;
            }

            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / Mathf.Max(0.01f, shiftDuration)
            );

            t = Mathf.SmoothStep(0f, 1f, t);

            wall.localPosition =
                Vector3.Lerp(start, target, t);

            yield return null;
        }

        wall.localPosition = target;
        Physics.SyncTransforms();
    }

    private void OnGUI()
    {
        if (Time.timeScale == 0f)
            return;

        GUIStyle style = new GUIStyle(GUI.skin.label);

        style.fontSize = 24;
        style.fontStyle = FontStyle.Bold;
        style.alignment = TextAnchor.MiddleCenter;

        style.normal.textColor =
            warning ? Color.red : Color.white;

        string message;

        if (isShifting)
        {
            message = "MAZE SHIFTING...";
            style.normal.textColor = Color.yellow;
        }
        else if (warning)
        {
            message = "WARNING! MAZE SHIFT IN " +
                Mathf.CeilToInt(countdown);
        }
        else
        {
            message = "Next Shift: " +
                Mathf.CeilToInt(countdown) + "s";
        }

        GUI.Box(
            new Rect(Screen.width / 2f - 210, 15, 420, 55),
            ""
        );

        GUI.Label(
            new Rect(Screen.width / 2f - 210, 15, 420, 55),
            message,
            style
        );
    }
}
