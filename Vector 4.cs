using System;
using System.Runtime.InteropServices;

namespace AotForms
{
    [StructLayout(LayoutKind.Sequential)]
    public struct Vector4
    {
        public float x;
        public float y;
        public float z;
        public float w;

        public Vector4(float x, float y, float z, float w)
        {
            this.x = x;
            this.y = y;
            this.z = z;
            this.w = w;
        }

        public static Vector4 Zero => new Vector4(0f, 0f, 0f, 0f);
        public static Vector4 One => new Vector4(1f, 1f, 1f, 1f);

        public float Magnitude => (float)Math.Sqrt(x * x + y * y + z * z + w * w);
        public Vector4 Normalized
        {
            get
            {
                float mag = Magnitude;
                if (mag < 1e-6f) return Zero;
                return new Vector4(x / mag, y / mag, z / mag, w / mag);
            }
        }

        public static Vector4 operator +(Vector4 a, Vector4 b) => new Vector4(a.x + b.x, a.y + b.y, a.z + b.z, a.w + b.w);
        public static Vector4 operator -(Vector4 a, Vector4 b) => new Vector4(a.x - b.x, a.y - b.y, a.z - b.z, a.w - b.w);
        public static Vector4 operator *(Vector4 a, float f) => new Vector4(a.x * f, a.y * f, a.z * f, a.w * f);
        public static Vector4 operator /(Vector4 a, float f) => new Vector4(a.x / f, a.y / f, a.z / f, a.w / f);
        public static Vector4 operator -(Vector4 a) => new Vector4(-a.x, -a.y, -a.z, -a.w);

        public static float Dot(Vector4 a, Vector4 b) => a.x * b.x + a.y * b.y + a.z * b.z + a.w * b.w;

        public static implicit operator Vector4(Vector3 v) => new Vector4(v.x, v.y, v.z, 1f);
        public static explicit operator Vector3(Vector4 v) => new Vector3(v.x, v.y, v.z);

        public override string ToString() => $"({x}, {y}, {z}, {w})";
    }
}
