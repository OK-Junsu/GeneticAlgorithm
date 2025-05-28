using System.ComponentModel;

namespace GeneticAlgorithm
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        public MainWindowViewModel()
        {

        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new(propertyName));

        private double _scale = 1;
        public double Scale
        {
            get => _scale;
            set
            {
                if (_scale != value)
                {
                    _scale = value;
                    OnPropertyChanged(nameof(Scale));
                }
            }
        }

        private int _RectWidth = 1500;
        public int RectWidth
        {
            get => _RectWidth;
            set
            {
                if (_RectWidth != value)
                {
                    _RectWidth = value;
                    OnPropertyChanged(nameof(RectWidth));
                }
            }
        }

        private int _RectHeight = 1000;
        public int RectHeight
        {
            get => _RectHeight;
            set
            {
                if (_RectHeight != value)
                {
                    _RectHeight = value;
                    OnPropertyChanged(nameof(RectHeight));
                }
            }
        }

        private int _PopSize = 30;
        public int PopSize
        {
            get => _PopSize;
            set
            {
                if (_PopSize != value)
                {
                    _PopSize = value;
                    OnPropertyChanged(nameof(PopSize));
                }
            }
        }

        private int _MaxGen = 200;
        public int MaxGen
        {
            get => _MaxGen;
            set
            {
                if (_MaxGen != value)
                {
                    _MaxGen = value;
                    OnPropertyChanged(nameof(MaxGen));
                }
            }
        }

        private int _ShapeCount = 100;
        public int ShapeCount
        {
            get => _ShapeCount;
            set
            {
                if (_ShapeCount != value)
                {
                    _ShapeCount = value;
                    OnPropertyChanged(nameof(ShapeCount));
                }
            }
        }
    }
}
