using AcSaveFormats.ArmoredCore4.Options;
using Edoke.IO;
using System;

namespace AcSaveFormats.ArmoredCore4
{
    public class OptionsSettings
    {
        #region Constants

        internal const int FileSizePs3 = 62;

        public const byte MaxVibration = 100;
        public const byte MaxBrightness = 80;
        public const byte MaxVolume = 80;

        #endregion

        #region Properties

        public byte ControlType { get; set; }
        public KeySet KeysRegularA { get; set; }
        public KeySet KeysRegularB { get; set; }
        public AutoOptionFlags AutoFlags { get; set; }
        public byte[] Unk1 { get; private set; }
        public byte Brightness { get; set; }
        public byte Unk2 { get; set; }
        public byte VolumeMusic { get; set; }
        public byte VolumeEffects { get; set; }
        public byte VolumeVoice { get; set; }
        public byte Unk3 { get; set; }
        public byte Unk4 { get; set; }
        public byte Unk5 { get; set; }
        public int Unk6 { get; set; }
        public string Regulation { get; set; }
        public bool IsXbox360 { get; set; }

        #endregion

        #region Constructors

        public OptionsSettings()
        {
            IsXbox360 = false;
            ControlType = 0;
            KeysRegularA = KeySet.CreateDefaultRegularA();
            KeysRegularB = KeySet.CreateDefaultRegularB();
            AutoFlags = AutoOptionFlags.AutoSighting | AutoOptionFlags.AutoBoost | AutoOptionFlags.AutoSwitch;
            Unk1 = new byte[31];
            Brightness = 50;
            VolumeMusic = 80;
            VolumeEffects = 80;
            VolumeVoice = 80;
            Unk3 = 100;
            Unk4 = 128;
            Unk5 = 16;
            Unk6 = 0x7024F7F0;
            Regulation = "ver100"; // 16 bytes (including null terminator)
        }

        internal OptionsSettings(BinaryStreamReader br, bool xbox)
        {
            IsXbox360 = xbox;

            if (!xbox)
            {
                ControlType = br.ReadByte();
            }

            KeysRegularA = new KeySet(br, xbox);
            KeysRegularB = new KeySet(br, xbox);
            AutoFlags = (AutoOptionFlags)br.ReadByte();

            if (xbox)
            {
                Unk1 = br.ReadBytes(31);
            }
            else
            {
                Unk1 = new byte[31];
            }

            Brightness = br.ReadByte();
            Unk2 = br.ReadByte();
            VolumeMusic = br.ReadByte();
            VolumeEffects = br.ReadByte();
            VolumeVoice = br.ReadByte();
            Unk3 = br.ReadByte();

            if (xbox)
            {
                Unk4 = br.ReadByte();
                Unk5 = br.ReadByte();
                Unk6 = br.ReadInt32();
            }

            Regulation = br.ReadShiftJIS(16);
        }

        #endregion

        #region Read

        public static OptionsSettings Read(string path)
        {
            using var br = new BinaryStreamReader(path, true);
            return new OptionsSettings(br, false);
        }

        public static OptionsSettings Read(byte[] bytes)
        {
            using var br = new BinaryStreamReader(bytes, true);
            return new OptionsSettings(br, br.Length > FileSizePs3);
        }

        public static OptionsSettings Read(string path, bool xbox)
        {
            using var br = new BinaryStreamReader(path, true);
            return new OptionsSettings(br, xbox);
        }

        public static OptionsSettings Read(byte[] bytes, bool xbox)
        {
            using var br = new BinaryStreamReader(bytes, true);
            return new OptionsSettings(br, xbox);
        }

        #endregion

        #region Write

        internal void Write(BinaryStreamWriter bw, bool xbox)
        {
            if (!xbox)
            {
                bw.WriteByte(ControlType);
            }

            KeysRegularA.Write(bw, xbox);
            KeysRegularB.Write(bw, xbox);
            bw.WriteByte((byte)AutoFlags);

            if (xbox)
            {
                bw.WriteBytes(Unk1);
            }

            bw.WriteByte(Brightness);
            bw.WriteByte(Unk2);
            bw.WriteByte(VolumeMusic);
            bw.WriteByte(VolumeEffects);
            bw.WriteByte(VolumeVoice);
            bw.WriteByte(Unk3);

            if (xbox)
            {
                bw.WriteByte(Unk4);
                bw.WriteByte(Unk5);
                bw.WriteInt32(Unk6);
            }

            bw.WriteShiftJIS(Regulation, 16, 0);
        }

        public void Write(string path)
        {
            using var bw = new BinaryStreamWriter(path, true);
            Write(bw, IsXbox360);
        }

        public byte[] Write()
        {
            var bw = new BinaryStreamWriter(true);
            Write(bw, IsXbox360);
            return bw.FinishBytes();
        }

        public void Write(string path, bool xbox)
        {
            using var bw = new BinaryStreamWriter(path, true);
            Write(bw, xbox);
        }

        public byte[] Write(bool xbox)
        {
            var bw = new BinaryStreamWriter(true);
            Write(bw, xbox);
            return bw.FinishBytes();
        }

        #endregion

        #region Enums

        [Flags]
        public enum AutoOptionFlags : byte
        {
            None = 0,
            AutoSighting = 1 << 7,
            AutoBoost = 1 << 6,
            AutoSwitch = 1 << 5
        }

        #endregion
    }
}
