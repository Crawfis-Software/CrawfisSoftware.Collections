# CrawfisSoftware.Collections

A .NET Standard 2.1 library providing specialized collection types for graph algorithms, procedural generation, and concurrent programming.

## Overview

`CrawfisSoftware.Collections` provides a unified interface (`IPriorityCollection<T>`) for working with different data structures commonly used in graph algorithms and pathfinding. By abstracting queue, stack, heap, and ring buffer implementations behind a common interface, you can easily switch between breadth-first search (BFS), depth-first search (DFS), A*, and Dijkstra's algorithms by simply changing the collection type.

## CrawfisSoftware.Graph integration: indexed traversal APIs

The traversal extensions are implemented in the `CrawfisSoftware.Graph` project/package, and are designed to use the collections in this package as interchangeable “frontier” implementations.

### `IndexedGraphTraversalExtensions` (BFS / DFS / Dijkstra)

These extension methods construct the appropriate enumerator and pick the right `IPriorityCollection<T>` adaptor for you:

- BFS uses `QueueAdaptor<T>`
- DFS uses `StackAdaptor<T>`
- Dijkstra uses `HeapAdaptor<T>` with a path-cost comparer

Examples (node indices):

```csharp
using CrawfisSoftware.Collections.Graph;

IIndexedGraph<string, float> graph = /* ... */;
int start = 0;

// BFS
foreach (int node in graph.BreadthFirstTraversalNodes(start))
{
    // visit node
}

// DFS
foreach (int node in graph.DepthFirstTraversalNodes(start))
{
    // visit node
}

// Dijkstra (edge.Value is used as the numeric cost here)
foreach (var (nodeIndex, cost) in graph.DijkstraTraversalNodes(start, edge => edge.Value))
{
    // nodeIndex reached with best-known cost
}
```

Examples (edges for parent/path reconstruction):

```csharp
using CrawfisSoftware.Collections.Graph;

IIndexedGraph<string, int> graph = /* ... */;
int start = 0;

var parent = new Dictionary<int, IIndexedEdge<int>>();
foreach (var edge in graph.BreadthFirstTraversalNodesWithEdges(start))
{
    if (!parent.ContainsKey(edge.To))
        parent[edge.To] = edge;
}
```

### `IndexedGraphEnumerator<N, E>` (custom traversal order)

If you want to explicitly control the traversal policy, you can create an `IndexedGraphEnumerator<N,E>` directly and supply your own `IPriorityCollection<int>`.

```csharp
using CrawfisSoftware.Collections.Graph;

IIndexedGraph<string, int> graph = /* ... */;
int start = 0;

// Equivalent to DFS
var dfs = new IndexedGraphEnumerator<string, int>(graph, new StackAdaptor<int>());
foreach (int node in dfs.TraverseNodes(start))
{
}

// Equivalent to BFS
var bfs = new IndexedGraphEnumerator<string, int>(graph, new QueueAdaptor<int>());
foreach (int node in bfs.TraverseNodes(start))
{
}
```

This is the main “consistent interface” story: the enumerator is stable, and the collection you supply determines the traversal behavior.

## Key Features

- **Unified Collection Interface**: Single interface for Queue, Stack, Heap, Ring Buffer, and more
- **Thread-Safe Wrappers**: Blocking and non-blocking thread-safe collections
- **Double Buffering**: Producer-consumer patterns for single and multi-threaded scenarios
- **Factory Pattern**: Easy creation of collections with `PriorityCollectionFactory`
- **Index Shuffling**: Utilities for random selection and shuffling
- **Extension Methods**: Cartesian products, infinite sequences, enum flag operations

## Installation

This is a .NET Standard 2.1 library. Reference the project or built assembly in your solution.

```xml
<ProjectReference Include="..\Collections\CrawfisSoftware.Collections.csproj" />
```

## Core Components

### IPriorityCollection&lt;T&gt;

The central interface providing a consistent API across different collection types:

