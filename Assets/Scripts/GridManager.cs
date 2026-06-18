// GridManager.cs
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    [Header("Grid Settings")]
    public int rows = 6;
    public int cols = 6;
    public float tileSpacing = 1f;

    [Header("Prefabs and References")]
    public GameObject tilePrefab; // must have Tile.cs
    public GameObject componentTokenPrefab; // must have ComponentToken.cs
    public Transform tilesParent;
    public ComponentBench bench; // reference to ComponentBench

    [Header("Animation Timings")]
    public float swapDuration = 0.12f;
    public float clearDelay = 0.12f;
    public float fallDuration = 0.12f;

    // Internal grid
    private Tile[,] grid;
    private bool isProcessing = false;

    void Start()
    {
        InitializeGrid(rows, cols);
    }

    public void InitializeGrid(int rows, int cols)
    {
        this.rows = rows;
        this.cols = cols;
        if (tilesParent == null) tilesParent = this.transform;
        grid = new Tile[rows, cols];

        // Clear existing children
        for (int i = tilesParent.childCount - 1; i >= 0; i--)
            DestroyImmediate(tilesParent.GetChild(i).gameObject);

        // Instantiate tiles
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                Vector3 pos = GridToWorld(r, c);
                GameObject go = Instantiate(tilePrefab, pos, Quaternion.identity, tilesParent);
                Tile t = go.GetComponent<Tile>();
                t.gridPos = new Vector2Int(r, c);
                t.SetColor(RandomColorNoImmediateMatch(r, c));
                grid[r, c] = t;
            }
        }

        // Resolve any accidental starting matches
        StartCoroutine(ResolveInitialMatches());
    }

    private IEnumerator ResolveInitialMatches()
    {
        yield return null;
        var matches = DetectMatches();
        while (matches.Count > 0)
        {
            yield return StartCoroutine(ClearMatches(matches));
            yield return new WaitForSeconds(0.05f);
            matches = DetectMatches();
        }
    }

    // Convert grid coords to world position
    private Vector3 GridToWorld(int r, int c)
    {
        float x = c * tileSpacing;
        float y = -r * tileSpacing;
        return new Vector3(x, y, 0f) + transform.position;
    }

    // Choose a random color that doesn't immediately create a match at spawn
    private Tile.TileColor RandomColorNoImmediateMatch(int r, int c)
    {
        Tile.TileColor[] values = (Tile.TileColor[])System.Enum.GetValues(typeof(Tile.TileColor));
        Tile.TileColor pick;
        int attempts = 0;
        do
        {
            pick = values[Random.Range(0, values.Length)];
            attempts++;
            if (attempts > 10) break;
        } while (WouldCreateMatchAtSpawn(r, c, pick));
        return pick;
    }

    private bool WouldCreateMatchAtSpawn(int r, int c, Tile.TileColor color)
    {
        // Check left two
        if (c >= 2)
        {
            if (grid[r, c - 1] != null && grid[r, c - 2] != null)
            {
                if (grid[r, c - 1].color == color && grid[r, c - 2].color == color) return true;
            }
        }
        // Check up two
        if (r >= 2)
        {
            if (grid[r - 1, c] != null && grid[r - 2, c] != null)
            {
                if (grid[r - 1, c].color == color && grid[r - 2, c].color == color) return true;
            }
        }
        return false;
    }

    // Public API to attempt a swap between two tiles (by grid coords)
    public void TrySwap(Vector2Int aPos, Vector2Int bPos)
    {
        if (isProcessing) return;
        if (!InBounds(aPos) || !InBounds(bPos)) return;
        StartCoroutine(SwapAndResolve(aPos, bPos));
    }

    private IEnumerator SwapAndResolve(Vector2Int aPos, Vector2Int bPos)
    {
        isProcessing = true;
        Tile a = grid[aPos.x, aPos.y];
        Tile b = grid[bPos.x, bPos.y];
        if (a == null || b == null) { isProcessing = false; yield break; }

        yield return StartCoroutine(AnimateSwap(a, b));

        // Swap in array
        SwapGridPositions(aPos, bPos);

        // Check for matches
        var matches = DetectMatches();
        if (matches.Count == 0)
        {
            // No match -> swap back
            yield return StartCoroutine(AnimateSwap(a, b));
            SwapGridPositions(aPos, bPos);
            // Optionally play invalid swap SFX here
            isProcessing = false;
            yield break;
        }

        // Clear matches and process chain reactions
        while (true)
        {
            yield return StartCoroutine(ClearMatches(matches));
            ApplyGravityAndRefill();
            yield return new WaitForSeconds(fallDuration + 0.02f);
            matches = DetectMatches();
            if (matches.Count == 0) break;
        }

        isProcessing = false;
    }

    private IEnumerator AnimateSwap(Tile a, Tile b)
    {
        Vector3 aPos = a.transform.position;
        Vector3 bPos = b.transform.position;
        float t = 0f;
        while (t < swapDuration)
        {
            t += Time.deltaTime;
            float f = Mathf.Clamp01(t / swapDuration);
            a.transform.position = Vector3.Lerp(aPos, bPos, f);
            b.transform.position = Vector3.Lerp(bPos, aPos, f);
            yield return null;
        }
        a.transform.position = bPos;
        b.transform.position = aPos;
    }

    private void SwapGridPositions(Vector2Int aPos, Vector2Int bPos)
    {
        Tile a = grid[aPos.x, aPos.y];
        Tile b = grid[bPos.x, bPos.y];
        grid[aPos.x, aPos.y] = b;
        grid[bPos.x, bPos.y] = a;

        // Update their stored grid positions
        if (grid[aPos.x, aPos.y] != null) grid[aPos.x, aPos.y].gridPos = new Vector2Int(aPos.x, aPos.y);
        if (grid[bPos.x, bPos.y] != null) grid[bPos.x, bPos.y].gridPos = new Vector2Int(bPos.x, bPos.y);
    }

    // Detect all horizontal and vertical matches of length >= 3
    public List<List<Tile>> DetectMatches()
    {
        List<List<Tile>> matches = new List<List<Tile>>();
        bool[,] visited = new bool[rows, cols];

        // Horizontal
        for (int r = 0; r < rows; r++)
        {
            int c = 0;
            while (c < cols)
            {
                if (grid[r, c] == null) { c++; continue; }
                Tile.TileColor color = grid[r, c].color;
                int start = c;
                int length = 1;
                c++;
                while (c < cols && grid[r, c] != null && grid[r, c].color == color)
                {
                    length++; c++;
                }
                if (length >= 3)
                {
                    List<Tile> group = new List<Tile>();
                    for (int i = start; i < start + length; i++)
                    {
                        if (!visited[r, i])
                        {
                            group.Add(grid[r, i]);
                            visited[r, i] = true;
                        }
                    }
                    if (group.Count > 0) matches.Add(group);
                }
            }
        }

        // Vertical
        for (int c = 0; c < cols; c++)
        {
            int r = 0;
            while (r < rows)
            {
                if (grid[r, c] == null) { r++; continue; }
                Tile.TileColor color = grid[r, c].color;
                int start = r;
                int length = 1;
                r++;
                while (r < rows && grid[r, c] != null && grid[r, c].color == color)
                {
                    length++; r++;
                }
                if (length >= 3)
                {
                    List<Tile> group = new List<Tile>();
                    for (int i = start; i < start + length; i++)
                    {
                        if (!visited[i, c])
                        {
                            group.Add(grid[i, c]);
                            visited[i, c] = true;
                        }
                    }
                    if (group.Count > 0) matches.Add(group);
                }
            }
        }

        return matches;
    }

    // Clear matches, play animations, and emit component tokens
    public IEnumerator ClearMatches(List<List<Tile>> matches)
    {
        // Mark tiles to clear and emit components
        HashSet<Tile> toClear = new HashSet<Tile>();
        foreach (var group in matches)
        {
            foreach (var t in group)
            {
                toClear.Add(t);
            }
        }

        // Play clear animations
        foreach (var t in toClear)
        {
            StartCoroutine(t.PlayClearAnimation());
        }

        // Wait for animation
        yield return new WaitForSeconds(clearDelay);

        // For each distinct match group, emit a component token based on color
        foreach (var group in matches)
        {
            if (group.Count == 0) continue;
            Tile.TileColor color = group[0].color;
            // Emit one token per match group (tweak as desired)
            EmitComponent(color, 1);
        }

        // Remove tiles from grid and destroy gameobjects
        foreach (var t in toClear)
        {
            Vector2Int pos = t.gridPos;
            grid[pos.x, pos.y] = null;
            Destroy(t.gameObject);
        }
    }

    // Gravity: drop tiles down to fill empty spaces and spawn new tiles at top
    private void ApplyGravityAndRefill()
    {
        for (int c = 0; c < cols; c++)
        {
            int writeRow = rows - 1;
            for (int r = rows - 1; r >= 0; r--)
            {
                if (grid[r, c] != null)
                {
                    if (r != writeRow)
                    {
                        // Move tile visually and in array
                        Tile t = grid[r, c];
                        grid[writeRow, c] = t;
                        grid[r, c] = null;
                        t.gridPos = new Vector2Int(writeRow, c);
                        StartCoroutine(AnimateTileToPosition(t, GridToWorld(writeRow, c)));
                    }
                    writeRow--;
                }
            }

            // Fill remaining with new tiles
            for (int r = writeRow; r >= 0; r--)
            {
                Vector3 spawnPos = GridToWorld(-1, c); // spawn above the grid
                GameObject go = Instantiate(tilePrefab, spawnPos, Quaternion.identity, tilesParent);
                Tile t = go.GetComponent<Tile>();
                t.gridPos = new Vector2Int(r, c);
                t.SetColor(RandomColorNoImmediateMatch(r, c));
                grid[r, c] = t;
                StartCoroutine(AnimateTileToPosition(t, GridToWorld(r, c)));
            }
        }
    }

    private IEnumerator AnimateTileToPosition(Tile t, Vector3 target)
    {
        Vector3 start = t.transform.position;
        float ttime = 0f;
        while (ttime < fallDuration)
        {
            ttime += Time.deltaTime;
            float f = Mathf.Clamp01(ttime / fallDuration);
            t.transform.position = Vector3.Lerp(start, target, f);
            yield return null;
        }
        t.transform.position = target;
    }

    // Emit a component token to the bench
    private void EmitComponent(Tile.TileColor color, int amount = 1)
    {
        if (componentTokenPrefab == null || bench == null)
        {
            Debug.LogWarning("ComponentToken prefab or bench not assigned.");
            return;
        }

        // Instantiate token(s) and try to add to bench
        for (int i = 0; i < amount; i++)
        {
            GameObject go = Instantiate(componentTokenPrefab, bench.transform.position, Quaternion.identity);
            ComponentToken token = go.GetComponent<ComponentToken>();
            token.Initialize(color, 1);
            bool added = bench.AddComponent(token);
            if (!added)
            {
                // Bench full: destroy token and optionally show UI hint
                Destroy(go);
                // TODO: show bench full feedback
            }
        }
    }

    private bool InBounds(Vector2Int p)
    {
        return p.x >= 0 && p.x < rows && p.y >= 0 && p.y < cols;
    }
}

