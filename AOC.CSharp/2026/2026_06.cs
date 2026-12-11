namespace AOC.CSharp;

public static class AOC2026_06
{
    public static long Solve1(string[] lines)
    {
        HashSet<int> distinctNums = new();
        Dictionary<int, HashSet<int>> connections = new();

        foreach (string line in lines)
        {
            string[] splits = line.Split("-");
            string[] subsplits = splits[1].Split(",");

            int num1 = int.Parse(splits[0]);
            int[] nums2 = subsplits.Select(x => int.Parse(x)).ToArray();

            distinctNums.Add(num1);
            foreach (int num2 in nums2)
            {
                distinctNums.Add(num2);
                if (!connections.TryGetValue(num1, out var num1Set))
                {
                    num1Set = new HashSet<int>();
                    connections.Add(num1, num1Set);
                }

                num1Set.Add(num2);

                if (!connections.TryGetValue(num2, out var num2Set))
                {
                    num2Set = new HashSet<int>();
                    connections.Add(num2, num2Set);
                }

                num2Set.Add(num1);
            }
        }

        Dictionary<int, Node> nodes = new();

        foreach (int n in distinctNums)
        {
            var connected = connections[n];
            NodeType type = connected.Count switch
            {
                2 => NodeType.Corner,
                3 => NodeType.Edge,
                4 => NodeType.Inner,
                _ => throw new NotSupportedException(),
            };

            nodes.Add(n, new Node(n, type));
        }

        Dictionary<Node, List<Node>> finalConnections = new();
        foreach (var kvp in connections)
        {
            List<Node> connectedNodes = kvp.Value.Select(x => nodes[x]).ToList();
            finalConnections.Add(nodes[kvp.Key], connectedNodes);
        }

        int length = Convert.ToInt32(Math.Sqrt(distinctNums.Count));

        NodeCollection nc = new(finalConnections);

        Node[,] grid = new Node[length, length];

        // Build the border of the square
        Node curr = nc.FindNextCorner();
        nc.MarkUsed(curr);
        Location loc = new(0, 0);
        grid[loc.Row, loc.Col] = curr;
        Direction dir = Direction.Right;

        for (int i = 0; i < 4; i++)
        {
            for (int j = 1; j < length - 1; j++)
            {
                var edge = nc.FindEdge(curr);
                nc.MarkUsed(edge);
                loc = loc.Move(dir);
                grid[loc.Row, loc.Col] = edge;
                curr = edge;
            }

            loc = loc.Move(dir);
            curr = nc.FindCorner(curr);
            if (curr != null)
            {
                nc.MarkUsed(curr);
                grid[loc.Row, loc.Col] = curr;
            }

            dir = dir.TurnRight();
        }

        // Border is built. Now start working through internals
        curr = grid[loc.Row, loc.Col];
        Node startCorner = curr;
        loc = loc.Move(dir);
        curr = grid[loc.Row, loc.Col];

        int maxTop = 0;
        int maxRight = length - 1;
        int maxBottom = length - 1;
        int maxLeft = 0;

        int answer = 0;
        bool lap1Done = false;
        while (true)
        {
            if (nc.IsEmpty)
            {
                // All nodes mapped. Return the center
                answer = grid[length / 2, length / 2].Value;
                break;
            }

            if (dir == Direction.Right && loc.Col == maxRight)
            {
                dir = dir.TurnRight();
                maxTop++;
            }
            else if (dir == Direction.Down && loc.Row == maxBottom)
            {
                dir = dir.TurnRight();
                maxRight--;
            }
            else if (dir == Direction.Left && loc.Col == maxLeft)
            {
                dir = dir.TurnRight();
                maxBottom--;
            }
            else if (dir == Direction.Up && loc.Row == maxTop)
            {
                dir = dir.TurnRight();
                maxLeft++;
            }
            else
            {
                Node connected = nc.FindOnlyRemainingConnected(curr);
                if (connected != null)
                {
                    Direction fillDir = dir.TurnRight();
                    Location fillLoc = loc.Move(fillDir);
                    grid[fillLoc.Row, fillLoc.Col] = connected;
                    nc.MarkUsed(connected);
                }

                loc = loc.Move(dir);
                curr = grid[loc.Row, loc.Col];
            }
        }

        for (int i = 0; i < grid.GetLength(0); i++)
        {
            for (int j = 0; j < grid.GetLength(1); j++)
            {
                var cell = grid[i, j];
                if (cell.Value == 1)
                {
                    Console.WriteLine("1: {0},{1}", i, j);
                }
                if (cell.Value == 2)
                {
                    Console.WriteLine("2: {0},{1}", i, j);
                }
                if (cell.Value == 3)
                {
                    Console.WriteLine("3: {0},{1}", i, j);
                }
            }
        }

        return answer;
    }

    public static long Solve2(string[] lines)
    {
        return -1;
    }

    private record Node(int Value, NodeType Type);

    private enum NodeType
    {
        Corner,
        Edge,
        Inner,
    }

    private record Location(int Row, int Col)
    {
        public Location Move(Direction dir)
        {
            return new Location(Row + dir.Row, Col + dir.Col);
        }
    }

    private record Direction(int Row, int Col)
    {
        public static Direction Right => new(0, 1);
        public static Direction Down => new(1, 0);
        public static Direction Left => new(0, -1);
        public static Direction Up => new(-1, 0);

        public Direction TurnRight()
        {
            return this switch
            {
                (0, 1) => Down,
                (1, 0) => Left,
                (0, -1) => Up,
                (-1, 0) => Right,
                _ => throw new InvalidOperationException(),
            };
        }
    }

    private class NodeCollection
    {
        private readonly HashSet<Node> _remaining;
        private readonly Dictionary<Node, List<Node>> _connections;

        public NodeCollection(Dictionary<Node, List<Node>> connections)
        {
            _connections = connections.ToDictionary();
            _remaining = connections.Select(x => x.Key).ToHashSet();
        }

        public bool IsEmpty => _remaining.Count == 0;

        public Node FindOnlyRemainingConnected(Node node)
        {
            return _connections[node].SingleOrDefault(x => _remaining.Contains(x));
        }

        public Node FindNextCorner()
        {
            return _remaining.First(x => x.Type == NodeType.Corner);
        }

        public Node FindCorner(Node node)
        {
            return _connections[node]
                .FirstOrDefault(x => x.Type == NodeType.Corner && _remaining.Contains(x));
        }

        public Node FindEdge(Node node)
        {
            return _connections[node].First(x => x.Type == NodeType.Edge && _remaining.Contains(x));
        }

        public void MarkUsed(Node node)
        {
            _remaining.Remove(node);
        }
    }
}
