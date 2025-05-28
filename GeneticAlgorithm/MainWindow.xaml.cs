using CirclePackingGA;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace GeneticAlgorithm
{
    public partial class MainWindow : Window
    {
        readonly MainWindowViewModel vm;
        const double minRadius = 1, maxRadius = 500;
        const int minPop = 2, maxPop = 1000;
        const int minGen = 1, maxGen = 10000;
        const int minWidth = 100, maxWidth = 10000;
        const int minHeight = 100, maxHeight = 20000;

        CirclePackingGA.GeneticAlgorithm ga = new();
        CancellationTokenSource? _gaCts;

        readonly Popup overlayPopup = new();
        readonly TextBlock overlayText = new()
        {
            Background = Brushes.Black,
            Foreground = Brushes.Yellow,
            FontSize = 14,
            Padding = new Thickness(4)
        };

        public MainWindow()
        {
            InitializeComponent();
            vm = new();
            DataContext = vm; // 바인딩을 위해 DataContext 설정
            ApplyToGeneticAlgorithm(vm.Radius, vm.PopSize, vm.MaxGen, vm.RectWidth, vm.RectHeight, vm.WhatCase);
            ClearCanvas();

            // 콘솔 출력을 ConsoleBox로 리다이렉트
            Console.SetOut(new WpfTextBoxWriter(ConsoleBox));

            // 오버레이 팝업 초기화
            overlayPopup.Child = overlayText;
            overlayPopup.Placement = PlacementMode.RelativePoint;
            overlayPopup.PlacementTarget = MyCanvas; // 반드시 지정
            overlayPopup.StaysOpen = false;
        }

        void Apply_Click(object sender, RoutedEventArgs e)
        {
            // Example min/max values

            if (!double.TryParse(RadiusBox.Text, out double radius) || radius < minRadius || radius > maxRadius)
            {
                MessageBox.Show($"Radius must be between {minRadius} and {maxRadius}");
                return;
            }
            if (!int.TryParse(PopulationSizeBox.Text, out int popSize) || popSize < minPop || popSize > maxPop)
            {
                MessageBox.Show($"Population Size must be between {minPop} and {maxPop}");
                return;
            }
            if (!int.TryParse(MaxGenerationsBox.Text, out int maxGenVal) || maxGenVal < minGen || maxGenVal > maxGen)
            {
                MessageBox.Show($"Max Generations must be between {minGen} and {maxGen}");
                return;
            }
            if (!int.TryParse(RectWidthBox.Text, out int rectWidth) || rectWidth < minWidth || rectWidth > maxWidth)
            {
                MessageBox.Show($"Rect Width must be between {minWidth} and {maxWidth}");
                return;
            }
            if (!int.TryParse(RectHeightBox.Text, out int rectHeight) || rectHeight < minHeight || rectHeight > maxHeight)
            {
                MessageBox.Show($"Rect Height must be between {minHeight} and {maxHeight}");
                return;
            }
            if (((ComboBoxItem)WhatCaseBox.SelectedItem).Content?.ToString() is not string whatCase || string.IsNullOrWhiteSpace(whatCase))
            {
                return;
            }

            // 실제 GA 인스턴스에 값 적용
            ApplyToGeneticAlgorithm(radius, popSize, maxGenVal, rectWidth, rectHeight, whatCase);
        }

        void ApplyToGeneticAlgorithm(double radius, int popSize, int maxGen, int rectWidth, int rectHeight, string whatCase)
        {
            ga = new()
            {
                Radius = radius,
                PopulationSize = popSize,
                MaxGenerations = maxGen,
                RectWidth = rectWidth,
                RectHeight = rectHeight,
                WhatCase = whatCase
            };
        }

        void ClearCanvas()
        {
            MyCanvas.Width = ga.RectWidth * vm.Scale;
            MyCanvas.Height = ga.RectHeight * vm.Scale;
            MyCanvas.Children.Clear();
            var outline = new Rectangle
            {
                Width = MyCanvas.Width,
                Height = MyCanvas.Height,
                Stroke = Brushes.Black,
                StrokeThickness = 2,
                Fill = Brushes.Transparent
            };
            Canvas.SetLeft(outline, 0);
            Canvas.SetTop(outline, 0);
            MyCanvas.Children.Add(outline);
        }

        void BtnClearCanvas_Click(object sender, RoutedEventArgs e)
        {
            ClearCanvas();
        }

        void BtnClearConsole_Click(object sender, RoutedEventArgs e)
        {
            ConsoleBox.Clear();
        }

        async void BtnCircle_Click(object sender, RoutedEventArgs e)
        {
            AllBtnAndTextBox_IsEnabled(false); // 버튼 비활성화
            ClearCanvas();
            Console.WriteLine("[유전 알고리즘 Circle Packing 시작]");

            _gaCts = new CancellationTokenSource();
            var token = _gaCts.Token;

            try
            {
                await Task.Run(() =>
                {
                    ga.Run((circles) =>
                    {
                        token.ThrowIfCancellationRequested();

                        Dispatcher.Invoke(() =>
                        {
                            DrawCirclesOnCanvas(circles);
                        });
                        Thread.Sleep(50);
                    }, token);
                }, token);
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("[유전 알고리즘 Circle Packing 중단됨]");
            }
            finally
            {
                _gaCts = null;
                AllBtnAndTextBox_IsEnabled(true); // 버튼 다시 활성화
            }

            Console.WriteLine("[유전 알고리즘 Circle Packing 종료]");
        }

        // 캔버스에 원 그리기
        void DrawCirclesOnCanvas(List<Circle> circles)
        {
            MyCanvas.Children.Clear();
            var outline = new Rectangle
            {
                Width = MyCanvas.Width,
                Height = MyCanvas.Height,
                Stroke = Brushes.Black,
                StrokeThickness = 2,
                Fill = Brushes.Transparent
            };
            Canvas.SetLeft(outline, 0);
            Canvas.SetTop(outline, 0);
            MyCanvas.Children.Add(outline);

            foreach (var c in circles)
            {
                var ellipse = new Ellipse
                {
                    Width = c.Radius * 2 * vm.Scale,
                    Height = c.Radius * 2 * vm.Scale,
                    Stroke = Brushes.DarkBlue,
                    StrokeThickness = 1,
                    Fill = Brushes.LightSkyBlue,
                    Tag = c
                };
                Canvas.SetLeft(ellipse, (c.X - c.Radius) * vm.Scale);
                Canvas.SetTop(ellipse, (c.Y - c.Radius) * vm.Scale);
                ellipse.MouseLeftButtonDown += Ellipse_MouseLeftButtonDown;
                MyCanvas.Children.Add(ellipse);
            }
        }

        // 오버레이 표시 이벤트 핸들러
        void Ellipse_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is Ellipse ellipse && ellipse.Tag is Circle c)
            {
                // 마우스 위치(캔버스 기준)
                var pos = e.GetPosition(MyCanvas);
                overlayText.Text = $"X: {c.X:F2}\nY: {c.Y:F2}";

                // PlacementRectangle을 마우스 위치로 지정
                overlayPopup.PlacementRectangle = new Rect(pos.X + 10, pos.Y + 10, 0, 0);
                overlayPopup.HorizontalOffset = 0;
                overlayPopup.VerticalOffset = 0;
                overlayPopup.IsOpen = true;

                // 이벤트 버블링 방지 (팝업이 바로 닫히지 않게)
                e.Handled = true;
            }
        }

        // 팝업 닫기(캔버스 클릭 시)
        void MyCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            overlayPopup.IsOpen = false;
        }

        void BtnStop_Click(object sender, RoutedEventArgs e)
        {
            _gaCts?.Cancel();
        }

        void AllBtnAndTextBox_IsEnabled(bool isEnabled)
        {
            ScaleBox.IsEnabled = isEnabled;
            RadiusBox.IsEnabled = isEnabled;
            PopulationSizeBox.IsEnabled = isEnabled;
            MaxGenerationsBox.IsEnabled = isEnabled;
            RectWidthBox.IsEnabled = isEnabled;
            RectHeightBox.IsEnabled = isEnabled;
            WhatCaseBox.IsEnabled = isEnabled;
            BtnApply.IsEnabled = isEnabled;
            BtnClearCanvas.IsEnabled = isEnabled;
            BtnClearConsole.IsEnabled = isEnabled;
            BtnCircle.IsEnabled = isEnabled;
            BtnStop.IsEnabled = !isEnabled;
        }
    }
}
