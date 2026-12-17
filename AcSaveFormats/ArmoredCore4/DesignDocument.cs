using Edoke.IO;
using System;
using System.Collections.Generic;
using System.IO;

namespace AcSaveFormats.ArmoredCore4
{
    public class DesignDocument
    {
        #region Constants

        public const int ReservedDesignCount = 128;
        private const int FileSizeShiftJIS = 993284;
        private const int FileSizePs3UTF16 = 1005572;
        private const int FileSizeXbox360UTF16 = 1005576;

        #endregion

        #region Properties

        public ushort Unk00 { get; set; }
        public ushort XboxUnk02 { get; set; }
        public ushort Ps3Unk02 { get; set; }
        public ushort Unk06 { get; set; }
        public List<Design> Designs { get; set; }
        public bool IsUtf16 { get; set; }
        public bool IsXbox360 { get; set; }

        #endregion

        #region Constructors

        public DesignDocument()
        {
            IsUtf16 = true;
            IsXbox360 = false;
            Unk00 = 400;
            XboxUnk02 = 0;
            Ps3Unk02 = 1;
            Unk06 = 2048;
            Designs = [];
        }

        internal DesignDocument(BinaryStreamReader br, bool utf16, bool xbox)
        {
            IsUtf16 = utf16;
            IsXbox360 = xbox;

            ushort designCount;
            if (IsXbox360)
            {
                Unk00 = br.ReadUInt16();
                XboxUnk02 = br.ReadUInt16(); // This may not be the same value on PS3
                designCount = br.ReadUInt16();
                Unk06 = br.ReadUInt16();
            }
            else
            {
                designCount = br.ReadUInt16();
                Ps3Unk02 = br.ReadUInt16(); // This may not be the same value on Xbox 360
            }

            if (designCount > ReservedDesignCount)
                throw new InvalidDataException($"Invalid design count: {designCount}; Max: {ReservedDesignCount}");

            Designs = new List<Design>(designCount);
            for (int i = 0; i < designCount; i++)
            {
                Designs.Add(new Design(br, utf16));
            }
        }

        #endregion

        #region Read

        public static DesignDocument Read(string path)
        {
            using var br = new BinaryStreamReader(path, true);
            return new DesignDocument(br, br.Length >= FileSizePs3UTF16, br.Length == FileSizeXbox360UTF16);
        }

        public static DesignDocument Read(string path, bool utf16, bool xbox)
        {
            using var br = new BinaryStreamReader(path, true);
            return new DesignDocument(br, utf16, xbox);
        }

        public static DesignDocument Read(byte[] bytes)
        {
            using var br = new BinaryStreamReader(bytes, true);
            return new DesignDocument(br, br.Length >= FileSizePs3UTF16, br.Length == FileSizeXbox360UTF16);
        }

        public static DesignDocument Read(byte[] bytes, bool utf16, bool xbox)
        {
            using var br = new BinaryStreamReader(bytes, true);
            return new DesignDocument(br, utf16, xbox);
        }

        #endregion

        #region Write

        internal void Write(BinaryStreamWriter bw, bool utf16, bool xbox)
        {
            if (Designs.Count > ReservedDesignCount)
                throw new InvalidOperationException($"Invalid design count: {Designs.Count}; Max: {ReservedDesignCount}");

            if (xbox)
            {
                bw.WriteUInt16(Unk00);
                bw.WriteUInt16(XboxUnk02);
                bw.WriteUInt16((ushort)Designs.Count);
                bw.WriteUInt16(Unk06);
            }
            else
            {
                bw.WriteUInt16((ushort)Designs.Count);
                bw.WriteUInt16(Ps3Unk02);
            }
            
            for (int i = 0; i < Designs.Count; i++)
            {
                Designs[i].Write(bw, utf16);
            }

            // Write unused design space
            int remaining = ReservedDesignCount - Designs.Count;
            if (remaining > 0)
            {
                int designSize = utf16 ? Design.FileSizeUTF16 : Design.FileSizeShiftJIS;
                bw.WritePattern(designSize * remaining, 0);
            }
        }

        public void Write(string path)
        {
            using var bw = new BinaryStreamWriter(path, true);
            Write(bw, IsUtf16, IsXbox360);
        }

        public void Write(string path, bool utf16, bool xbox)
        {
            using var bw = new BinaryStreamWriter(path, true);
            Write(bw, utf16, xbox);
        }

        public byte[] Write()
        {
            var bw = new BinaryStreamWriter(true);
            Write(bw, IsUtf16, IsXbox360);
            return bw.FinishBytes();
        }

        public byte[] Write(bool utf16, bool xbox)
        {
            var bw = new BinaryStreamWriter(true);
            Write(bw, utf16, xbox);
            return bw.FinishBytes();
        }

        #endregion
    }
}
