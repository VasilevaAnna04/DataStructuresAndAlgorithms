using System;
using System.Collections.Generic;
using System.Linq;

namespace DataStructuresAndAlgorithms
{
    public enum VertexColor
    {
        White,
        Gray,
        Black
    }

    public class Vertex
    {
        private static int _idCounter = 0;
        private readonly int _id;
        private readonly List<Edge> _edges;

        public string Label { get; }
        public double Distance { get; set; }
        public VertexColor Color { get; set; }
        public Vertex PreviousVertex { get; set; }
        public bool Visited { get; set; }
        public int ColorIndex { get; set; }

        public Vertex(string label)
        {
            Label = label;
            _id = ++_idCounter;
            _edges = new List<Edge>();
            Distance = double.MaxValue;
            Color = VertexColor.White;
            ColorIndex = 0;
            PreviousVertex = null;
            Visited = false;
        }

        public int GetID() => _id;
        public List<Edge> GetEdges() => _edges;

        public bool AddEdge(Edge edge)
        {
            if (edge.BeginPoint != this)
                return false;

            if (_edges.Any(e => e.EndPoint.Equals(edge.EndPoint)))
                return false;

            _edges.Add(edge);
            return true;
        }

        public override string ToString() => $"{Label} ID={_id}";
    }

    public class Edge
    {
        public Vertex BeginPoint { get; }
        public Vertex EndPoint { get; }
        public double Distance { get; }

        public Edge(Vertex begin, Vertex end, double distance)
        {
            BeginPoint = begin;
            EndPoint = end;
            Distance = distance;
        }

        public override string ToString() => $"{{{BeginPoint.Label} -> {EndPoint.Label} D={Distance}}}";
    }

    public class Graph
    {
        public List<Vertex> AllVertices { get; }
        public List<Edge> AllEdges { get; }

        public Graph()
        {
            AllVertices = new List<Vertex>();
            AllEdges = new List<Edge>();
        }

        public bool AddEdge(Vertex v1, Vertex v2, double distance)
        {
            if (!AllVertices.Contains(v1) || !AllVertices.Contains(v2))
                return false;

            if (v1.GetEdges().Any(e => e.EndPoint.GetID() == v2.GetID()))
                return false;

            Edge edge = new Edge(v1, v2, distance);
            v1.GetEdges().Add(edge);
            AllEdges.Add(edge);
            return true;
        }

        public Dictionary<Vertex, int> ColorGraph()
        {
            Dictionary<Vertex, int> vertexColors = new Dictionary<Vertex, int>();

            foreach (Vertex vertex in AllVertices)
            {
                List<int> availableColors = new List<int>();
                List<Vertex> neighbors = vertex.GetEdges().Select(edge => edge.EndPoint).ToList();
                neighbors.Add(vertex);

                foreach (Vertex neighbor in neighbors)
                {
                    if (vertexColors.ContainsKey(neighbor))
                    {
                        int neighborColor = vertexColors[neighbor];
                        if (!availableColors.Contains(neighborColor))
                        {
                            availableColors.Add(neighborColor);
                        }
                    }
                }

                int newColor = availableColors.Count == 0
                    ? vertexColors.Count
                    : Enumerable.Range(0, vertexColors.Count + 1).Except(availableColors).First();

                vertexColors[vertex] = newColor;
                vertex.ColorIndex = newColor;
            }

            return vertexColors;
        }

        public void BreadthFirstSearch(Vertex start)
        {
            foreach (Vertex vertex in AllVertices)
            {
                vertex.Distance = double.MaxValue;
                vertex.PreviousVertex = null;
                vertex.Color = VertexColor.White;
            }

            start.Color = VertexColor.Gray;
            start.Distance = 0;

            Queue<Vertex> queue = new Queue<Vertex>();
            queue.Enqueue(start);

            while (queue.Count > 0)
            {
                Vertex current = queue.Dequeue();

                foreach (Edge edge in current.GetEdges())
                {
                    Vertex neighbor = edge.EndPoint;

                    if (neighbor.Color == VertexColor.White)
                    {
                        neighbor.Color = VertexColor.Gray;
                        neighbor.Distance = current.Distance + edge.Distance;
                        neighbor.PreviousVertex = current;
                        queue.Enqueue(neighbor);
                    }
                }

                current.Color = VertexColor.Black;
            }
        }

        public void DepthFirstSearch(Vertex start)
        {
            foreach (Vertex vertex in AllVertices)
            {
                vertex.Color = VertexColor.White;
                vertex.PreviousVertex = null;
            }

            DFSVisit(start);
        }

        private void DFSVisit(Vertex current)
        {
            current.Color = VertexColor.Gray;

            foreach (Edge edge in current.GetEdges())
            {
                Vertex next = edge.EndPoint;

                if (next.Color == VertexColor.White)
                {
                    next.PreviousVertex = current;
                    DFSVisit(next);
                }
            }

            current.Color = VertexColor.Black;
        }

        public void Dijkstra(Vertex start)
        {
            foreach (Vertex vertex in AllVertices)
            {
                vertex.Distance = double.MaxValue;
                vertex.PreviousVertex = null;
            }

            start.Distance = 0;
            HashSet<Vertex> visited = new HashSet<Vertex>();
            HashSet<Vertex> allVerticesSet = new HashSet<Vertex>(AllVertices);

            while (visited.Count != allVerticesSet.Count)
            {
                Vertex current = null;

                foreach (Vertex vertex in allVerticesSet.Except(visited))
                {
                    if (current == null || vertex.Distance < current.Distance)
                        current = vertex;
                }

                if (current == null) break;

                visited.Add(current);

                foreach (Edge edge in current.GetEdges())
                {
                    Vertex neighbor = edge.EndPoint;

                    if (visited.Contains(neighbor))
                        continue;

                    double newDistance = current.Distance + edge.Distance;

                    if (newDistance < neighbor.Distance)
                    {
                        neighbor.Distance = newDistance;
                        neighbor.PreviousVertex = current;
                    }
                }
            }
        }

        public int CountConnectedComponents()
        {
            int componentsCount = 0;
            List<Vertex> visited = new List<Vertex>();

            foreach (Vertex vertex in AllVertices)
            {
                if (!visited.Contains(vertex))
                {
                    BreadthFirstSearch(vertex);

                    foreach (Vertex v in AllVertices)
                    {
                        if (v.Color == VertexColor.Black && !visited.Contains(v))
                        {
                            visited.Add(v);
                        }
                    }

                    componentsCount++;
                }
            }

            return componentsCount;
        }

        public List<Vertex> GetPath(Vertex start, Vertex end)
        {
            List<Vertex> path = new List<Vertex>();

            if (end.Distance == double.MaxValue)
                return path;

            if (end == start)
            {
                path.Add(start);
                return path;
            }

            Vertex current = end;
            path.Add(current);

            while (current != null)
            {
                if (current == start)
                    return path.Reverse<Vertex>().ToList();

                current = current.PreviousVertex;
                if (current != null)
                    path.Add(current);
            }

            return new List<Vertex>();
        }
    }
}