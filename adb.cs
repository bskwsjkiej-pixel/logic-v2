using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic;

namespace AotForms
{
    public static class ADB
    {
        // Hàm thực thi lệnh ADB và trả về output
        public static string ExecuteAdbCommand(string command, string adbPort = "")
        {
            try
            {
                string adbPath = "adb.exe"; // Giả sử adb.exe có trong PATH hoặc cùng thư mục
                if (!File.Exists(adbPath))
                {
                    // Tìm trong thư mục hiện tại
                    adbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "adb.exe");
                    if (!File.Exists(adbPath))
                    {
                        return "[!] Không tìm thấy adb.exe. Hãy đặt adb.exe cùng thư mục hoặc thêm vào PATH.";
                    }
                }

                string fullCommand = adbPath;
                if (!string.IsNullOrEmpty(adbPort))
                {
                    fullCommand += " -s 127.0.0.1:" + adbPort;
                }
                fullCommand += " " + command;

                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = "/c " + fullCommand,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    StandardOutputEncoding = Encoding.UTF8,
                    StandardErrorEncoding = Encoding.UTF8
                };

                using (Process process = Process.Start(psi))
                {
                    process.WaitForExit();
                    string output = process.StandardOutput.ReadToEnd();
                    string error = process.StandardError.ReadToEnd();

                    if (!string.IsNullOrEmpty(error))
                    {
                        return "[!] Lỗi ADB: " + error;
                    }

                    return output;
                }
            }
            catch (Exception ex)
            {
                return "[!] Ngoại lệ: " + ex.Message;
            }
        }

        // Hàm lấy PID của tiến trình freefire qua ADB
        public static int GetFreeFirePID(string adbPort = "")
        {
            string output = ExecuteAdbCommand("shell ps -A | grep com.dts.freefireth", adbPort);
            if (output.Contains("[!]")) return -1;

            string[] lines = output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string line in lines)
            {
                // Dòng ps thường có dạng: USER PID PPID ... com.dts.freefireth
                string[] parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 2 && parts[parts.Length - 1] == "com.dts.freefireth")
                {
                    if (int.TryParse(parts[1], out int pid))
                    {
                        return pid;
                    }
                }
            }
            return -1;
        }

        // Hàm lấy base address của libil2cpp.so qua ADB từ maps
        public static ulong GetIl2CppBaseAddress(int pid, string adbPort = "")
        {
            string output = ExecuteAdbCommand($"shell cat /proc/{pid}/maps | grep libil2cpp.so", adbPort);
            if (output.Contains("[!]")) return 0;

            string[] lines = output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string line in lines)
            {
                // Dạng: 7f6b3c0000-7f6b3c1000 r-xp ...
                string[] parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length > 0)
                {
                    string addressRange = parts[0];
                    string[] range = addressRange.Split('-');
                    if (range.Length >= 1)
                    {
                        string startAddress = range[0];
                        if (ulong.TryParse(startAddress, System.Globalization.NumberStyles.HexNumber, null, out ulong baseAddr))
                        {
                            return baseAddr;
                        }
                    }
                }
            }
            return 0;
        }

        // Hàm đọc bộ nhớ qua ADB (dùng dd và xxd)
        public static byte[] ReadMemory(int pid, ulong address, int size, string adbPort = "")
        {
            try
            {
                // Dùng dd để đọc /proc/pid/mem
                string command = $"shell dd if=/proc/{pid}/mem bs=1 skip={address} count={size} 2>/dev/null | xxd -p -c 1000000";
                string hex = ExecuteAdbCommand(command, adbPort);
                if (hex.Contains("[!]") || string.IsNullOrEmpty(hex)) return null;

                // Chuyển hex sang byte
                hex = hex.Replace("\r", "").Replace("\n", "").Trim();
                if (hex.Length < size * 2) return null;

                byte[] result = new byte[size];
                for (int i = 0; i < size; i++)
                {
                    string byteStr = hex.Substring(i * 2, 2);
                    if (!byte.TryParse(byteStr, System.Globalization.NumberStyles.HexNumber, null, out byte b))
                    {
                        return null;
                    }
                    result[i] = b;
                }
                return result;
            }
            catch
            {
                return null;
            }
        }

        // Hàm đọc địa chỉ 4 byte (uint32) qua ADB
        public static uint ReadUInt32(int pid, ulong address, string adbPort = "")
        {
            byte[] buffer = ReadMemory(pid, address, 4, adbPort);
            if (buffer == null || buffer.Length < 4) return 0;
            return BitConverter.ToUInt32(buffer, 0);
        }

        // Hàm đọc địa chỉ 8 byte (uint64) qua ADB
        public static ulong ReadUInt64(int pid, ulong address, string adbPort = "")
        {
            byte[] buffer = ReadMemory(pid, address, 8, adbPort);
            if (buffer == null || buffer.Length < 8) return 0;
            return BitConverter.ToUInt64(buffer, 0);
        }

        // Hàm đọc float (4 byte) qua ADB
        public static float ReadFloat(int pid, ulong address, string adbPort = "")
        {
            byte[] buffer = ReadMemory(pid, address, 4, adbPort);
            if (buffer == null || buffer.Length < 4) return 0.0f;
            return BitConverter.ToSingle(buffer, 0);
        }

        // Hàm đọc bool (1 byte) qua ADB
        public static bool ReadBool(int pid, ulong address, string adbPort = "")
        {
            byte[] buffer = ReadMemory(pid, address, 1, adbPort);
            if (buffer == null || buffer.Length < 1) return false;
            return buffer[0] != 0;
        }

        // Hàm đọc struct (generic) qua ADB
        public static T ReadStruct<T>(int pid, ulong address, string adbPort = "") where T : struct
        {
            int size = System.Runtime.InteropServices.Marshal.SizeOf<T>();
            byte[] buffer = ReadMemory(pid, address, size, adbPort);
            if (buffer == null || buffer.Length < size) return default(T);

            GCHandle handle = GCHandle.Alloc(buffer, GCHandleType.Pinned);
            try
            {
                T obj = System.Runtime.InteropServices.Marshal.PtrToStructure<T>(handle.AddrOfPinnedObject());
                return obj;
            }
            finally
            {
                handle.Free();
            }
        }

        // Hàm kết nối kiểm tra ADB port
        public static bool CheckConnection(string adbPort)
        {
            string output = ExecuteAdbCommand("devices", adbPort);
            if (output.Contains("[!]")) return false;
            return output.Contains("127.0.0.1:" + adbPort) || output.Contains("device");
        }

        // Hàm lấy tất cả package liên quan đến FreeFire
        public static List<string> GetFreeFirePackages(string adbPort = "")
        {
            string output = ExecuteAdbCommand("shell pm list packages | grep freefire", adbPort);
            if (output.Contains("[!]")) return new List<string>();

            List<string> packages = new List<string>();
            string[] lines = output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string line in lines)
            {
                string pkg = line.Replace("package:", "").Trim();
                if (!string.IsNullOrEmpty(pkg))
                {
                    packages.Add(pkg);
                }
            }
            return packages;
        }

        // Hàm lấy đường dẫn APK của package
        public static string GetPackagePath(string packageName, string adbPort = "")
        {
            string output = ExecuteAdbCommand($"shell pm path {packageName}", adbPort);
            if (output.Contains("[!]")) return null;
            string match = output.Replace("package:", "").Trim();
            return match;
        }
    }
}
