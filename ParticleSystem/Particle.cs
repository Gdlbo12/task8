using System;
using Avalonia;
using Avalonia.Media;

namespace ParticleSystem
{
    public class Particle
    {
        public int Radius;
        public float X;
        public float Y;

        public float SpeedX;
        public float SpeedY;
        public float Life;

        public static Random rand = new Random();

        public Particle()
        {
            var direction = (double)rand.Next(360);
            var speed = 1 + rand.Next(10);

            SpeedX = (float)(Math.Cos(direction / 180 * Math.PI) * speed);
            SpeedY = -(float)(Math.Sin(direction / 180 * Math.PI) * speed);

            Radius = 2 + rand.Next(10);
            Life = 20 + rand.Next(100);
        }

        public virtual void Draw(DrawingContext ctx)
        {
            float k = Math.Min(1f, Life / 100);
            byte alpha = (byte)(k * 255);

            var brush = new SolidColorBrush(Color.FromArgb(alpha, 0, 0, 0));
            ctx.DrawEllipse(brush, null, new Point(X, Y), Radius * 2, Radius * 2);
        }
    }

    public class ParticleColorful : Particle
    {
        public Color FromColor;
        public Color ToColor;

        public static Color MixColor(Color color1, Color color2, float k)
        {
            return Color.FromArgb(
                (byte)(color2.A * k + color1.A * (1 - k)),
                (byte)(color2.R * k + color1.R * (1 - k)),
                (byte)(color2.G * k + color1.G * (1 - k)),
                (byte)(color2.B * k + color1.B * (1 - k))
            );
        }

        public override void Draw(DrawingContext ctx)
        {
            float k = Math.Min(1f, Life / 100);
            var color = MixColor(ToColor, FromColor, k);
            var brush = new SolidColorBrush(color);

            ctx.DrawEllipse(brush, null, new Point(X, Y), Radius * 2, Radius * 2);
        }
    }
}
