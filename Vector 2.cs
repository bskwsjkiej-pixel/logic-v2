using System;
using System.Runtime.InteropServices;

namespace AotForms
{
    [StructLayout(LayoutKind.Sequential)]
    public struct Vector2
    {
        public float x;
        public float y;

        public Vector2(float x, float y)
        {
            this.x = x;
            this.y = y;
        }

        public static Vector2 Zero => new Vector2(0f, 0f);
        public static Vector2 One => new Vector2(1f, 1f);

        public float Magnitude => (float)Math.Sqrt(x * x + y * y);
        public Vector2 Normalized
        {
            get
            {
                float mag = Magnitude;
                if (mag < 1e-6f) return Zero;
                return new Vector2(x / mag, y / mag);
            }
        }

        public static Vector2 operator +(Vector2 a, Vector2 b) => new Vector2(a.x + b.x, a.y + b.y);
        public static Vector2 operator -(Vector2 a, Vector2 b) => new Vector2(a.x - b.x, a.y - b.y);
        public static Vector2 operator *(Vector2 a, float f) => new Vector2(a.x * f, a.y * f);
        public static Vector2 operator /(Vector2 a, float f) => new Vector2(a.x / f, a.y / f);

        public override string ToString() => $"({x}, {y})";
    }
}