```csharp
public interface IPriorityCollection<T>
{
    T GetNext();        // Remove and return next element
    T Peek();           // View next element without removing
    void Put(T item);   // Add element to collection
    int Count { get; }  // Number of elements
    void Clear();       // Remove all elements
    bool IsFull();      // Check if collection is at capacity
}
```

### Collection Implementations

#### QueueAdaptor&lt;T&gt; - FIFO Queue
Use for **Breadth-First Search (BFS)** and level-order traversals.

```csharp
var queue = new QueueAdaptor<Node>(capacity: 100);
queue.Put(startNode);
while (queue.Count > 0)
{
    var current = queue.GetNext();
    // Process current node...
    foreach (var neighbor in current.Neighbors)
        queue.Put(neighbor);
}
```

#### StackAdaptor&lt;T&gt; - LIFO Stack
Use for **Depth-First Search (DFS)** and backtracking algorithms.

```csharp
var stack = new StackAdaptor<Node>(capacity: 100);
stack.Put(startNode);
while (stack.Count > 0)
{
    var current = stack.GetNext();
    // Process current node...
    foreach (var neighbor in current.Neighbors)
        stack.Put(neighbor);
}
```

#### HeapAdaptor&lt;T&gt; - Min Heap / Priority Queue
Use for **A\*** and **Dijkstra's** algorithms where you need the lowest-cost node.

```csharp
var comparer = Comparer<PathNode>.Create((a, b) => a.Cost.CompareTo(b.Cost));
var heap = new HeapAdaptor<PathNode>(capacity: 100, costComparer: comparer);

heap.Put(new PathNode(startNode, 0));
while (heap.Count > 0)
{
    var current = heap.GetNext(); // Returns node with lowest cost
    if (current.Node == goalNode)
        break;

    foreach (var neighbor in current.Node.Neighbors)
    {
        var newCost = current.Cost + EdgeCost(current.Node, neighbor);
        heap.Put(new PathNode(neighbor, newCost));
    }
}
```

#### RingBuffer&lt;T&gt; - Circular Buffer
Fixed-size FIFO buffer that overwrites old data when full. Useful for streaming data or keeping only recent history.

```csharp
var buffer = new RingBuffer<int>(capacity: 10);
for (int i = 0; i < 15; i++)
    buffer.Put(i); // Oldest entries (0-4) are automatically discarded
```

#### StickyBuffer&lt;T&gt; - Current State Holder
Always holds exactly one value. Replaces on `Put()`, retains on `GetNext()`.

```csharp
var state = new StickyBuffer<GameState>(initialState);
state.Put(newState);        // Replaces current state
var current = state.Peek(); // Always returns most recent state
```

### Factory Pattern

Create collections dynamically using `PriorityCollectionFactory`:

```csharp
// Easily switch algorithm behavior by changing collection type
var collection = PriorityCollectionFactory.createQueue<Node>(
    PriorityCollectionType.Queue,  // BFS: Use Queue
    // PriorityCollectionType.Stack,  // DFS: Use Stack
    // PriorityCollectionType.Heap,   // A*/Dijkstra: Use Heap
    capacity: 100
);
```

Available types:
- `PriorityCollectionType.Queue` - Breadth-first (BFS)
- `PriorityCollectionType.Stack` - Depth-first (DFS)
- `PriorityCollectionType.Heap` - Priority-based (A*, Dijkstra)
- `PriorityCollectionType.RingBuffer` - Fixed-size circular
- `PriorityCollectionType.CurrentState` - Single sticky value

### Thread-Safe Collections

#### PriorityCollectionNonBlocking&lt;T&gt;
Thread-safe wrapper using locks. Operations return immediately even if collection is empty/full.

```csharp
var threadSafeQueue = new PriorityCollectionNonBlocking<WorkItem>(
    PriorityCollectionType.Queue,
    capacity: 1000
);

// Safe to call from multiple threads
Task.Run(() => threadSafeQueue.Put(workItem));
Task.Run(() => {
    if (threadSafeQueue.Count > 0)
        var item = threadSafeQueue.GetNext();
});
```

