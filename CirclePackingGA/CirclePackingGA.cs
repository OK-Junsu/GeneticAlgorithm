namespace CirclePackingGA
{
    public class Circle
    {
        public double X;
        public double Y;
        public double Radius;

        public bool IsOverlapping(Circle other)
        {
            double dx = X - other.X;
            double dy = Y - other.Y;
            double distance = Math.Sqrt(dx * dx + dy * dy);
            return distance < (Radius + other.Radius);
        }
    }

    public class Individual
    {
        public List<Circle> Circles = [];
        public int Fitness;

        public void EvaluateFitness()
        {
            int count = 0;
            for (int i = 0; i < Circles.Count; i++)
            {
                bool valid = true;
                for (int j = 0; j < i; j++)
                {
                    if (Circles[i].IsOverlapping(Circles[j]))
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
                Circles = [.. Circles.Select(c => new Circle { X = c.X, Y = c.Y, Radius = c.Radius })],
                Fitness = Fitness
            };
        }
    }

    public class GeneticAlgorithm
    {
        public double Radius;
        public int PopulationSize;
        public int MaxGenerations;
        public int RectWidth;
        public int RectHeight;
        public string WhatCase = default!;

        readonly Random rnd = new();
        List<Individual> population = [];

        public void Run(Action<List<Circle>>? onGeneration = null, CancellationToken? token = null)
        {
            InitializePopulation();

            for (int gen = 0; gen < MaxGenerations; gen++)
            {
                token?.ThrowIfCancellationRequested();

                foreach (var ind in population)
                    ind.EvaluateFitness();

                population = [.. population.OrderByDescending(i => i.Fitness)];
                Console.WriteLine($"Generation {gen}: fitness = {population[0].Fitness}");

                onGeneration?.Invoke([.. population[0].Circles.Select(c => new Circle { X = c.X, Y = c.Y, Radius = c.Radius })]);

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

            Console.WriteLine("\n최적 배치된 원의 수: " + population[0].Fitness);
        }

        void InitializePopulation()
        {
            population.Clear();

            switch (WhatCase)
            {
                case "랜덤":
                    {
                        for (int i = 0; i < PopulationSize; i++)
                        {
                            var ind = new Individual();
                            int failCount = 0;
                            const int maxFail = 1000; // 더 이상 추가 불가 시 종료
                            while (failCount < maxFail)
                            {
                                var newCircle = new Circle
                                {
                                    X = Radius + rnd.NextDouble() * (RectWidth - 2 * Radius),
                                    Y = Radius + rnd.NextDouble() * (RectHeight - 2 * Radius),
                                    Radius = Radius
                                };
                                bool overlaps = ind.Circles.Any(c => c.IsOverlapping(newCircle));
                                if (!overlaps)
                                {
                                    ind.Circles.Add(newCircle);
                                    failCount = 0; // 성공 시 실패 카운트 리셋
                                }
                                else
                                {
                                    failCount++;
                                }
                            }
                            population.Add(ind);
                        }
                    }
                    break;

                case "사각":
                    {
                        for (int i = 0; i < PopulationSize; i++)
                        {
                            var ind = new Individual();
                            double spacing = Radius * 2;
                            for (double y = Radius; y + Radius <= RectHeight; y += spacing)
                            {
                                for (double x = Radius; x + Radius <= RectWidth; x += spacing)
                                {
                                    // 원의 중심이 경계 내에 있는지 확인
                                    if (x - Radius >= 0 && x + Radius <= RectWidth &&
                                        y - Radius >= 0 && y + Radius <= RectHeight)
                                    {
                                        ind.Circles.Add(new Circle { X = x, Y = y, Radius = Radius });
                                    }
                                }
                            }
                            population.Add(ind);
                        }
                    }
                    break;

                case "육각":
                    {
                        for (int i = 0; i < PopulationSize; i++)
                        {
                            var ind = new Individual();
                            double spacingX = Radius * 2;
                            double spacingY = Radius * Math.Sqrt(3);
                            int row = 0;
                            for (double y = Radius; y + Radius <= RectHeight; y += spacingY, row++)
                            {
                                double offsetX = (row % 2 == 0) ? Radius : Radius + spacingX / 2;
                                for (double x = offsetX; x + Radius <= RectWidth; x += spacingX)
                                {
                                    // 원의 중심이 경계 내에 있는지 확인
                                    if (x - Radius >= 0 && x + Radius <= RectWidth &&
                                        y - Radius >= 0 && y + Radius <= RectHeight)
                                    {
                                        ind.Circles.Add(new Circle { X = x, Y = y, Radius = Radius });
                                    }
                                }
                            }
                            population.Add(ind);
                        }
                    }
                    break;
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
            var allCircles = p1.Circles.Concat(p2.Circles)
                .OrderBy(_ => rnd.Next()) // 무작위 순서
                .ToList();

            foreach (var circle in allCircles)
            {
                if (!child.Circles.Any(c => c.IsOverlapping(circle)))
                    child.Circles.Add(new Circle { X = circle.X, Y = circle.Y, Radius = circle.Radius });
            }
            return child;
        }

        void Mutate(Individual ind)
        {
            // 위치 이동
            foreach (var c in ind.Circles)
            {
                if (rnd.NextDouble() < 0.05)
                {
                    double oldX = c.X, oldY = c.Y;
                    c.X = Radius + rnd.NextDouble() * (RectWidth - 2 * Radius);
                    c.Y = Radius + rnd.NextDouble() * (RectHeight - 2 * Radius);
                    c.Radius = Radius;
                    // 겹치면 원래 위치로 복원
                    if (ind.Circles.Any(other => other != c && other.IsOverlapping(c)))
                    {
                        c.X = oldX;
                        c.Y = oldY;
                    }
                }
            }
            // 원 추가
            if (rnd.NextDouble() < 0.1)
            {
                var newCircle = new Circle
                {
                    X = Radius + rnd.NextDouble() * (RectWidth - 2 * Radius),
                    Y = Radius + rnd.NextDouble() * (RectHeight - 2 * Radius),
                    Radius = Radius
                };
                if (!ind.Circles.Any(c => c.IsOverlapping(newCircle)))
                    ind.Circles.Add(newCircle);
            }
            // 원 삭제
            if (ind.Circles.Count > 0 && rnd.NextDouble() < 0.05)
            {
                ind.Circles.RemoveAt(rnd.Next(ind.Circles.Count));
            }
        }
    }
}
