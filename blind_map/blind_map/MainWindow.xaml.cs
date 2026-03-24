using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace blind_map
{
    public partial class MainWindow : Window
    {
        List<MapPoint> points = new List<MapPoint>()
        {
            new MapPoint { Name = "Praha", XPercent = 0.40, YPercent = 0.38 },
            new MapPoint { Name = "Brno", XPercent = 0.72, YPercent = 0.67 },
            new MapPoint { Name = "Ostrava", XPercent = 0.85, YPercent = 0.40 }
        };

        MapPoint activePoint;
        int score = 0;
        int round = 0;
        Random rnd = new Random();

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            DrawPoints();
            NextRound();
        }

        private void MapImage_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            DrawPoints();
        }

        void DrawPoints()
        {
            OverlayCanvas.Children.Clear();

            foreach (var point in points)
            {
                double x = MapImage.ActualWidth * point.XPercent;
                double y = MapImage.ActualHeight * point.YPercent;

                Button btn = new Button()
                {
                    Content = "",
                    Width= 20,
                    Height = 20,
                    Tag = point,
                    Background = Brushes.Red,
                };

                btn.Click += Btn_Click;

                Canvas.SetLeft(btn, x);
                Canvas.SetTop(btn, y);

                OverlayCanvas.Children.Add(btn);
            }
        }

        private void Btn_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            MapPoint point = btn.Tag as MapPoint;

            if (point == activePoint)
            {
                score++;
                MessageBox.Show("Správně!");
            }
            else
            {
                MessageBox.Show($"Špatně! Správně bylo: {activePoint.Name}");
            }

            NextRound();
        }

        void NextRound()
        {
            if (round >= points.Count)
            {
                MessageBox.Show($"Konec hry! Skóre: {score}/{points.Count}");
                return;
            }

            activePoint = points[rnd.Next(points.Count)];
            round++;

            ActiveCityText.Text = $"Najdi město: {activePoint.Name} | Skóre: {score}";
        }

        private void MapImage_MouseDown(object sender, MouseButtonEventArgs e)
        {
            var pos = e.GetPosition(MapImage);

            double xPercent = pos.X / MapImage.ActualWidth;
            double yPercent = pos.Y / MapImage.ActualHeight;

            MessageBox.Show($"{xPercent:F4} , {yPercent:F4}");
        }
    }
}