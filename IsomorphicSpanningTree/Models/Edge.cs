namespace IsomorphicSpanningTree.Models
{
    /// <summary>
    /// Неизменяемое представление ребра графа.
    /// Гарантирует, что меньшая вершина хранится в свойстве U.
    /// </summary>
    public readonly struct Edge : IEquatable<Edge>
    {
        public int U { get; }
        public int V { get; }

        public Edge(int u, int v)
        {
            if (u < v)
            {
                U = u;
                V = v;
            }
            else
            {
                U = v;
                V = u;
            }
        }

        public bool Equals(Edge other) => U == other.U && V == other.V;
        public override bool Equals(object? obj) => obj is Edge other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(U, V);
        public override string ToString() => $"({U}, {V})";
    }
}