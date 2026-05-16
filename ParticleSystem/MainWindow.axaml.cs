using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;

namespace ParticleSystem
{
    public partial class MainWindow : Window
    {
        List<Emitter> emitters = new List<Emitter>();
        CircularEmitter emitter;
        GravityPoint point1;
        GravityPoint point2;
        TeleportPoint teleport;
        DispatcherTimer timer;

        public MainWindow()
        {
            InitializeComponent();

            emitter = new CircularEmitter
            {
                Direction = 0,
                Spreading = 10,
                SpeedMin = 10,
                SpeedMax = 10,
                ColorFrom = Colors.Gold,
                ColorTo = Color.FromArgb(0, 255, 0, 0),
                ParticlesPerTick = 10,
                MousePositionX = 450,
                MousePositionY = 300,
                CircularRadius = 100,
                RotationSpeed = 2
            };

            emitters.Add(emitter);

            point1 = new GravityPoint
            {
                X = 550,
                Y = 300
            };

            point2 = new GravityPoint
            {
                X = 350,
                Y = 300
            };

            emitter.impactPoints.Add(point1);
            emitter.impactPoints.Add(point2);

            teleport = new TeleportPoint
            {
                X = 250,
                Y = 200,
                TargetX = 650,
                TargetY = 400
            };

            emitter.impactPoints.Add(teleport);

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(40);
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            foreach (var em in emitters)
            {
                em.UpdateState();
            }

            InvalidateVisual();
        }

        protected override void OnClosed(EventArgs e)
        {
            timer?.Stop();
            base.OnClosed(e);
        }

        public override void Render(DrawingContext ctx)
        {
            base.Render(ctx);

            foreach (var em in emitters)
            {
                em.Render(ctx);
            }
        }

        private void Canvas_PointerMoved(object? sender, PointerEventArgs e)
        {
            var pos = e.GetPosition(sender as Visual);
            point2.X = (float)pos.X;
            point2.Y = (float)pos.Y;
            emitter.MousePositionX = (int)pos.X;
            emitter.MousePositionY = (int)pos.Y;
        }

        private void Canvas_PointerPressed(object? sender, PointerPressedEventArgs e)
        {
            var pos = e.GetPosition(sender as Visual);
            var props = e.GetCurrentPoint(sender as Visual).Properties;
            if (props.IsLeftButtonPressed)
            {
                teleport.X = (float)pos.X;
                teleport.Y = (float)pos.Y;
            }
            else if (props.IsRightButtonPressed)
            {
                teleport.TargetX = (float)pos.X;
                teleport.TargetY = (float)pos.Y;
            }
        }

        private void tbGraviton1_ValueChanged(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (point1 != null && sender is Slider slider)
                point1.Power = (int)slider.Value;
        }

        private void tbGraviton2_ValueChanged(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (point2 != null && sender is Slider slider)
                point2.Power = (int)slider.Value;
        }

        private void tbSpreading_ValueChanged(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (emitter != null && sender is Slider slider)
                emitter.Spreading = (int)slider.Value;
        }

        private void tbRadius_ValueChanged(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (emitter != null && sender is Slider slider)
                emitter.CircularRadius = (float)slider.Value;
        }

        private void tbRotationSpeed_ValueChanged(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (emitter != null && sender is Slider slider)
                emitter.RotationSpeed = (float)slider.Value;
        }

        private void tbParticlesPerTick_ValueChanged(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (emitter != null && sender is Slider slider)
                emitter.ParticlesPerTick = (int)slider.Value;
        }
    }
}
