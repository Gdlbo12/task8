using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Media;

namespace ParticleSystem
{
    public class Emitter
    {
        List<Particle> particles = new List<Particle>();
        public int MousePositionX;
        public int MousePositionY;

        public float GravitationX = 0;
        public float GravitationY = 0;

        public List<IImpactPoint> impactPoints = new List<IImpactPoint>();

        public int ParticlesCount = 500;

        public int X;
        public int Y;
        public int Direction = 0;
        public int Spreading = 360;
        public int SpeedMin = 1;
        public int SpeedMax = 10;
        public int RadiusMin = 2;
        public int RadiusMax = 10;
        public int LifeMin = 20;
        public int LifeMax = 100;
        public int ParticlesPerTick = 1;
        public Color ColorFrom = Colors.White;
        public Color ColorTo = Color.FromArgb(0, 0, 0, 0);

        public virtual void ResetParticle(Particle particle)
        {
            particle.Life = Particle.rand.Next(LifeMin, LifeMax);
            particle.X = X;
            particle.Y = Y;

            var direction = Direction + (double)Particle.rand.Next(Spreading) - Spreading / 2;
            var speed = Particle.rand.Next(SpeedMin, SpeedMax);

            particle.SpeedX = (float)(Math.Cos(direction / 180 * Math.PI) * speed);
            particle.SpeedY = -(float)(Math.Sin(direction / 180 * Math.PI) * speed);

            particle.Radius = Particle.rand.Next(RadiusMin, RadiusMax);
        }

        public virtual Particle CreateParticle()
        {
            var particle = new ParticleColorful();
            particle.FromColor = ColorFrom;
            particle.ToColor = ColorTo;
            return particle;
        }

        public virtual void UpdateState()
        {
            int particlesToCreate = ParticlesPerTick;

            foreach (var particle in particles)
            {
                if (particle.Life <= 0)
                {
                    if (particlesToCreate > 0)
                    {
                        particlesToCreate -= 1;
                        ResetParticle(particle);
                    }
                }
                else
                {
                    particle.X += particle.SpeedX;
                    particle.Y += particle.SpeedY;

                    particle.Life -= 1;

                    foreach (var point in impactPoints)
                    {
                        point.ImpactParticle(particle);
                    }

                    particle.SpeedX += GravitationX;
                    particle.SpeedY += GravitationY;
                }
            }

            while (particlesToCreate >= 1)
            {
                particlesToCreate -= 1;
                var particle = CreateParticle();
                ResetParticle(particle);
                particles.Add(particle);
            }
        }

        public virtual void Render(DrawingContext ctx)
        {
            foreach (var particle in particles)
            {
                particle.Draw(ctx);
            }

            foreach (var point in impactPoints)
            {
                point.Render(ctx);
            }
        }
    }

    public abstract class IImpactPoint
    {
        public float X;
        public float Y;

        public abstract void ImpactParticle(Particle particle);

        public virtual void Render(DrawingContext ctx)
        {
            var brush = new SolidColorBrush(Colors.Red);
            ctx.DrawEllipse(brush, null, new Point(X, Y), 10, 10);
        }
    }

    public class GravityPoint : IImpactPoint
    {
        public int Power = 100;

        public override void ImpactParticle(Particle particle)
        {
            float gX = X - particle.X;
            float gY = Y - particle.Y;

            double r = Math.Sqrt(gX * gX + gY * gY);

            if (r + particle.Radius < Power / 2)
            {
                float r2 = (float)Math.Max(100, gX * gX + gY * gY);
                particle.SpeedX += gX * Power / r2;
                particle.SpeedY += gY * Power / r2;
            }
        }

        public override void Render(DrawingContext ctx)
        {
            var pen = new Pen(new SolidColorBrush(Colors.Red), 2);
            ctx.DrawEllipse(null, pen, new Point(X, Y), Power, Power);

            var text = new FormattedText(
                $"{Power}",
                System.Globalization.CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                new Typeface("Inter"),
                12,
                Brushes.White);

            ctx.DrawText(text, new Point(X - text.Width / 2, Y - text.Height / 2));
        }
    }

    public class AntiGravityPoint : IImpactPoint
    {
        public float Power = 100;

        public override void ImpactParticle(Particle particle)
        {
            float gX = X - particle.X;
            float gY = Y - particle.Y;
            float r2 = (float)Math.Max(100, gX * gX + gY * gY);

            particle.SpeedX -= gX * Power / r2;
            particle.SpeedY -= gY * Power / r2;
        }
    }

    public class TeleportPoint : IImpactPoint
    {
        public float TargetX;
        public float TargetY;
        public int Radius = 30;

        public override void ImpactParticle(Particle particle)
        {
            float gX = X - particle.X;
            float gY = Y - particle.Y;
            double r = Math.Sqrt(gX * gX + gY * gY);

            if (r + particle.Radius < Radius)
            {
                particle.X = TargetX;
                particle.Y = TargetY;
            }
        }

        public override void Render(DrawingContext ctx)
        {
            var entryPen = new Pen(new SolidColorBrush(Colors.DeepSkyBlue), 2);
            var exitPen = new Pen(new SolidColorBrush(Colors.Orange), 2);

            ctx.DrawEllipse(null, entryPen, new Point(X, Y), Radius, Radius);
            ctx.DrawEllipse(null, exitPen, new Point(TargetX, TargetY), Radius, Radius);

            var entryText = new FormattedText(
                "Вход",
                System.Globalization.CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                new Typeface("Inter", FontStyle.Normal, FontWeight.Bold),
                10,
                Brushes.DeepSkyBlue);

            var exitText = new FormattedText(
                "Выход",
                System.Globalization.CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                new Typeface("Inter", FontStyle.Normal, FontWeight.Bold),
                10,
                Brushes.Orange);

            ctx.DrawText(entryText, new Point(X - entryText.Width / 2, Y - Radius - 20));
            ctx.DrawText(exitText, new Point(TargetX - exitText.Width / 2, TargetY - Radius - 20));
        }
    }

    public class TopEmitter : Emitter
    {
        public int Width;

        public override void ResetParticle(Particle particle)
        {
            base.ResetParticle(particle);

            particle.X = Particle.rand.Next(Width);
            particle.Y = 0;

            particle.SpeedX = 1;
            particle.SpeedY = Particle.rand.Next(-2, 2);
        }
    }

    public class CircularEmitter : Emitter
    {
        public float CircularRadius = 100;
        public float RotationSpeed = 0.5f;
        public float CurrentAngle = 0;

        public override void UpdateState()
        {
            CurrentAngle += RotationSpeed;

            X = (int)(MousePositionX + CircularRadius * Math.Cos(CurrentAngle / 180 * Math.PI));
            Y = (int)(MousePositionY + CircularRadius * Math.Sin(CurrentAngle / 180 * Math.PI));

            Direction = (int)(CurrentAngle + 90);

            base.UpdateState();
        }

        public override void Render(DrawingContext ctx)
        {
            base.Render(ctx);

            var orbitPen = new Pen(new SolidColorBrush(Color.FromArgb(120, 255, 255, 255)), 1, dashStyle: DashStyle.Dash);
            ctx.DrawEllipse(null, orbitPen, new Point(MousePositionX, MousePositionY), CircularRadius, CircularRadius);

            var brush = new SolidColorBrush(Colors.White);
            ctx.DrawEllipse(brush, null, new Point(X, Y), 6, 6);
        }
    }
}
