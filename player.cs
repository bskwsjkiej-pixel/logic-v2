using System;
using System.Runtime.InteropServices;

namespace AotForms
{
    // Cấu trúc dữ liệu Player – chứa toàn bộ offset liên quan đến player
    [StructLayout(LayoutKind.Sequential)]
    public struct Player
    {
        // ===== CORE PLAYER OFFSETS =====
        public static uint Player_IsDead = 0x50;
        public static uint Player_Name = 0x2DC;
        public static uint Player_Data = 0x48;
        public static uint ShadowState = 0x18B8;
        public static uint XPose = 0x78;
        public static uint WeaponSkinMap = 0x18D8;
        public static uint WeaponEmoteMap = 0x00;
        public static uint IsClientBot = 0x254;
        public static uint LocalPlayerAttributes = 0x4BC;
        public static uint LevelUp = 0x14A8;
        public static uint profileinfo = 0x18CC;

        // ===== AVATAR OFFSETS (liên quan đến hiển thị/team) =====
        public static uint AvatarManager = 0x4C0;
        public static uint Avatar = 0xA8;
        public static uint Avatar_IsVisible = 0x95;
        public static uint Avatar_Data = 0x14;
        public static uint Avatar_Data_IsTeam = 0x59;

        // ===== WEAPON OFFSETS (liên quan đến vũ khí của player) =====
        public static uint Weapon = 0x3F4;
        public static uint WeaponData = 0x58;
        public static uint WeaponRecoil = 0xC;

        // ===== SILENT AIM / FIRING OFFSETS =====
        public static uint IS_FIRING = 0x540;
        public static uint weaponinfo = 0x978;
        public static uint guntipposition = 0x38;
        public static uint bullet_hit = 0x2C;

        // ===== AIM LOCK OFFSETS =====
        public static uint aimlock1 = 0x448;
        public static uint aimlock2 = 0x54;
        public static uint aimlock3 = 0x46C;

        // ===== POSITION OFFSETS =====
        public static uint setposition = 0x60;

        // ===== PROFILE INFO (từ ProfileInfo trong Offsets.cs) =====
        public static uint LocalPlayer_BaseProfileInfo = 0x18CC;
        public static uint AccountID = 0x08;
        public static uint Region = 0x10;
        public static uint Level = 0x14;
        public static uint NickName = 0x18;
        public static uint OnlineState = 0x1C;
        public static uint PortraitUrl = 0x20;
        public static uint PlatformIcon = 0x24;
        public static uint ExternalName = 0x28;
        public static uint GenderIcon = 0x2C;
        public static uint ClanName = 0x30;
        public static uint ClanID = 0x38;
        public static uint ClanBadgeID = 0x40;
        public static uint ClanFrameId = 0x44;
        public static uint UseCustomClanBadge = 0x48;
        public static uint CustomClanBadge = 0x4C;
        public static uint Banner = 0x50;
        public static uint HeadPic = 0x54;
        public static uint Rank = 0x58;
        public static uint RankPoint = 0x5C;
        public static uint PeakRankPos = 0x60;
        public static uint CSRank = 0x64;
        public static uint CSRankPoint = 0x68;
        public static uint CSPeakRankPos = 0x6C;
        public static uint display_cs_peak_point = 0x70;
        public static uint cs_peak_tournament_rank_pos = 0x74;
        public static uint cs_peak_points = 0x78;
        public static uint HCRank = 0x7C;
        public static uint HCRankPoints = 0x80;
        public static uint HCProfit = 0x84;
        public static uint HCPWorth = 0x88;
        public static uint is_cs_ranking_ban = 0x8C;
        public static uint Update_time = 0x90;
        public static uint GroupMemberCnt = 0x98;
        public static uint GroupMode = 0x9C;
        public static uint skinColor = 0xA0;
        public static uint AvatarID = 0xA4;
        public static uint Social_Status = 0xA8;
        public static uint Workshop_MapName = 0xAC;
        public static uint HasElitePass = 0x171;
        public static uint LastLoginAt = 0x180;
        public static uint Role = 0x188;
        public static uint StreakWins = 0x1A4;
        public static uint BattleStyleID = 0x1E5;
        public static uint Membership_state = 0x1FC;
        public static uint EmulatorTag = 0x21C;
        public static uint cloth = 0xC4;

        // ===== BONES (liên quan đến skeleton của player) =====
        public static uint Head = 0x458;
        public static uint Hip = 0x45C;
        public static uint Neck = 0x460;
        public static uint LeftShoulder = 0x48C;
        public static uint RightShoulder = 0x490;
        public static uint LeftElbow = 0x4A0;
        public static uint RightElbow = 0x49C;
        public static uint LeftWrist = 0x498;
        public static uint RightWrist = 0x494;
        public static uint RightHand = 0x454;
        public static uint LeftHand = 0x484;
        public static uint Groin = 0x468;
        public static uint Root = 0x46C;
        public static uint RootBone = 0x470;
        public static uint RightAnkle = 0x478;
        public static uint LeftAnkle = 0x474;
        public static uint LeftFoot = 0x47C;
        public static uint RightFoot = 0x480;
    }
}
