using IsomorphicSpanningTree.Models;

namespace IsomorphicSpanningTree.Algos
{
    /// <summary>
    /// Преобразует дерево в каноническую строку (код), инвариантную относительно изоморфизма.
    /// </summary>
    public static class TreeNormalizer
    {
        /// <summary>Возвращает каноническую строку для дерева (начиная с корня 0).</summary>
        public static string Normalize(Graph tree)
        {
            if (tree.VertexCount == 0) return "()";
            return NormalizeRecursive(tree, 0, -1);
        }

        private static string NormalizeRecursive(Graph tree, int current, int parent)
        {
            var childLabels = new List<string>();
            foreach (var neighbor in tree[current])
            {
                if (neighbor != parent)
                {
                    childLabels.Add(NormalizeRecursive(tree, neighbor, current));
                }
            }
            childLabels.Sort(StringComparer.Ordinal);
            return "(" + string.Concat(childLabels) + ")";
        }
    }
}