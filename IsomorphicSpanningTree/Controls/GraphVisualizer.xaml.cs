using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace IsomorphicSpanningTree.Controls
{
    public partial class GraphVisualizer : UserControl
    {
        // Зависимостное свойство для списка рёбер
        public static readonly DependencyProperty EdgesProperty =
            DependencyProperty.Register(
                nameof(Edges),
                typeof(IEnumerable<(int U, int V)>),
                typeof(GraphVisualizer),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender, OnGraphChanged));

        public IEnumerable<(int U, int V)> Edges
        {
            get => (IEnumerable<(int U, int V)>)GetValue(EdgesProperty);
            set => SetValue(EdgesProperty, value);
        }

        // Зависимостное свойство для количества вершин
        public static readonly DependencyProperty VertexCountProperty =
            DependencyProperty.Register(
                nameof(VertexCount),
                typeof(int),
                typeof(GraphVisualizer),
                new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.AffectsRender, OnGraphChanged));

        public int VertexCount
        {
            get => (int)GetValue(VertexCountProperty);
            set => SetValue(VertexCountProperty, value);
        }

        public GraphVisualizer()
        {
            InitializeComponent();
        }

        private static void OnGraphChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((GraphVisualizer)d).DrawGraph();
        }

        private void DrawGraph()
        {
            MainCanvas.Children.Clear();
            if (VertexCount <= 0 || Edges == null) return;

            // Получаем актуальные размеры канваса
            var width = MainCanvas.ActualWidth;
            var height = MainCanvas.ActualHeight;
            if (width <= 0 || height <= 0) return; // ещё не отрисовано

            var center = new Point(width / 2, height / 2);
            var radius = Math.Min(width, height) * 0.4;

            // Вычисляем позиции вершин по кругу (начинаем с верхней точки)
            var positions = new Point[VertexCount];
            for (var i = 0; i < VertexCount; i++)
            {
                var angle = 2 * Math.PI * i / VertexCount - Math.PI / 2;
                positions[i] = new Point(
                    center.X + radius * Math.Cos(angle),
                    center.Y + radius * Math.Sin(angle));
            }

            // Рисуем рёбра (серые линии)
            foreach (var (u, v) in Edges)
            {
                if (u >= 0 && u < VertexCount && v >= 0 && v < VertexCount)
                {
                    var line = new Line
                    {
                        X1 = positions[u].X,
                        Y1 = positions[u].Y,
                        X2 = positions[v].X,
                        Y2 = positions[v].Y,
                        Stroke = Brushes.Gray,
                        StrokeThickness = 1.5
                    };
                    MainCanvas.Children.Add(line);
                }
            }

            // Рисуем вершины (кружки с номером)
            for (var i = 0; i < VertexCount; i++)
            {
                // Кружок
                var ellipse = new Ellipse
                {
                    Width = 24,
                    Height = 24,
                    Fill = Brushes.LightBlue,
                    Stroke = Brushes.Black,
                    StrokeThickness = 1
                };
                Canvas.SetLeft(ellipse, positions[i].X - 12);
                Canvas.SetTop(ellipse, positions[i].Y - 12);
                MainCanvas.Children.Add(ellipse);

                // Текст (номер вершины)
                var text = new TextBlock
                {
                    Text = i.ToString(),
                    Foreground = Brushes.Black,
                    FontSize = 11,
                    FontWeight = FontWeights.Bold,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };
                Canvas.SetLeft(text, positions[i].X - 6);
                Canvas.SetTop(text, positions[i].Y - 9);
                MainCanvas.Children.Add(text);
            }
        }

        // Перерисовываем при изменении размеров
        protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
        {
            base.OnRenderSizeChanged(sizeInfo);
            DrawGraph();
        }
    }
}