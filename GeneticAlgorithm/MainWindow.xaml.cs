using CirclePackingGA;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
//using System.Windows.Shapes;

namespace GeneticAlgorithm
{
    public partial class MainWindow : Window
    {
        readonly MainWindowViewModel vm;
        const int minWidth = 100, maxWidth = 10000;
        const int minHeight = 100, maxHeight = 20000;
        const int minPop = 2, maxPop = 1000;
        const int minGen = 1, maxGen = 10000;
        const int minShape = 1, maxShape = 10000;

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
            ApplyToGeneticAlgorithm(vm.RectWidth, vm.RectHeight, vm.PopSize, vm.MaxGen, vm.ShapeCount);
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
            if (!int.TryParse(ShapeCountBox.Text, out int shapeCount) || shapeCount < minShape || shapeCount > maxShape)
            {
                MessageBox.Show($"Max Shape Count must be between {minShape} and {maxShape}");
                return;
            }

            // 실제 GA 인스턴스에 값 적용
            ApplyToGeneticAlgorithm(rectWidth, rectHeight, popSize, maxGenVal, shapeCount);
        }

        void ApplyToGeneticAlgorithm(int rectWidth, int rectHeight, int popSize, int maxGen, int shapeCount)
        {
            ga = new()
            {
                RectWidth = rectWidth,
                RectHeight = rectHeight,
                PopulationSize = popSize,
                MaxGenerations = maxGen,
                ShapeCount = shapeCount
            };
        }

