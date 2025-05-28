namespace CirclePackingGA
{
    public abstract class Shape
    {
        public abstract bool IsOverlapping(Shape other);
        public abstract bool IsInsideRect(int rectWidth, int rectHeight);
        public abstract Shape Clone();
    }

    public class Circle : Shape
    {
        public double X, Y, Radius;

        public override bool IsOverlapping(Shape other)
        {
            switch (other)
            {
                case Circle c:
                    double dx = X - c.X;
                    double dy = Y - c.Y;
                    double distance = Math.Sqrt(dx * dx + dy * dy);
                    return distance < (Radius + c.Radius);

                case RectangleShape r:
                    // 원-사각형: 최단거리 + 사각형 내부 체크
                    double closestX = Math.Clamp(X, r.X, r.X + r.Width);
                    double closestY = Math.Clamp(Y, r.Y, r.Y + r.Height);
                    double dxr = X - closestX;
                    double dyr = Y - closestY;
                    if ((dxr * dxr + dyr * dyr) < (Radius * Radius))
                        return true;
                    // 사각형 내부에 원의 중심이 있는 경우
                    if (X >= r.X && X <= r.X + r.Width && Y >= r.Y && Y <= r.Y + r.Height)
                        return true;
                    return false;

                case Sector s:
                    // 원-부채꼴: 중심거리, 각도, 호와의 거리
                    double dxs = X - s.X;
                    double dys = Y - s.Y;
                    double dist = Math.Sqrt(dxs * dxs + dys * dys);
                    if (dist > Radius + s.Radius) return false;
                    double angle = Math.Atan2(dys, dxs) * 180.0 / Math.PI;
                    angle = (angle + 360) % 360;
                    double start = s.StartAngle % 360;
                    double end = (s.StartAngle + s.SweepAngle) % 360;
                    bool inAngle = s.SweepAngle >= 360 ||
                        (start < end ? (angle >= start && angle <= end) : (angle >= start || angle <= end));
                    // 원의 중심이 부채꼴 내부에 있으면 겹침
                    if (inAngle && dist < s.Radius + Radius)
                        return true;
                    // 부채꼴의 호와 원이 교차하는지(근사)
                    if (inAngle && Math.Abs(dist - s.Radius) < Radius)
                        return true;
                    return false;

                case AnnularSector a:
                    // 원-환형부채꼴: 중심거리, 각도, 내/외반지름 범위
                    double dxa = X - a.X;
                    double dya = Y - a.Y;
                    double dista = Math.Sqrt(dxa * dxa + dya * dya);
                    double angleA = Math.Atan2(dya, dxa) * 180.0 / Math.PI;
                    angleA = (angleA + 360) % 360;
                    double startA = a.StartAngle % 360;
                    double endA = (a.StartAngle + a.SweepAngle) % 360;
                    bool inAngleA = a.SweepAngle >= 360 ||
                        (startA < endA ? (angleA >= startA && angleA <= endA) : (angleA >= startA || angleA <= endA));
                    bool inRadius = dista + Radius > a.InnerRadius && dista - Radius < a.OuterRadius;
                    // 중심이 환형부채꼴 내부에 있으면 겹침
                    if (inAngleA && dista > a.InnerRadius && dista < a.OuterRadius)
                        return true;
                    // 원이 환형부채꼴의 내/외곽 호와 교차하는지(근사)
                    if (inAngleA && ((Math.Abs(dista - a.InnerRadius) < Radius) || (Math.Abs(dista - a.OuterRadius) < Radius)))
                        return true;
                    return false;
            }
            return false;
        }

        public override bool IsInsideRect(int rectWidth, int rectHeight)
        {
            return X - Radius >= 0 && X + Radius <= rectWidth &&
                   Y - Radius >= 0 && Y + Radius <= rectHeight;
        }

        public override Shape Clone()
        {
            return new Circle { X = X, Y = Y, Radius = Radius };
        }
    }

    public class RectangleShape : Shape
    {
        public double X, Y, Width, Height, Angle;

        public override bool IsOverlapping(Shape other)
        {
            switch (other)
            {
                case RectangleShape r:
                    // 축정렬 사각형-사각형
                    return !(X + Width < r.X || r.X + r.Width < X ||
                             Y + Height < r.Y || r.Y + r.Height < Y);

                case Circle c:
                    // 사각형-원 (원-사각형과 동일)
                    return c.IsOverlapping(this);

                case Sector s:
                    // 사각형-부채꼴: 사각형 네 꼭짓점이 부채꼴 내부에 있거나, 부채꼴 중심이 사각형 내부에 있으면 겹침
                    for (int i = 0; i < 4; i++)
                    {
                        double px = X + (i == 1 || i == 2 ? Width : 0);
                        double py = Y + (i >= 2 ? Height : 0);
                        double dx = px - s.X;
                        double dy = py - s.Y;
                        double dist = Math.Sqrt(dx * dx + dy * dy);
                        double angle = Math.Atan2(dy, dx) * 180.0 / Math.PI;
                        angle = (angle + 360) % 360;
                        double start = s.StartAngle % 360;
                        double end = (s.StartAngle + s.SweepAngle) % 360;
                        bool inAngle = s.SweepAngle >= 360 ||
                            (start < end ? (angle >= start && angle <= end) : (angle >= start || angle <= end));
                        if (inAngle && dist < s.Radius)
                            return true;
                    }
                    // 부채꼴 중심이 사각형 내부에 있으면 겹침
                    if (s.X >= X && s.X <= X + Width && s.Y >= Y && s.Y <= Y + Height)
                        return true;
                    return false;

                case AnnularSector a:
                    // 사각형-환형부채꼴: 사각형 네 꼭짓점이 환형부채꼴 내부에 있거나, 환형부채꼴 중심이 사각형 내부에 있으면 겹침
                    for (int i = 0; i < 4; i++)
                    {
                        double px = X + (i == 1 || i == 2 ? Width : 0);
                        double py = Y + (i >= 2 ? Height : 0);
                        double dx = px - a.X;
                        double dy = py - a.Y;
                        double dist = Math.Sqrt(dx * dx + dy * dy);
                        double angle = Math.Atan2(dy, dx) * 180.0 / Math.PI;
                        angle = (angle + 360) % 360;
                        double start = a.StartAngle % 360;
                        double end = (a.StartAngle + a.SweepAngle) % 360;
                        bool inAngle = a.SweepAngle >= 360 ||
                            (start < end ? (angle >= start && angle <= end) : (angle >= start || angle <= end));
                        if (inAngle && dist > a.InnerRadius && dist < a.OuterRadius)
                            return true;
                    }
                    // 환형부채꼴 중심이 사각형 내부에 있으면 겹침
                    if (a.X >= X && a.X <= X + Width && a.Y >= Y && a.Y <= Y + Height)
                        return true;
                    return false;
            }
            return false;
        }

        public override bool IsInsideRect(int rectWidth, int rectHeight)
        {
            return X >= 0 && Y >= 0 && X + Width <= rectWidth && Y + Height <= rectHeight;
        }

        public override Shape Clone()
        {
            return new RectangleShape { X = X, Y = Y, Width = Width, Height = Height, Angle = Angle };
        }
    }

    public class Sector : Shape
    {
        public double X, Y, Radius, StartAngle, SweepAngle;

        public override bool IsOverlapping(Shape other)
        {
            switch (other)
            {
                case Sector s:
                    // 중심거리, 각도, 반지름 범위 겹침
                    double dx = X - s.X;
                    double dy = Y - s.Y;
                    double dist = Math.Sqrt(dx * dx + dy * dy);
                    if (dist > Radius + s.Radius) return false;
                    // 각도 겹침 체크
                    double start1 = StartAngle % 360;
                    double end1 = (StartAngle + SweepAngle) % 360;
                    double start2 = s.StartAngle % 360;
                    double end2 = (s.StartAngle + s.SweepAngle) % 360;
                    bool angleOverlap =
                        SweepAngle >= 360 || s.SweepAngle >= 360 ||
                        (start1 < end1
                            ? (start2 < end2
                                ? (start1 <= end2 && end1 >= start2)
                                : (start1 <= end2 || end1 >= start2))
                            : (start2 < end2
                                ? (start2 <= end1 || end2 >= start1)
                                : true));
                    // 중심이 서로의 부채꼴 내부에 있으면 겹침
                    if (angleOverlap && dist < Radius && dist < s.Radius)
                        return true;
                    // 호끼리 근접(근사)
                    if (angleOverlap && Math.Abs(dist - Radius) < s.Radius)
                        return true;
                    return false;

                case Circle c:
                    return c.IsOverlapping(this);

                case RectangleShape r:
                    return r.IsOverlapping(this);

                case AnnularSector a:
                    // 부채꼴-환형부채꼴: 중심거리, 각도, 반지름 범위
                    double dxa = X - a.X;
                    double dya = Y - a.Y;
                    double dista = Math.Sqrt(dxa * dxa + dya * dya);
                    double startA = a.StartAngle % 360;
                    double endA = (a.StartAngle + a.SweepAngle) % 360;
                    double startS = StartAngle % 360;
                    double endS = (StartAngle + SweepAngle) % 360;
                    bool angleOverlapA =
                        SweepAngle >= 360 || a.SweepAngle >= 360 ||
                        (startS < endS
                            ? (startA < endA
                                ? (startS <= endA && endS >= startA)
                                : (startS <= endA || endS >= startA))
                            : (startA < endA
                                ? (startA <= endS || endA >= startS)
                                : true));
                    bool radiusOverlap = dista < (Radius + a.OuterRadius) && dista > a.InnerRadius;
                    // 중심이 환형부채꼴 내부에 있으면 겹침
                    if (angleOverlapA && dista > a.InnerRadius && dista < a.OuterRadius)
                        return true;
                    // 호끼리 근접(근사)
                    if (angleOverlapA && (Math.Abs(dista - a.InnerRadius) < Radius || Math.Abs(dista - a.OuterRadius) < Radius))
                        return true;
                    return false;
            }
            return false;
        }

        public override bool IsInsideRect(int rectWidth, int rectHeight)
        {
            // 중심점과 반지름만으로 단순 체크
            return X - Radius >= 0 && X + Radius <= rectWidth &&
                   Y - Radius >= 0 && Y + Radius <= rectHeight;
        }

        public override Shape Clone()
        {
            return new Sector { X = X, Y = Y, Radius = Radius, StartAngle = StartAngle, SweepAngle = SweepAngle };
        }
    }

    public class AnnularSector : Shape
    {
        public double X, Y, InnerRadius, OuterRadius, StartAngle, SweepAngle;

        public override bool IsOverlapping(Shape other)
        {
            switch (other)
            {
                case AnnularSector a:
                    // 중심거리, 각도, 반지름 범위
                    double dx = X - a.X;
                    double dy = Y - a.Y;
                    double dist = Math.Sqrt(dx * dx + dy * dy);
                    if (dist > OuterRadius + a.OuterRadius) return false;
                    double start1 = StartAngle % 360;
                    double end1 = (StartAngle + SweepAngle) % 360;
                    double start2 = a.StartAngle % 360;
                    double end2 = (a.StartAngle + a.SweepAngle) % 360;
                    bool angleOverlap =
                        SweepAngle >= 360 || a.SweepAngle >= 360 ||
                        (start1 < end1
                            ? (start2 < end2
                                ? (start1 <= end2 && end1 >= start2)
                                : (start1 <= end2 || end1 >= start2))
                            : (start2 < end2
                                ? (start2 <= end1 || end2 >= start1)
                                : true));
                    bool radiusOverlap = dist < (OuterRadius + a.OuterRadius) && dist > Math.Min(InnerRadius, a.InnerRadius);
                    // 중심이 서로의 환형부채꼴 내부에 있으면 겹침
                    if (angleOverlap && dist > a.InnerRadius && dist < a.OuterRadius && dist > InnerRadius && dist < OuterRadius)
                        return true;
                    // 호끼리 근접(근사)
                    if (angleOverlap && (Math.Abs(dist - a.InnerRadius) < OuterRadius || Math.Abs(dist - a.OuterRadius) < OuterRadius))
                        return true;
                    return false;

                case Circle c:
                    return c.IsOverlapping(this);

                case RectangleShape r:
                    return r.IsOverlapping(this);

                case Sector s:
                    return s.IsOverlapping(this);
            }
            return false;
        }

        public override bool IsInsideRect(int rectWidth, int rectHeight)
        {
            return X - OuterRadius >= 0 && X + OuterRadius <= rectWidth &&
                   Y - OuterRadius >= 0 && Y + OuterRadius <= rectHeight;
        }

        public override Shape Clone()
        {
            return new AnnularSector
            {
                X = X,
                Y = Y,
                InnerRadius = InnerRadius,
                OuterRadius = OuterRadius,
                StartAngle = StartAngle,
                SweepAngle = SweepAngle
            };
        }
    }

    public class Individual
    {
        public List<Shape> Shapes = [];
        public int Fitness;

        public void EvaluateFitness(int rectWidth, int rectHeight)
        {
            int count = 0;
            for (int i = 0; i < Shapes.Count; i++)
            {
                bool valid = Shapes[i].IsInsideRect(rectWidth, rectHeight);
                for (int j = 0; j < i && valid; j++)
                {
                    if (Shapes[i].IsOverlapping(Shapes[j]))
                    {
                        valid = false;
                        break;
                    }
                }
                if (valid) count++;
            }
            Fitness = count;
        }

        public Individual Clone()
        {
            return new Individual
            {
                Shapes = [.. Shapes.Select(s => s.Clone())],
                Fitness = Fitness
            };
        }
    }


    public class GeneticAlgorithm
    {
        public int RectWidth;
        public int RectHeight;
        public int PopulationSize;
        public int MaxGenerations;
        public int ShapeCount = 20;

        readonly Random rnd = new();
        List<Individual> population = [];

        public void Run(Action<List<Shape>>? onGeneration = null, CancellationToken? token = null)
        {
            InitializePopulation();

            for (int gen = 0; gen < MaxGenerations; gen++)
            {
                token?.ThrowIfCancellationRequested();

                foreach (var ind in population)
                    ind.EvaluateFitness(RectWidth, RectHeight);

                population = [.. population.OrderByDescending(i => i.Fitness)];
                Console.WriteLine($"Generation {gen}: fitness = {population[0].Fitness}");

                onGeneration?.Invoke([.. population[0].Shapes.Select(s => s.Clone())]);

                var nextGen = new List<Individual>
                {
                    population[0].Clone()
                };

                while (nextGen.Count < PopulationSize)
                {
                    var parent1 = TournamentSelection();
                    var parent2 = TournamentSelection();
                    var child = Crossover(parent1, parent2);
                    Mutate(child);
                    nextGen.Add(child);
                }

                population = nextGen;
            }
        }

        void InitializePopulation()
        {
            population.Clear();
            for (int i = 0; i < PopulationSize; i++)
            {
                var ind = new Individual();
                for (int j = 0; j < ShapeCount; j++)
                {
                    ind.Shapes.Add(RandomShape());
                }
                population.Add(ind);
            }
        }

        Shape RandomShape()
        {
            int type = rnd.Next(4);
            switch (type)
            {
                case 0: // Circle
                    return new Circle
                    {
                        X = rnd.NextDouble() * RectWidth,
                        Y = rnd.NextDouble() * RectHeight,
                        Radius = 10 + rnd.NextDouble() * 40
                    };
                case 1: // Rectangle
                    double w = 10 + rnd.NextDouble() * 40;
                    double h = 10 + rnd.NextDouble() * 40;
                    return new RectangleShape
                    {
                        X = rnd.NextDouble() * (RectWidth - w),
                        Y = rnd.NextDouble() * (RectHeight - h),
                        Width = w,
                        Height = h,
                        Angle = 0 // 각도 랜덤화 필요시 추가
                    };
                case 2: // Sector
                    return new Sector
                    {
                        X = rnd.NextDouble() * RectWidth,
                        Y = rnd.NextDouble() * RectHeight,
                        Radius = 10 + rnd.NextDouble() * 40,
                        StartAngle = rnd.NextDouble() * 360,
                        SweepAngle = 30 + rnd.NextDouble() * 330
                    };
                case 3: // AnnularSector
                    double r1 = 10 + rnd.NextDouble() * 20;
                    double r2 = r1 + 10 + rnd.NextDouble() * 20;
                    return new AnnularSector
                    {
                        X = rnd.NextDouble() * RectWidth,
                        Y = rnd.NextDouble() * RectHeight,
                        InnerRadius = r1,
                        OuterRadius = r2,
                        StartAngle = rnd.NextDouble() * 360,
                        SweepAngle = 30 + rnd.NextDouble() * 330
                    };
                default:
                    throw new Exception();
            }
        }

        Individual TournamentSelection()
        {
            var c1 = population[rnd.Next(PopulationSize)];
            var c2 = population[rnd.Next(PopulationSize)];
            return c1.Fitness > c2.Fitness ? c1 : c2;
        }

        Individual Crossover(Individual p1, Individual p2)
        {
            var child = new Individual();
            var allShapes = p1.Shapes.Concat(p2.Shapes)
                .OrderBy(_ => rnd.Next())
                .Take(p1.Shapes.Count)
                .Select(s => s.Clone())
                .ToList();
            child.Shapes.AddRange(allShapes);
            return child;
        }

        void Mutate(Individual ind)
        {
            for (int i = 0; i < ind.Shapes.Count; i++)
            {
                if (rnd.NextDouble() < 0.2)
                {
                    ind.Shapes[i] = RandomShape();
                }
            }
        }
    }
}
