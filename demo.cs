using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace AotForms
{
    public class MainOverlay : Form
    {
        // Các biến điều khiển từ ESPDraw
        private bool enableESP = true;
        private bool drawBox = true;
        private bool drawLine = true;
        private bool drawName = true;
        private bool drawDistance = true;
        private bool drawHealth = true;
        private bool drawWeapon = true;

        // Dữ liệu ESP
        private Matrix viewMatrix;
        private Vector3 localPlayerPos;
        private List<PlayerEntity> entities = new List<PlayerEntity>();

        // Overlay
        private Timer renderTimer;

        public MainOverlay()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.TopMost = true;
            this.ShowInTaskbar = false;
            this.BackColor = Color.Black;
            this.TransparencyKey = Color.Black;
            this.DoubleBuffered = true;
            this.WindowState = FormWindowState.Normal;

            // Timer cập nhật 60fps
            renderTimer = new Timer();
            renderTimer.Interval = 16;
            renderTimer.Tick += RenderTimer_Tick;
            renderTimer.Start();
        }

        private void RenderTimer_Tick(object sender, EventArgs e)
        {
            // --- BƯỚC 1: ĐỌC DỮ LIỆU TỪ MEMORY / ADB ---
            // Ví dụ dùng ADB (đã có file ADB.cs)
            int pid = ADB.GetFreeFirePID("5555");
            if (pid <= 0) return;

            ulong il2cppBase = ADB.GetIl2CppBaseAddress(pid, "5555");
            if (il2cppBase == 0) return;

            // Đọc InitBase
            ulong initBase = ADB.ReadUInt64(pid, il2cppBase + Offsets.InitBase, "5555");
            if (initBase == 0) return;

            // Đọc ViewMatrix
            ulong viewAddr = il2cppBase + Offsets.InitBase + Offsets.ViewMatrix;
            byte[] viewBytes = ADB.ReadMemory(pid, viewAddr, 16 * 4, "5555");
            if (viewBytes != null && viewBytes.Length == 64)
            {
                viewMatrix = Matrix.FromBytes(viewBytes);
            }

            // Đọc DictionaryEntities
            ulong entityDict = ADB.ReadUInt64(pid, initBase + Offsets.DictionaryEntities, "5555");
            if (entityDict == 0) return;

            int entityCount = (int)ADB.ReadUInt32(pid, entityDict + 0x10, "5555");
            if (entityCount <= 0 || entityCount > 1000) return;

            ulong entityArray = ADB.ReadUInt64(pid, entityDict + 0x20, "5555");
            if (entityArray == 0) return;

            // --- BƯỚC 2: DUYỆT ENTITIES ---
            entities.Clear();

            for (int i = 0; i < entityCount; i++)
            {
                ulong entityPtr = ADB.ReadUInt64(pid, entityArray + (ulong)(i * 8), "5555");
                if (entityPtr == 0) continue;

                // Kiểm tra chết
                bool isDead = ADB.ReadBool(pid, entityPtr + Offsets.Player_IsDead, "5555");
                if (isDead) continue;

                // Đọc PlayerData
                ulong playerData = ADB.ReadUInt64(pid, entityPtr + Offsets.Player_Data, "5555");
                if (playerData == 0) continue;

                // Đọc vị trí (Vector3 tại playerData + 0x90)
                Vector3 pos = ADB.ReadStruct<Vector3>(pid, playerData + 0x90, "5555");
                if (pos.x == 0 && pos.y == 0 && pos.z == 0) continue;

                // Đọc tên (nếu có)
                string name = "";
                // Đọc tên tại playerData + Offsets.Player_Name (chuỗi UTF-8)
                // Cần hàm đọc chuỗi qua ADB – ở đây tạm bỏ qua

                // Đọc máu (ví dụ tại playerData + 0x? – cần offset chính xác)
                float health = 100f; // Tạm

                // Đọc vũ khí (tạm)
                string weapon = "";

                // Xác định team/enemy (dùng Avatar_Data_IsTeam)
                bool isEnemy = false;
                // Đọc Avatar_Data_IsTeam nếu có – tạm dùng i%2

                entities.Add(new PlayerEntity
                {
                    Head = new Vector3(pos.x, pos.y + 1.8f, pos.z),
                    Feet = pos,
                    IsEnemy = isEnemy,
                    Name = name,
                    Distance = (float)Math.Sqrt(pos.x * pos.x + pos.y * pos.y + pos.z * pos.z),
                    HealthPercent = health,
                    WeaponName = weapon
                });
            }

            // --- BƯỚC 3: VẼ LẠI FORM ---
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (!enableESP) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Cập nhật các biến ESPDraw
            ESPDraw.EnableESP = enableESP;
            ESPDraw.DrawBox = drawBox;
            ESPDraw.DrawLine = drawLine;
            ESPDraw.DrawName = drawName;
            ESPDraw.DrawDistance = drawDistance;
            ESPDraw.DrawHealth = drawHealth;
            ESPDraw.DrawWeapon = drawWeapon;

            foreach (var ent in entities)
            {
                // Gọi hàm DrawESPOnScreen
                ESPDraw.DrawESPOnScreen(
                    g,
                    ent.Head,
                    ent.Feet,
                    viewMatrix,
                    this.Width,
                    this.Height,
                    ent.IsEnemy,
                    ent.Name,
                    ent.Distance,
                    ent.HealthPercent,
                    ent.WeaponName
                );
            }
        }

        // === DỪNG KHI ĐÓNG FORM ===
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            renderTimer.Stop();
            base.OnFormClosing(e);
        }
    }

    // === CLASS LƯU ENTITY ===
    public class PlayerEntity
    {
        public Vector3 Head;
        public Vector3 Feet;
        public bool IsEnemy;
        public string Name;
        public float Distance;
        public float HealthPercent;
        public string WeaponName;
    }

    // === ENTRY POINT ===
    public static class Program
    {
        [STAThread]
        public static void Main()
        {
            // Bật console để debug nếu muốn
            // AllocConsole();

            // Tạo form và chạy
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainOverlay());
        }

        [DllImport("kernel32.dll")]
        private static extern bool AllocConsole();
    }
}