#### PriorityCollectionBlocking&lt;T&gt;
Blocks threads when buffer is empty (on `GetNext`) or full (on `Put`). Ideal for producer-consumer patterns.

```csharp
var blockingQueue = new PriorityCollectionBlocking<Task>(
    PriorityCollectionType.RingBuffer,
    capacity: 50
);

// Producer thread - blocks if queue is full
Task.Run(() => {
    while (producing)
        blockingQueue.Put(GenerateTask()); // Blocks when full
});

// Consumer thread - blocks if queue is empty
Task.Run(() => {
    while (!quit)
    {
        var task = blockingQueue.GetNext(); // Blocks when empty
        ProcessTask(task);
    }
});

// Signal consumers to stop waiting
blockingQueue.Quit();
```

### Double Buffering

#### DoubleBuffer&lt;T&gt;
Simple double-buffer for single-threaded scenarios (e.g., graphics rendering, data processing pipelines).

```csharp
var buffers = new DoubleBuffer<List<Particle>>(
    new List<Particle>(),
    new List<Particle>()
);

// Render loop
while (rendering)
{
    // Fill back buffer
    buffers.Back.Clear();
    GenerateParticles(buffers.Back);

    // Swap buffers
    buffers.SwapBuffers();

    // Render front buffer
    RenderParticles(buffers.Front);
}
```

#### DoubleBufferGated&lt;T&gt;
Advanced double-buffer for one master and one slave thread. **Use with caution** - requires careful initialization and understanding of threading constraints.

```csharp
var gatedBuffers = new DoubleBufferGated<DataSet>(dataset1, dataset2);

// Master thread
Task.Run(() => {
    gatedBuffers.Initialize(isMaster: true);
    while (running)
    {
        ProcessData(gatedBuffers.Front);
        gatedBuffers.SwapBuffers(isMaster: true, blockMaster: false);
    }
});

// Slave thread
Task.Run(() => {
    gatedBuffers.Initialize(isMaster: false);
    while (running)
    {
        FillData(gatedBuffers.Back);
        gatedBuffers.SwapBuffers(isMaster: false, blockMaster: false);
    }
});
```

## Utility Classes

### IndexShuffling

Generate randomized or shuffled index arrays for procedural generation and sampling.

```csharp
// Random shuffle without duplicates (if possible)
int[] indices = IndexShuffling.RandomShuffle(
    random: new Random(seed),
    totalSetSize: 100,
    numberOfChoices: 10
);

// Random choices with possible duplicates
int[] choices = IndexShuffling.RandomChoices(
    totalSetSize: 100,
    numberOfChoices: 10
);

// Single random index replicated
int[] singleChoice = IndexShuffling.ReplicateRandomIndex(
    totalSetSize: 100,
    numberOfChoices: 10
); // All elements are the same random index

// Flexible generation
int[] flexible = IndexShuffling.GenerateChoices(
    random: new Random(),
    totalSetSize: 50,
    numberOfChoices: 20,
    singleChoice: false,
    noDuplicates: true
);

// Interleave two sets
var interleaved = IndexShuffling.InterleaveSets(
    random: new Random(),
    desiredSetSize: 10,
    setOneLocations: new[] { 0, 2, 4 },
    setOne: new[] { "A", "B", "C" },
    setTwo: new[] { "X", "Y", "Z" }
);
// Result might be: ["A", "X", "B", "Y", "C", "Z", "X", "Y", "Z", "X"]
```

### GenericCommand&lt;T&gt;

Command pattern implementation using generics and lambda expressions.

```csharp
var command = new GenericCommand<GameObject>(
    receiver: player,
    commandToExecute: (obj) => obj.TakeDamage(10)
);

command.Execute(); // Invokes player.TakeDamage(10)
```

