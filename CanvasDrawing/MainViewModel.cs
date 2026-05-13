using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace CanvasDrawing
{
    public class MainViewModel : INotifyPropertyChanged
    {

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        private const int maxPointsCount = 60;
        public ObservableCollection<PointPair> VisiblePoints { get; } = new();
        public ICommand MouseMoveCommand { get; }
        public ICommand MouseDownCommand { get; }
        public ICommand MouseUpCommand { get; }

        public bool IsMousePressed { get => field; set {
                field = value;
                OnPropertyChanged();
            } } = false;

        public MainViewModel()
        {
            MouseMoveCommand = new RelayCommand<MouseEventArgs>(OnMouseMove, _ => { return IsMousePressed; });
            MouseDownCommand = new RelayCommand<MouseButtonEventArgs>(OnMouseDown);
            MouseUpCommand = new RelayCommand<MouseButtonEventArgs>(OnMouseUp);
        }

        private void OnMouseMove(MouseEventArgs? args)
        {
            if (args?.Source is UIElement source)
            {
                var position = args.GetPosition(source);
                VisiblePoints.Add(new PointPair(VisiblePoints.Last().Point2, position));
                if (VisiblePoints.Count > maxPointsCount)
                {
                    VisiblePoints.RemoveAt(0);
                }
            }
        }

        private void OnMouseDown(MouseButtonEventArgs? args) 
        {
            IsMousePressed = true;
            if (args?.Source is UIElement source)
            {
                VisiblePoints.Add(
                    new PointPair(args.GetPosition(source), 
                    args.GetPosition(source)
                ));
                Mouse.Capture(source);
            }
        }

        private void OnMouseUp(MouseButtonEventArgs? args)
        {
            IsMousePressed = false;
            if (args?.Source is UIElement source)
            {
                Mouse.Capture(null);
            }
        }
    }
}
