using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;

namespace ParticleSystem
{
    public class ParticleCanvas : Control
    {
        List<Emitter> emitters = new List<Emitter>();
        CircularEmitter emitter;
        GravityPoint point1;
        GravityPoint point2;
        TeleportPoint teleport;
        DispatcherTimer timer;

        public ParticleCanvas()
        {
            ClipToBounds = true;
            Focusable = true;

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
                Y = 300,
                Power = 100
            };

            point2 = new GravityPoint
            {
                X = 350,
                Y = 300,
                Power = 100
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

        public int Graviton1Power => point1.Power;
        public int Graviton2Power => point2.Power;
        public int SpreadValue => emitter.Spreading;
        public float RadiusValue => emitter.CircularRadius;
        public float RotationSpeedValue => emitter.RotationSpeed;
        public int ParticlesPerTickValue => emitter.ParticlesPerTick;

        public void SetGraviton1Power(int v) { point1.Power = v; }
        public void SetGraviton2Power(int v) { point2.Power = v; }
        public void SetSpreading(int v) { emitter.Spreading = v; }
        public void SetRadius(float v) { emitter.CircularRadius = v; }
        public void SetRotationSpeed(float v) { emitter.RotationSpeed = v; }
        public void SetParticlesPerTick(int v) { emitter.ParticlesPerTick = v; }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            foreach (var em in emitters)
            {
                em.UpdateState();
            }
            InvalidateVisual();
        }

        public override void Render(DrawingContext ctx)
        {
            base.Render(ctx);

            ctx.DrawRectangle(new SolidColorBrush(Colors.Black), null, new Rect(Bounds.Size));

            foreach (var em in emitters)
            {
                em.Render(ctx);
            }
        }

        protected override void OnPointerMoved(PointerEventArgs e)
        {
            base.OnPointerMoved(e);
            var pos = e.GetPosition(this);
            point2.X = (float)pos.X;
            point2.Y = (float)pos.Y;
            emitter.MousePositionX = (int)pos.X;
            emitter.MousePositionY = (int)pos.Y;
        }

        protected override void OnPointerPressed(PointerPressedEventArgs e)
        {
            base.OnPointerPressed(e);
            var pos = e.GetPosition(this);
            var props = e.GetCurrentPoint(this).Properties;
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
            Focus();
        }
    }
}
