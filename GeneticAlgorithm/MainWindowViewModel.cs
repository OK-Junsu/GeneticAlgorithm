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

        private double _scale = 0.1;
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
        private double _Radius = 50;
        public double Radius
        {
            get => _Radius;
            set
            {
                if (_Radius != value)
                {
                    _Radius = value;
                    OnPropertyChanged(nameof(Radius));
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

        private int _RectWidth = 3000;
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

        private int _RectHeight = 9000;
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

        private string _WhatCase = "랜덤";
        public string WhatCase
        {
            get => _WhatCase;
            set
            {
                if (_WhatCase != value)
                {
                    _WhatCase = value;
                    OnPropertyChanged(nameof(WhatCase));
                }
            }
        }
    }
}
