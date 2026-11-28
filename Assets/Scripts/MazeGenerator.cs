
using System.Collections.Generic;
using UnityEngine;

public class MazeGenerator : MonoBehaviour
{
    [Header("Maze Settings")]
    [Min(2)] public int width = 5;
    [Min(2)] public int length = 5;

    public float cellSize = 4f;
    public float wallHeight = 3f;
    public float wallThickness = 0.3f;

    [Header("Prefabs")]
    public GameObject floorPrefab;
    public GameObject wallPrefab;

    [Header("Player")]
    public Transform player;

    [Header("Generation")]
    public bool generateOnStart = true;
    public bool randomSeed = true;
    public int seed = 12345;

    private System.Random random;
    private Cell[,] cells;

    private class Cell
    {
        public bool visited;
        public bool[] walls = { true, true, true, true };
    }

    private readonly Vector2Int[] directions =
    {
        new Vector2Int(0, 1),
        new Vector2Int(1, 0),
        new Vector2Int(0, -1),
        new Vector2Int(-1, 0)
    };

    private void Awake()
    {
        if (generateOnStart)
            GenerateMaze();
    }

    [ContextMenu("Generate Maze")]
    public void GenerateMaze()
    {
        if (!floorPrefab || !wallPrefab)
        {
            Debug.LogError("Assign both prefabs first.");
            return;
        }

        ClearMaze();

        width = Mathf.Max(2, width);
        length = Mathf.Max(2, length);

        random = new System.Random(
            randomSeed ? System.Environment.TickCount : seed
        );

        cells = new Cell[width, length];

        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < length; z++)
                cells[x, z] = new Cell();
        }

        GeneratePaths();

        // Entrance and exit
        cells[0, 0].walls[2] = false;
        cells[width - 1, length - 1].walls[0] = false;

        Transform root = CreateGroup(
            "GeneratedMaze", transform
        );

        Transform floors = CreateGroup("Floors", root);
        Transform walls = CreateGroup("Walls", root);

        float half = cellSize / 2f;

        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < length; z++)
            {
                Vector3 center = new Vector3(
                    x * cellSize, 0, z * cellSize
                );

                CreateFloor(center, floors);

                Cell cell = cells[x, z];

                if (cell.walls[0])
                    CreateWall(
                        center + Vector3.forward * half,
                        0, walls
                    );

                if (cell.walls[1])
                    CreateWall(
                        center + Vector3.right * half,
                        90, walls
                    );

                if (z == 0 && cell.walls[2])
                    CreateWall(
                        center - Vector3.forward * half,
                        0, walls
                    );

                if (x == 0 && cell.walls[3])
                    CreateWall(
                        center - Vector3.right * half,
                        90, walls
                    );
            }
        }

        Transform entrance = CreateGroup("Entrance", root);
        entrance.localPosition = Vector3.zero;

        Transform exit = CreateGroup("Exit", root);
        exit.localPosition = new Vector3(
            (width - 1) * cellSize,
            0,
            (length - 1) * cellSize
        );

        SpawnPlayer();

        Physics.SyncTransforms();

        Debug.Log("Maze generated successfully.");
    }

    private void GeneratePaths()
    {
        Stack<Vector2Int> stack = new Stack<Vector2Int>();

        cells[0, 0].visited = true;
        stack.Push(Vector2Int.zero);

        while (stack.Count > 0)
        {
            Vector2Int current = stack.Peek();

            List<int> available = new List<int>();

            for (int i = 0; i < 4; i++)
            {
                Vector2Int next = current + directions[i];

                if (next.x >= 0 && next.x < width &&
                    next.y >= 0 && next.y < length &&
                    !cells[next.x, next.y].visited)
                {
                    available.Add(i);
                }
            }

            if (available.Count == 0)
            {
                stack.Pop();
                continue;
            }

            int direction =
                available[random.Next(available.Count)];

            Vector2Int neighbor =
                current + directions[direction];

            cells[current.x, current.y]
                .walls[direction] = false;

            cells[neighbor.x, neighbor.y]
                .walls[(direction + 2) % 4] = false;

            cells[neighbor.x, neighbor.y].visited = true;

            stack.Push(neighbor);
        }
    }

    private void CreateFloor(Vector3 position, Transform parent)
    {
        Transform holder = CreateGroup("Floor", parent);
        holder.localPosition = position;

        FitVisual(
            floorPrefab,
            holder,
            new Vector3(cellSize, 0.2f, cellSize),
            new Vector3(0, -0.1f, 0),
            false
        );

        BoxCollider box =
            holder.gameObject.AddComponent<BoxCollider>();

        box.center = new Vector3(0, -0.1f, 0);
        box.size = new Vector3(cellSize, 0.2f, cellSize);
        box.isTrigger = false;
    }

    private void CreateWall(
        Vector3 position,
        float rotation,
        Transform parent)
    {
        Transform holder = CreateGroup("MazeWall", parent);

        holder.localPosition = position;
        holder.localRotation =
            Quaternion.Euler(0, rotation, 0);

        FitVisual(
            wallPrefab,
            holder,
            new Vector3(
                cellSize, wallHeight, wallThickness
            ),
            new Vector3(0, wallHeight / 2f, 0),
            true
        );

        BoxCollider box =
            holder.gameObject.AddComponent<BoxCollider>();

        box.center = new Vector3(0, wallHeight / 2f, 0);

        box.size = new Vector3(
            cellSize, wallHeight, wallThickness
        );

        box.isTrigger = false;
    }

    private void FitVisual(
        GameObject prefab,
        Transform holder,
        Vector3 targetSize,
        Vector3 targetCenter,
        bool isWall)
    {
        Transform pivot = CreateGroup("Visual", holder);

        GameObject model = Instantiate(prefab, pivot);

        model.transform.localPosition = Vector3.zero;
        model.transform.localRotation = Quaternion.identity;
        model.SetActive(true);

        foreach (Collider col in
                 model.GetComponentsInChildren<Collider>(true))
        {
            col.enabled = false;
        }

        foreach (Transform child in
                 model.GetComponentsInChildren<Transform>(true))
        {
            child.gameObject.isStatic = false;
        }

        Bounds bounds = GetLocalBounds(pivot);

        // Correct wall orientation if its long axis is Z.
        if (isWall && bounds.size.z > bounds.size.x)
        {
            model.transform.localRotation =
                Quaternion.Euler(0, 90, 0);

            bounds = GetLocalBounds(pivot);
        }

        Vector3 size = bounds.size;

        Vector3 scale = new Vector3(
            targetSize.x / Mathf.Max(size.x, 0.001f),
            targetSize.y / Mathf.Max(size.y, 0.001f),
            targetSize.z / Mathf.Max(size.z, 0.001f)
        );

        // Avoid extreme scaling of flat meshes.
        if (size.x < 0.001f) scale.x = 1;
        if (size.y < 0.001f) scale.y = 1;
        if (size.z < 0.001f) scale.z = 1;

        pivot.localScale = scale;

        pivot.localPosition =
            targetCenter - Vector3.Scale(bounds.center, scale);
    }

    private Bounds GetLocalBounds(Transform root)
    {
        MeshFilter[] filters =
            root.GetComponentsInChildren<MeshFilter>();

        Bounds result = new Bounds();
        bool initialized = false;

        foreach (MeshFilter filter in filters)
        {
            if (!filter.sharedMesh)
                continue;

            MeshRenderer renderer =
                filter.GetComponent<MeshRenderer>();

            if (!renderer || !renderer.enabled)
                continue;

            Bounds b = filter.sharedMesh.bounds;

            for (int i = 0; i < 8; i++)
            {
                Vector3 corner = b.center + new Vector3(
                    (i & 1) == 0 ? -b.extents.x : b.extents.x,
                    (i & 2) == 0 ? -b.extents.y : b.extents.y,
                    (i & 4) == 0 ? -b.extents.z : b.extents.z
                );

                Vector3 point = root.InverseTransformPoint(
                    filter.transform.TransformPoint(corner)
                );

                if (!initialized)
                {
                    result = new Bounds(point, Vector3.zero);
                    initialized = true;
                }
                else
                {
                    result.Encapsulate(point);
                }
            }
        }

        return result;
    }

    private void SpawnPlayer()
    {
        if (!player)
            return;

        CharacterController controller =
            player.GetComponent<CharacterController>();

        bool wasEnabled =
            controller != null && controller.enabled;

        if (controller)
            controller.enabled = false;

        player.position = transform.TransformPoint(
            new Vector3(0, 0.1f, 0)
        );

        player.rotation = transform.rotation;

        if (controller)
            controller.enabled = wasEnabled;
    }

    private Transform CreateGroup(
        string objectName,
        Transform parent)
    {
        GameObject group = new GameObject(objectName);
        group.transform.SetParent(parent, false);
        return group.transform;
    }

    [ContextMenu("Clear Maze")]
    public void ClearMaze()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);

            if (child.name != "GeneratedMaze")
                continue;

            child.gameObject.SetActive(false);

            if (Application.isPlaying)
                Destroy(child.gameObject);
            else
                DestroyImmediate(child.gameObject);
        }
    }
}
