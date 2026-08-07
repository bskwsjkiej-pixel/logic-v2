using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Collections.Generic;

namespace AotForms
{
    public static class ESPDraw
    {
        // ===== CÁC BIẾN BOOL ĐIỀU KHIỂN HIỂN THỊ (gọi từ Form) =====
        public static bool EnableESP = false;
        public static bool DrawBox = true;
        public static bool DrawLine = true;          // Line từ chân lên (hoặc từ dưới lên trên)
        public static bool DrawName = true;
        public static bool DrawDistance = true;
        public static bool DrawHealth = true;        // Thanh máu
        public static bool DrawWeapon = true;        // Tên vũ khí trên tay
        public static bool DrawSkeleton = false;     // Thêm tùy chọn skeleton nếu cần
        public static bool DrawHeadCircle = false;   // Vòng tròn đầu

        // ===== MÀU SẮC =====
        public static Color EnemyColor = Color.FromArgb(255, 0, 0);
        public static Color TeamColor = Color.FromArgb(0, 255, 0);
        public static Color HealthBarColor = Color.FromArgb(0, 255, 0);
        public static Color HealthBarBg = Color.FromArgb(50, 0, 0, 0);
        public static Color NameColor = Color.White;
        public static Color DistanceColor = Color.Yellow;
        public static Color WeaponColor = Color.Cyan;
        public static Color LineColor = Color.FromArgb(100, 255, 255, 255);

        // ===== KÍCH THƯỚC =====
        public static float LineThickness = 1.5f;
        public static float BoxThickness = 1.5f;

        // ===== HÀM VẼ CHÍNH (gọi trong vòng lặp Overlay) =====
        public static void DrawESPOnScreen(Graphics g, Vector3 headWorld, Vector3 feetWorld, Matrix viewMatrix, int screenWidth, int screenHeight, bool isEnemy, string name, float distance, float healthPercent, string weaponName)
        {
            if (!EnableESP) return;

            // Chuyển từ world sang screen
            Vector3 headScreen = viewMatrix.MultiplyPoint(headWorld);
            Vector3 feetScreen = viewMatrix.MultiplyPoint(feetWorld);

            // Kiểm tra nếu ngoài màn hình
            if (headScreen.z <= 0 || feetScreen.z <= 0) return;
            if (headScreen.x < -100 || headScreen.x > screenWidth + 100 ||
                headScreen.y < -100 || headScreen.y > screenHeight + 100) return;

            // Tính toán box
            float height = Math.Abs(feetScreen.y - headScreen.y);
            if (height < 5f || height > screenHeight * 1.5f) return;
            float width = height * 0.6f;
            float left = headScreen.x - width / 2f;
            float right = headScreen.x + width / 2f;
            float top = headScreen.y;
            float bottom = feetScreen.y;

            Color color = isEnemy ? EnemyColor : TeamColor;

            // 1. Vẽ Box
            if (DrawBox)
            {
                using (Pen pen = new Pen(color, BoxThickness))
                {
                    g.DrawRectangle(pen, left, top, width, height);
                }
            }

            // 2. Vẽ Line (từ chân lên trên)
            if (DrawLine)
            {
                using (Pen pen = new Pen(LineColor, LineThickness))
                {
                    g.DrawLine(pen, headScreen.x, top - 20, headScreen.x, bottom + 20);
                }
            }

            // 3. Vẽ Name
            if (DrawName && !string.IsNullOrEmpty(name))
            {
                using (Font font = new Font("Arial", 10, FontStyle.Bold))
                using (Brush brush = new SolidBrush(NameColor))
                {
                    SizeF size = g.MeasureString(name, font);
                    float xName = headScreen.x - size.Width / 2f;
                    float yName = top - size.Height - 5;
                    g.DrawString(name, font, brush, xName, yName);
                }
            }

            // 4. Vẽ Distance
            if (DrawDistance)
            {
                string distText = $"{distance:F1}m";
                using (Font font = new Font("Arial", 9, FontStyle.Regular))
                using (Brush brush = new SolidBrush(DistanceColor))
                {
                    SizeF size = g.MeasureString(distText, font);
                    float xDist = headScreen.x - size.Width / 2f;
                    float yDist = bottom + 5;
                    g.DrawString(distText, font, brush, xDist, yDist);
                }
            }

            // 5. Vẽ Health Bar
            if (DrawHealth)
            {
                float barWidth = width * 0.3f;
                float barHeight = 4f;
                float barX = left - barWidth - 5;
                float barY = top;

                // Nền
                using (Brush bgBrush = new SolidBrush(HealthBarBg))
                {
                    g.FillRectangle(bgBrush, barX, barY, barWidth, height);
                }
                // Máu hiện tại
                float healthHeight = height * (healthPercent / 100f);
                using (Brush healthBrush = new SolidBrush(HealthBarColor))
                {
                    g.FillRectangle(healthBrush, barX, barY + height - healthHeight, barWidth, healthHeight);
                }
            }

            // 6. Vẽ Weapon
            if (DrawWeapon && !string.IsNullOrEmpty(weaponName))
            {
                using (Font font = new Font("Arial", 8, FontStyle.Regular))
                using (Brush brush = new SolidBrush(WeaponColor))
                {
                    SizeF size = g.MeasureString(weaponName, font);
                    float xWeapon = headScreen.x - size.Width / 2f;
                    float yWeapon = bottom + 20 + (DrawDistance ? 15 : 5);
                    g.DrawString(weaponName, font, brush, xWeapon, yWeapon);
                }
            }

            // 7. Vẽ Head Circle (tùy chọn)
            if (DrawHeadCircle)
            {
                float radius = width * 0.15f;
                using (Pen pen = new Pen(color, 1f))
                {
                    g.DrawEllipse(pen, headScreen.x - radius, headScreen.y - radius, radius * 2, radius * 2);
                }
            }
        }

        // ===== HÀM VẼ SKELETON (nếu cần, dùng bones từ Player.cs) =====
        public static void DrawSkeleton(Graphics g, List<Vector3> bonePositions, Matrix viewMatrix, int screenWidth, int screenHeight, bool isEnemy)
        {
            if (!EnableESP || !DrawSkeleton || bonePositions == null || bonePositions.Count < 10) return;

            Color color = isEnemy ? EnemyColor : TeamColor;
            using (Pen pen = new Pen(color, 1f))
            {
                // Kết nối các bone: Head->Neck->Spine->Hip->Root
                // Cần danh sách bone cụ thể, ví dụ:
                // [0]=Head, [1]=Neck, [2]=Spine, [3]=Hip, [4]=Root, [5]=LeftShoulder, [6]=RightShoulder, ...
                // Ở đây vẽ demo: chỉ nối các điểm đã có
                for (int i = 0; i < bonePositions.Count - 1; i++)
                {
                    Vector3 p1 = viewMatrix.MultiplyPoint(bonePositions[i]);
                    Vector3 p2 = viewMatrix.MultiplyPoint(bonePositions[i + 1]);
                    if (p1.z > 0 && p2.z > 0)
                    {
                        g.DrawLine(pen, p1.x, p1.y, p2.x, p2.y);
                    }
                }
            }
        }
    }
}
