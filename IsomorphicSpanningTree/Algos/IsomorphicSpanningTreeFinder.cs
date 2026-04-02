using System.Numerics;
using IsomorphicSpanningTree.Models;

namespace IsomorphicSpanningTree.Algos
{
    /// <summary>
    /// Выполняет поиск остовного дерева графа, изоморфного заданному дереву-образцу.
    /// </summary>
    public class IsomorphicSpanningTreeFinder
    {
        private readonly List<Edge> _edges;          // все уникальные рёбра графа
        private readonly int _vertexCount;
        private readonly string _targetTreeCode;     // код образца

        /// <param name="graph">Исходный граф (может содержать повторяющиеся рёбра).</param>
        /// <param name="targetTree">Дерево-образец (должно быть деревом).</param>
        public IsomorphicSpanningTreeFinder(Graph graph, Graph targetTree)
        {
            _vertexCount = graph.VertexCount;
            if (_vertexCount != targetTree.VertexCount)
                throw new ArgumentException("Граф и дерево должны иметь одинаковое количество вершин.");

            // Собираем уникальные рёбра из графа
            var edgeSet = new HashSet<Edge>();
            for (var u = 0; u < _vertexCount; u++)
            {
                foreach (var v in graph[u])
                {
                    edgeSet.Add(new Edge(u, v));
                }
            }
            _edges = edgeSet.ToList();

            _targetTreeCode = TreeNormalizer.Normalize(targetTree);
        }

        /// <summary>
        /// Запускает параллельный перебор всех подмножеств рёбер размера (n-1).
        /// </summary>
        /// <returns>Первое найденное изоморфное остовное дерево или null.</returns>
        public Graph? FindIsomorphicSpanningTree()
        {
            var m = _edges.Count;
            var requiredEdges = _vertexCount - 1;

            if (m < requiredEdges)
                return null;

            if (m > 20)
                throw new InvalidOperationException("Слишком много рёбер для полного перебора (ограничение: <=20).");

            var totalMasks = 1 << m;
            object lockObj = new();
            Graph? result = null;

            Parallel.For(0, totalMasks,
                new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount },
                (mask, state) =>
                {
                    // Досрочный выход, если решение уже найдено
                    if (result != null)
                    {
                        state.Break();
                        return;
                    }

                    // Проверяем, что выбрано ровно n-1 рёбер
                    if (BitOperations.PopCount((uint)mask) != requiredEdges)
                        return;

                    // Строим граф-кандидат из выбранных рёбер
                    var candidate = new Graph(_vertexCount);
                    for (var i = 0; i < m; i++)
                    {
                        if ((mask & (1 << i)) != 0)
                        {
                            candidate.AddEdge(_edges[i]);
                        }
                    }

                    // Проверка связности (при n-1 рёбрах связность гарантирует отсутствие циклов)
                    if (IsConnected(candidate))
                    {
                        var code = TreeNormalizer.Normalize(candidate);
                        if (code == _targetTreeCode)
                        {
                            lock (lockObj)
                            {
                                if (result == null)
                                {
                                    result = candidate.Clone();
                                    state.Break();
                                }
                            }
                        }
                    }
                });

            return result;
        }

        private bool IsConnected(Graph graph)
        {
            var visited = new bool[_vertexCount];
            var stack = new Stack<int>();
            stack.Push(0);
            visited[0] = true;
            var visitedCount = 1;

            while (stack.Count > 0)
            {
                var u = stack.Pop();
                foreach (var v in graph[u])
                {
                    if (!visited[v])
                    {
                        visited[v] = true;
                        visitedCount++;
                        stack.Push(v);
                    }
                }
            }

            return visitedCount == _vertexCount;
        }
    }
}