## Extension Methods (CrawfisSoftware.Extensions)

### Shuffle and Infinite Sequences

```csharp
using CrawfisSoftware.Extensions;

var items = new[] { 1, 2, 3, 4, 5 };

// Shuffle
var shuffled = items.Shuffle().ToArray();

// Infinite repetition
var infinite = items.MakeInfinite().Take(20); // Repeats items infinitely

// Take with repeats
var repeated = items.TakeWithRepeats(10); // Takes 10, repeating if necessary
```

### Cartesian Product

```csharp
var set1 = new[] { "A", "B" };
var set2 = new[] { "1", "2" };
var set3 = new[] { "X", "Y" };

var product = EnumerableExtensions.CartesianProduct(set1, set2, set3);
// Results in: { (A,1,X), (A,1,Y), (A,2,X), (A,2,Y), (B,1,X), ... }
```

### Enum Flag Operations

```csharp
[Flags]
public enum Direction
{
    None = 0,
    North = 1,
    East = 2,
    South = 4,
    West = 8
}

// Combine flags
var directions = new[] { Direction.North, Direction.East };
Direction combined = directions.EnumFlagUnion(); // Direction.North | Direction.East

// Extract individual flags
Direction flags = Direction.North | Direction.East | Direction.South;
var individual = flags.EnumFlagSubsets().ToArray();
// Results in: [Direction.North, Direction.East, Direction.South]
```

## Graph Algorithm Examples

### Breadth-First Search (BFS)

```csharp
public List<Node> BFS(Node start, Node goal)
{
    var frontier = new QueueAdaptor<Node>(100);
    var visited = new HashSet<Node>();
    var cameFrom = new Dictionary<Node, Node>();

    frontier.Put(start);
    visited.Add(start);

    while (frontier.Count > 0)
    {
        var current = frontier.GetNext();

        if (current == goal)
            return ReconstructPath(cameFrom, start, goal);

        foreach (var neighbor in current.Neighbors)
        {
            if (!visited.Contains(neighbor))
            {
                frontier.Put(neighbor);
                visited.Add(neighbor);
                cameFrom[neighbor] = current;
            }
        }
    }

    return null; // No path found
}
```

### Depth-First Search (DFS)

```csharp
public List<Node> DFS(Node start, Node goal)
{
    var frontier = new StackAdaptor<Node>(100);  // Only difference: Stack instead of Queue
    var visited = new HashSet<Node>();
    var cameFrom = new Dictionary<Node, Node>();

    frontier.Put(start);
    visited.Add(start);

    while (frontier.Count > 0)
    {
        var current = frontier.GetNext();

        if (current == goal)
            return ReconstructPath(cameFrom, start, goal);

        foreach (var neighbor in current.Neighbors)
        {
            if (!visited.Contains(neighbor))
            {
                frontier.Put(neighbor);
                visited.Add(neighbor);
                cameFrom[neighbor] = current;
            }
        }
    }

    return null;
}
```

### A* Pathfinding

```csharp
public class PathNode
{
    public Node Node { get; set; }
    public float GCost { get; set; }  // Cost from start
    public float HCost { get; set; }  // Heuristic to goal
    public float FCost => GCost + HCost;
}

public List<Node> AStar(Node start, Node goal)
{
    var comparer = Comparer<PathNode>.Create((a, b) => a.FCost.CompareTo(b.FCost));
    var frontier = new HeapAdaptor<PathNode>(100, comparer);
    var visited = new HashSet<Node>();
    var cameFrom = new Dictionary<Node, Node>();
    var gScore = new Dictionary<Node, float> { [start] = 0 };

    frontier.Put(new PathNode
    {
        Node = start,
        GCost = 0,
        HCost = Heuristic(start, goal)
    });

    while (frontier.Count > 0)
    {
        var current = frontier.GetNext();

        if (current.Node == goal)
            return ReconstructPath(cameFrom, start, goal);

        if (visited.Contains(current.Node))
            continue;

        visited.Add(current.Node);

        foreach (var neighbor in current.Node.Neighbors)
        {
            float tentativeG = current.GCost + EdgeCost(current.Node, neighbor);

            if (!gScore.ContainsKey(neighbor) || tentativeG < gScore[neighbor])
            {
                gScore[neighbor] = tentativeG;
                cameFrom[neighbor] = current.Node;

                frontier.Put(new PathNode
                {
                    Node = neighbor,
                    GCost = tentativeG,
                    HCost = Heuristic(neighbor, goal)
                });
            }
        }
    }

    return null;
}
```

