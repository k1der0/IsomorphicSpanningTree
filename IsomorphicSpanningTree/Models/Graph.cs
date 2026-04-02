namespace IsomorphicSpanningTree.Models
{
    /// <summary>
    /// Граф на основе списка смежности.
    /// </summary>
    public class Graph
    {
        private readonly List<List<int>> _adjacencyList;

        public int VertexCount => _adjacencyList.Count;

        public Graph(int vertexCount)
        {
            if (vertexCount <= 0)
                throw new ArgumentException("Vertex count must be positive.", nameof(vertexCount));

            _adjacencyList = new List<List<int>>(vertexCount);
            for (var i = 0; i < vertexCount; i++)
                _adjacencyList.Add(new List<int>());
        }

        /// <summary>Получить список смежных вершин для заданной вершины.</summary>
        public IReadOnlyList<int> this[int vertex] => _adjacencyList[vertex].AsReadOnly();

        /// <summary>Добавить ребро по номерам вершин.</summary>
        public void AddEdge(int u, int v)
        {
            ValidateVertex(u);
            ValidateVertex(v);
            if (u == v) return; // петли не поддерживаем

            _adjacencyList[u].Add(v);
            _adjacencyList[v].Add(u);
        }

        /// <summary>Добавить ребро из структуры Edge.</summary>
        public void AddEdge(Edge edge) => AddEdge(edge.U, edge.V);

        /// <summary>Очистить все списки смежности.</summary>
        public void Clear()
        {
            foreach (var list in _adjacencyList)
                list.Clear();
        }

        /// <summary>Создать глубокую копию графа.</summary>
        public Graph Clone()
        {
            var clone = new Graph(VertexCount);
            for (var i = 0; i < VertexCount; i++)
                clone._adjacencyList[i].AddRange(_adjacencyList[i]);
            return clone;
        }

        private void ValidateVertex(int v)
        {
            if (v < 0 || v >= VertexCount)
                throw new ArgumentOutOfRangeException(nameof(v), $"Vertex {v} is out of range.");
        }
    }
}