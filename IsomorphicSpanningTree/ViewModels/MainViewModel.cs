using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using IsomorphicSpanningTree.Algos;
using IsomorphicSpanningTree.Models;

namespace IsomorphicSpanningTree.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private int _vertexCount;
        private string _resultMessage = string.Empty;
        private string _resultTree = string.Empty;

        // Коллекции для ввода рёбер (с валидацией)
        private ObservableCollection<EdgeInput> _edgesJ = new();
        private ObservableCollection<EdgeInput> _edgesT = new();

        // Коллекции для визуализации (только валидные уникальные рёбра)
        private ObservableCollection<(int U, int V)> _graphJEdges = new();
        private ObservableCollection<(int U, int V)> _treeTEdges = new();
        private ObservableCollection<(int U, int V)> _resultEdges = new();

        // Команды
        public ICommand FindCommand { get; }
        public ICommand AddEdgeJCommand { get; }
        public ICommand AddEdgeTCommand { get; }
        public ICommand RemoveLastEdgeJCommand { get; }
        public ICommand RemoveLastEdgeTCommand { get; }

        public MainViewModel()
        {
            // Инициализация команд
            FindCommand = new RelayCommand(FindIsomorphicTree, CanFind);
            AddEdgeJCommand = new RelayCommand(_ => EdgesJ.Add(new EdgeInput()));
            AddEdgeTCommand = new RelayCommand(_ => EdgesT.Add(new EdgeInput()));
            RemoveLastEdgeJCommand = new RelayCommand(_ =>
            {
                if (EdgesJ.Count > 1) EdgesJ.RemoveAt(EdgesJ.Count - 1);
            }, _ => EdgesJ.Count > 1);
            RemoveLastEdgeTCommand = new RelayCommand(_ =>
            {
                if (EdgesT.Count > 1) EdgesT.RemoveAt(EdgesT.Count - 1);
            }, _ => EdgesT.Count > 1);

            // Подписка на изменения коллекций ввода для обновления визуализации
            EdgesJ.CollectionChanged += OnEdgesJCollectionChanged;
            EdgesT.CollectionChanged += OnEdgesTCollectionChanged;

            // Добавляем по одной пустой строке для удобства
            EdgesJ.Add(new EdgeInput());
            EdgesT.Add(new EdgeInput());
        }

        // ------ Свойства ------

        public int VertexCount
        {
            get => _vertexCount;
            set
            {
                if (SetField(ref _vertexCount, value))
                {
                    // При изменении числа вершин сбрасываем все введённые данные
                    EdgesJ.Clear();
                    EdgesT.Clear();
                    EdgesJ.Add(new EdgeInput());
                    EdgesT.Add(new EdgeInput());
                    GraphJEdges.Clear();
                    TreeTEdges.Clear();
                    ResultEdges.Clear();
                    ResultMessage = string.Empty;
                    ResultTree = string.Empty;
                }
            }
        }

        public ObservableCollection<EdgeInput> EdgesJ
        {
            get => _edgesJ;
            set => SetField(ref _edgesJ, value);
        }

        public ObservableCollection<EdgeInput> EdgesT
        {
            get => _edgesT;
            set => SetField(ref _edgesT, value);
        }

        public ObservableCollection<(int U, int V)> GraphJEdges
        {
            get => _graphJEdges;
            set => SetField(ref _graphJEdges, value);
        }

        public ObservableCollection<(int U, int V)> TreeTEdges
        {
            get => _treeTEdges;
            set => SetField(ref _treeTEdges, value);
        }

        public ObservableCollection<(int U, int V)> ResultEdges
        {
            get => _resultEdges;
            set => SetField(ref _resultEdges, value);
        }

        public string ResultMessage
        {
            get => _resultMessage;
            set => SetField(ref _resultMessage, value);
        }

        public string ResultTree
        {
            get => _resultTree;
            set => SetField(ref _resultTree, value);
        }

        // ------ Валидация команды поиска ------

        private bool CanFind(object? parameter)
        {
            return VertexCount > 0 &&
                   EdgesT.Count(e => e.IsValid) == VertexCount - 1 &&
                   EdgesJ.Count(e => e.IsValid) >= VertexCount - 1;
        }
        
        private static void EnsureIsTree(Graph graph, int vertexCount)
        {
            if (graph.VertexCount != vertexCount)
                throw new ArgumentException("Граф должен содержать все вершины.");
    
            var edgeCount = 0;
            for (var i = 0; i < vertexCount; i++)
                edgeCount += graph[i].Count;
            edgeCount /= 2; // так как каждое ребро учтено дважды

            if (edgeCount != vertexCount - 1)
                throw new ArgumentException($"Дерево должно содержать ровно {vertexCount - 1} ребро.");
            var visited = new bool[vertexCount];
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

            if (visitedCount != vertexCount)
                throw new ArgumentException("Дерево должно быть связным.");
        }

        // ------ Основная логика поиска ------

        private void FindIsomorphicTree(object? parameter)
        {
            // Обновляем визуализацию входных данных (на всякий случай)
            UpdateGraphJEdges();
            UpdateTreeTEdges();

            try
            {
                // Строим графы из валидных рёбер
                var graphJ = BuildGraphFromEdges(EdgesJ.Where(e => e.IsValid));
                var treeT = BuildGraphFromEdges(EdgesT.Where(e => e.IsValid));
                
                EnsureIsTree(treeT, VertexCount);
                var finder = new IsomorphicSpanningTreeFinder(graphJ, treeT);
                var result = finder.FindIsomorphicSpanningTree();

                if (result != null)
                {
                    ResultMessage = "✅ Найдено изоморфное остовное дерево:";
                    ResultTree = GraphToString(result);
                    // Обновляем визуализацию результата
                    ResultEdges = new ObservableCollection<(int, int)>(ExtractEdges(result));

                }
                else
                {
                    ResultMessage = "❌ Изоморфное остовное дерево не найдено.";
                    ResultTree = string.Empty;
                    ResultEdges.Clear();
                }
            }
            catch (ArgumentException ex)
            {
                ResultMessage = $"Ошибка в данных: {ex.Message}";
                ResultTree = string.Empty;
                ResultEdges.Clear();
            }
            catch (Exception ex)
            {
                ResultMessage = $"⚠️ Ошибка: {ex.Message}";
                ResultTree = string.Empty;
                ResultEdges.Clear();
            }
        }

        // ------ Вспомогательные методы для работы с графами ------

        private Graph BuildGraphFromEdges(IEnumerable<EdgeInput> edges)
        {
            var graph = new Graph(VertexCount);
            foreach (var edge in edges)
                graph.AddEdge(edge.U, edge.V);
            return graph;
        }

        private string GraphToString(Graph g)
        {
            var sb = new System.Text.StringBuilder();
            for (var i = 0; i < g.VertexCount; i++)
            {
                sb.Append($"{i}: ");
                sb.AppendLine(string.Join(" ", g[i]));
            }
            return sb.ToString();
        }

        private IEnumerable<(int, int)> ExtractEdges(Graph g)
        {
            var edges = new HashSet<(int, int)>();
            for (var u = 0; u < g.VertexCount; u++)
                foreach (var v in g[u])
                    if (u < v) edges.Add((u, v));
            return edges;
        }

        // ------ Обновление визуализации ------

        private void UpdateGraphJEdges()
        {
            var edges = EdgesJ
                .Where(e => e.IsValid)
                .Select(e => (U: e.U, V: e.V))
                .Distinct()
                .ToList();
    
            GraphJEdges = new ObservableCollection<(int, int)>(edges);
        }

        private void UpdateTreeTEdges()
        {
            var edges = EdgesT
                .Where(e => e.IsValid)
                .Select(e => (U: e.U, V: e.V))
                .Distinct()
                .ToList();
    
            TreeTEdges = new ObservableCollection<(int, int)>(edges);
        }

        // ------ Обработка изменений в коллекциях ввода ------

        private void OnEdgesJCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            // Подписка/отписка на изменения свойств каждого EdgeInput
            if (e.NewItems != null)
                foreach (EdgeInput item in e.NewItems)
                    item.PropertyChanged += OnEdgeInputPropertyChanged;
            if (e.OldItems != null)
                foreach (EdgeInput item in e.OldItems)
                    item.PropertyChanged -= OnEdgeInputPropertyChanged;

            UpdateGraphJEdges();
            // Команда может стать доступной/недоступной
            CommandManager.InvalidateRequerySuggested();
        }

        private void OnEdgesTCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems != null)
                foreach (EdgeInput item in e.NewItems)
                    item.PropertyChanged += OnEdgeInputPropertyChanged;
            if (e.OldItems != null)
                foreach (EdgeInput item in e.OldItems)
                    item.PropertyChanged -= OnEdgeInputPropertyChanged;

            UpdateTreeTEdges();
            CommandManager.InvalidateRequerySuggested();
        }

        private void OnEdgeInputPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(EdgeInput.IsValid) ||
                e.PropertyName == nameof(EdgeInput.U) ||
                e.PropertyName == nameof(EdgeInput.V))
            {
                // При изменении валидности или координат обновляем соответствующую визуализацию
                // Можно определить, к какой коллекции относится отправитель, но проще обновить обе (недорого)
                UpdateGraphJEdges();
                UpdateTreeTEdges();
                CommandManager.InvalidateRequerySuggested();
            }
        }

        // ------ INotifyPropertyChanged ------

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}