### Dijkstra's Algorithm

```csharp
public Dictionary<Node, float> Dijkstra(Node start)
{
    var comparer = Comparer<PathNode>.Create((a, b) => a.GCost.CompareTo(b.GCost));
    var frontier = new HeapAdaptor<PathNode>(100, comparer);
    var distances = new Dictionary<Node, float> { [start] = 0 };
    var visited = new HashSet<Node>();

    frontier.Put(new PathNode { Node = start, GCost = 0 });

    while (frontier.Count > 0)
    {
        var current = frontier.GetNext();

        if (visited.Contains(current.Node))
            continue;

        visited.Add(current.Node);

        foreach (var neighbor in current.Node.Neighbors)
        {
            float newDist = distances[current.Node] + EdgeCost(current.Node, neighbor);

            if (!distances.ContainsKey(neighbor) || newDist < distances[neighbor])
            {
                distances[neighbor] = newDist;
                frontier.Put(new PathNode { Node = neighbor, GCost = newDist });
            }
        }
    }

    return distances; // Distances from start to all reachable nodes
}
```

## Common Use Cases

### Game Development
- **Pathfinding**: A* for NPC navigation
- **AI Decision Trees**: DFS for behavior evaluation
- **Level Generation**: BFS for room connectivity, IndexShuffling for procedural layouts
- **Particle Systems**: DoubleBuffer for smooth rendering
- **State Management**: StickyBuffer for current game state

### Data Processing
- **Stream Processing**: RingBuffer for sliding windows
- **Task Queues**: PriorityCollectionBlocking for worker threads
- **Graph Analysis**: BFS/DFS for connectivity, cycle detection
- **Batch Processing**: DoubleBuffer for producer-consumer patterns

### Procedural Generation
- **Maze Generation**: DFS for maze carving, BFS for shortest paths
- **Dungeon Layouts**: IndexShuffling for room placement
- **Terrain Generation**: Multi-level sampling with shuffled indices

### Concurrent Programming
- **Thread-Safe Queues**: PriorityCollectionNonBlocking for async operations
- **Producer-Consumer**: PriorityCollectionBlocking with blocking semantics
- **Double Buffering**: DoubleBufferGated for cross-thread data exchange

## Thread Safety Summary

| Class | Thread-Safe | Notes |
|-------|------------|-------|
| `IPriorityCollection<T>` implementations | ❌ No | Single-threaded only |
| `PriorityCollectionNonBlocking<T>` | ✅ Yes | Lock-based, non-blocking |
| `PriorityCollectionBlocking<T>` | ✅ Yes | Blocks when empty/full |
| `DoubleBuffer<T>` | ❌ No | Single-threaded only |
| `DoubleBufferGated<T>` | ⚠️ Limited | One master + one slave only |

## License

See the parent repository's LICENSE file for details.

## Credits

- **Heap Implementation**: Based on NGenerics (http://www.codeplex.com/NGenerics)
- **Command Pattern**: Inspired by Jason Olson's 2008 blog post on avoiding inheritance dependencies

## Related Projects

- **Graph**: Parent directory containing graph algorithm implementations using these collections
- **Dungeons**: Procedural dungeon generation
- **MazeSearch**: Maze solving algorithms
- **WaveFunctionCollapse**: Procedural generation using WFC algorithm