        void ClearCanvas()
        {
            MyCanvas.Width = ga.RectWidth * vm.Scale;
            MyCanvas.Height = ga.RectHeight * vm.Scale;
            MyCanvas.Children.Clear();
            var outline = new System.Windows.Shapes.Rectangle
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

        async void BtnDrawShapes_Click(object sender, RoutedEventArgs e)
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
                    ga.Run((shapes) =>
                    {
                        token.ThrowIfCancellationRequested();
                        Dispatcher.Invoke(() =>
                        {
                            DrawShapesOnCanvas(shapes);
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

        // 캔버스에 도형 그리기
        void DrawShapesOnCanvas(List<Shape> shapes)
        {
            MyCanvas.Children.Clear();
            var outline = new System.Windows.Shapes.Rectangle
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

            foreach (var s in shapes)
            {
                switch (s)
                {
                    case Circle c:
                        var ellipse = new System.Windows.Shapes.Ellipse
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
                        ellipse.MouseLeftButtonDown += Shape_MouseLeftButtonDown;
                        MyCanvas.Children.Add(ellipse);
                        break;

                    case RectangleShape r:
                        var rect = new System.Windows.Shapes.Rectangle
                        {
                            Width = r.Width * vm.Scale,
                            Height = r.Height * vm.Scale,
                            Stroke = Brushes.DarkGreen,
                            StrokeThickness = 1,
                            Fill = Brushes.LightGreen,
                            Tag = r
                        };
                        Canvas.SetLeft(rect, r.X * vm.Scale);
                        Canvas.SetTop(rect, r.Y * vm.Scale);
                        rect.MouseLeftButtonDown += Shape_MouseLeftButtonDown;
                        MyCanvas.Children.Add(rect);
                        break;

                    case Sector sector:
                        var path = CreateSectorPath(sector, vm.Scale, Brushes.Orange, Brushes.OrangeRed);
                        path.Tag = sector;
                        path.MouseLeftButtonDown += Shape_MouseLeftButtonDown;
                        MyCanvas.Children.Add(path);
                        break;

                    case AnnularSector annular:
                        var annularPath = CreateAnnularSectorPath(annular, vm.Scale, Brushes.Purple, Brushes.MediumPurple);
                        annularPath.Tag = annular;
                        annularPath.MouseLeftButtonDown += Shape_MouseLeftButtonDown;
                        MyCanvas.Children.Add(annularPath);
                        break;
                }
            }
        }

        System.Windows.Shapes.Path CreateSectorPath(Sector s, double scale, Brush fill, Brush stroke)
        {
            // WPF PathGeometry로 부채꼴 그리기
            double startRad = s.StartAngle * Math.PI / 180.0;
            double endRad = (s.StartAngle + s.SweepAngle) * Math.PI / 180.0;
            double x0 = s.X * scale;
            double y0 = s.Y * scale;
            double r = s.Radius * scale;

            var segs = new PathSegmentCollection();

            // 시작점
            double x1 = x0 + r * Math.Cos(startRad);
            double y1 = y0 + r * Math.Sin(startRad);

            // 끝점
            double x2 = x0 + r * Math.Cos(endRad);
            double y2 = y0 + r * Math.Sin(endRad);

            segs.Add(new LineSegment(new Point(x1, y1), true));
            segs.Add(new ArcSegment(
                new Point(x2, y2),
                new Size(r, r),
                0,
                s.SweepAngle > 180,
                SweepDirection.Clockwise,
                true));
            segs.Add(new LineSegment(new Point(x0, y0), true));

            var figure = new PathFigure(new Point(x0, y0), segs, true);
            var geo = new PathGeometry(new[] { figure });

            return new System.Windows.Shapes.Path
            {
                Data = geo,
                Fill = fill,
                Stroke = stroke,
                StrokeThickness = 1
            };
        }

        System.Windows.Shapes.Path CreateAnnularSectorPath(AnnularSector a, double scale, Brush fill, Brush stroke)
        {
            // WPF PathGeometry로 환형부채꼴 그리기
            double startRad = a.StartAngle * Math.PI / 180.0;
            double endRad = (a.StartAngle + a.SweepAngle) * Math.PI / 180.0;
            double x0 = a.X * scale;
            double y0 = a.Y * scale;
            double r1 = a.InnerRadius * scale;
            double r2 = a.OuterRadius * scale;

            // 바깥 호
            double x1 = x0 + r2 * Math.Cos(startRad);
            double y1 = y0 + r2 * Math.Sin(startRad);
            double x2 = x0 + r2 * Math.Cos(endRad);
            double y2 = y0 + r2 * Math.Sin(endRad);

            // 안쪽 호
            double x3 = x0 + r1 * Math.Cos(endRad);
            double y3 = y0 + r1 * Math.Sin(endRad);
            double x4 = x0 + r1 * Math.Cos(startRad);
            double y4 = y0 + r1 * Math.Sin(startRad);

            var segs = new PathSegmentCollection();
            segs.Add(new LineSegment(new Point(x1, y1), true));
            segs.Add(new ArcSegment(new Point(x2, y2), new Size(r2, r2), 0, a.SweepAngle > 180, SweepDirection.Clockwise, true));
            segs.Add(new LineSegment(new Point(x3, y3), true));
            segs.Add(new ArcSegment(new Point(x4, y4), new Size(r1, r1), 0, a.SweepAngle > 180, SweepDirection.Counterclockwise, true));
            segs.Add(new LineSegment(new Point(x0, y0), true));

            var figure = new PathFigure(new Point(x0, y0), segs, true);
            var geo = new PathGeometry(new[] { figure });

            return new System.Windows.Shapes.Path
            {
                Data = geo,
                Fill = fill,
                Stroke = stroke,
                StrokeThickness = 1
            };
        }

        // 오버레이 표시 이벤트 핸들러
        void Shape_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is System.Windows.Shapes.Shape wpfShape && wpfShape.Tag is Circle c)
            {
                var pos = e.GetPosition(MyCanvas);
                overlayText.Text = $"[원]\nX: {c.X:F2}\nY: {c.Y:F2}\nR: {c.Radius:F2}";
                overlayPopup.PlacementRectangle = new Rect(pos.X + 10, pos.Y + 10, 0, 0);
                overlayPopup.IsOpen = true;
                e.Handled = true;
            }
            else if (sender is System.Windows.Shapes.Shape wpfShape2 && wpfShape2.Tag is RectangleShape r)
            {
                var pos = e.GetPosition(MyCanvas);
                overlayText.Text = $"[사각형]\nX: {r.X:F2}\nY: {r.Y:F2}\nW: {r.Width:F2}\nH: {r.Height:F2}";
                overlayPopup.PlacementRectangle = new Rect(pos.X + 10, pos.Y + 10, 0, 0);
                overlayPopup.IsOpen = true;
                e.Handled = true;
            }
            else if (sender is System.Windows.Shapes.Shape wpfShape3 && wpfShape3.Tag is Sector s)
            {
                var pos = e.GetPosition(MyCanvas);
                overlayText.Text = $"[부채꼴]\nX: {s.X:F2}\nY: {s.Y:F2}\nR: {s.Radius:F2}\n시작각: {s.StartAngle:F1}\n각도: {s.SweepAngle:F1}";
                overlayPopup.PlacementRectangle = new Rect(pos.X + 10, pos.Y + 10, 0, 0);
                overlayPopup.IsOpen = true;
                e.Handled = true;
            }
            else if (sender is System.Windows.Shapes.Shape wpfShape4 && wpfShape4.Tag is AnnularSector a)
            {
                var pos = e.GetPosition(MyCanvas);
                overlayText.Text = $"[환형부채꼴]\nX: {a.X:F2}\nY: {a.Y:F2}\n내반지름: {a.InnerRadius:F2}\n외반지름: {a.OuterRadius:F2}\n시작각: {a.StartAngle:F1}\n각도: {a.SweepAngle:F1}";
                overlayPopup.PlacementRectangle = new Rect(pos.X + 10, pos.Y + 10, 0, 0);
                overlayPopup.IsOpen = true;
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
            RectWidthBox.IsEnabled = isEnabled;
            RectHeightBox.IsEnabled = isEnabled;
            PopulationSizeBox.IsEnabled = isEnabled;
            MaxGenerationsBox.IsEnabled = isEnabled;
            ShapeCountBox.IsEnabled = isEnabled;
            BtnApply.IsEnabled = isEnabled;
            BtnDrawShapes.IsEnabled = isEnabled;
            BtnClearCanvas.IsEnabled = isEnabled;
            BtnClearConsole.IsEnabled = isEnabled;
            BtnStop.IsEnabled = !isEnabled;
        }
    }
}
