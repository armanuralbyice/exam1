class Program
{
    static void Main()
    {
        var graph = new Dictionary<string, List<(string, int)>>();
        Console.Write("Enter the number of location: ");
        int n = int.Parse(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            Console.Write("Enter location Name: ");
            string name = Console.ReadLine();
            graph[name] = new List<(string, int)>();
        }
        
        Console.Write("Enter the number of Road: ");
        int m = int.Parse(Console.ReadLine());
        for (int i = 0; i < m; i++)
        {
            Console.Write("Enter the road: ");
            string[] input = Console.ReadLine()!.Split();
            string u = input[0];
            string v = input[1];
            int distance = int.Parse(input[2]);
            graph[u].Add((v, distance));
            graph[v].Add((u, distance));
        }
        
        Console.Write("Enter Start Location: ");
        string start = Console.ReadLine();
        Console.Write("Enter End Location: ");
        string end = Console.ReadLine();

        if (!graph.ContainsKey(start) || !graph.ContainsKey(end))
        {
            Console.WriteLine("Invalid location");
            return;
        }

        var dist = new Dictionary<string, int>();
        var parnet = new Dictionary<string, string>();
        foreach (var location in graph.Keys)
        {
            dist[location] = int.MaxValue;
        }

        dist[start] = 0;
        var pq = new PriorityQueue<string, int>();
        pq.Enqueue(start, 0);

        while (pq.Count > 0)
        {
            string current = pq.Dequeue();
            foreach (var road in graph[current])
            {
                string next = road.Item1;
                int weight = road.Item2;
                int newDistance = dist[next] + weight;
                if (dist[next] > newDistance)
                {
                    dist[next] = newDistance;
                    parnet[next] = current;
                    pq.Enqueue(next, newDistance);
                }
            }
        }

        List<string> path = new List<string>();
        string node = end;
        path.Add(node);
        while (node != start)
        {
            node = parnet[node];
            path.Add(node);
        }
        path.Reverse();
        Console.WriteLine("Shortest Path: " +
                          string.Join(" -> ", path));

        Console.WriteLine("Total Distance: " +
                          dist[end] + " KM");
    }
}