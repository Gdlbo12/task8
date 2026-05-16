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
        Emitter emitter;
        GravityPoint point1;
        GravityPoint point2;
        DispatcherTimer timer;

        public MainWindow()
        {
            InitializeComponent();

            emitter = new Emitter
            {
                Direction = 0,
                Spreading = 10,
                SpeedMin = 10,
                SpeedMax = 10,
                ColorFrom = Colors.Gold,
                ColorTo = Color.FromArgb(0, 255, 0, 0),
                ParticlesPerTick = 10,
                X = 400,
                Y = 300
            };

            emitters.Add(emitter);

            point1 = new GravityPoint
            {
                X = 500,
                Y = 300
            };

            point2 = new GravityPoint
            {
                X = 300,
                Y = 300
            };

            emitter.impactPoints.Add(point1);
            emitter.impactPoints.Add(point2);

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
        }
    }
}
