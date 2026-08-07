using System;
using System.Runtime.InteropServices;

namespace AotForms
{
    [StructLayout(LayoutKind.Sequential)]
    public struct Matrix
    {
        public float m11, m12, m13, m14;
        public float m21, m22, m23, m24;
        public float m31, m32, m33, m34;
        public float m41, m42, m43, m44;

        public Matrix(
            float m11, float m12, float m13, float m14,
            float m21, float m22, float m23, float m24,
            float m31, float m32, float m33, float m34,
            float m41, float m42, float m43, float m44)
        {
            this.m11 = m11; this.m12 = m12; this.m13 = m13; this.m14 = m14;
            this.m21 = m21; this.m22 = m22; this.m23 = m23; this.m24 = m24;
            this.m31 = m31; this.m32 = m32; this.m33 = m33; this.m34 = m34;
            this.m41 = m41; this.m42 = m42; this.m43 = m43; this.m44 = m44;
        }

        public static Matrix Identity => new Matrix(
            1, 0, 0, 0,
            0, 1, 0, 0,
            0, 0, 1, 0,
            0, 0, 0, 1
        );

        // Nhân vector 3 với ma trận (dùng cho WorldToScreen)
        public Vector3 MultiplyPoint(Vector3 point)
        {
            float w = point.x * m14 + point.y * m24 + point.z * m34 + m44;
            if (Math.Abs(w) < 1e-6f) return Vector3.Zero;
            float invW = 1f / w;
            return new Vector3(
                (point.x * m11 + point.y * m21 + point.z * m31 + m41) * invW,
                (point.x * m12 + point.y * m22 + point.z * m32 + m42) * invW,
                (point.x * m13 + point.y * m23 + point.z * m33 + m43) * invW
            );
        }

        // Nhân vector 4 với ma trận
        public Vector4 MultiplyVector(Vector4 v)
        {
            return new Vector4(
                v.x * m11 + v.y * m21 + v.z * m31 + v.w * m41,
                v.x * m12 + v.y * m22 + v.z * m32 + v.w * m42,
                v.x * m13 + v.y * m23 + v.z * m33 + v.w * m43,
                v.x * m14 + v.y * m24 + v.z * m34 + v.w * m44
            );
        }

        // Tạo ma trận từ mảng float (thường đọc từ bộ nhớ game)
        public static Matrix FromArray(float[] values)
        {
            if (values.Length < 16)
                throw new ArgumentException("Cần 16 giá trị float để tạo Matrix.");
            return new Matrix(
                values[0], values[1], values[2], values[3],
                values[4], values[5], values[6], values[7],
                values[8], values[9], values[10], values[11],
                values[12], values[13], values[14], values[15]
            );
        }

        // Chuyển đổi từ mảng byte (hỗ trợ đọc từ ADB)
        public static Matrix FromBytes(byte[] data, int startIndex = 0)
        {
            if (data.Length < startIndex + 16 * 4)
                throw new ArgumentException("Dữ liệu không đủ 16 float (64 byte).");
            float[] values = new float[16];
            Buffer.BlockCopy(data, startIndex, values, 0, 16 * 4);
            return FromArray(values);
        }

        public override string ToString()
        {
            return $"[{m11}, {m12}, {m13}, {m14}]\n" +
                   $"[{m21}, {m22}, {m23}, {m24}]\n" +
                   $"[{m31}, {m32}, {m33}, {m34}]\n" +
                   $"[{m41}, {m42}, {m43}, {m44}]";
        }
    }
}
