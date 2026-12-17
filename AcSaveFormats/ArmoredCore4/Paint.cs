using AcSaveFormats.ArmoredCore4.Colors;
using AcSaveFormats.ArmoredCore4.Emblems;
using Edoke.IO;
using System.Drawing;

namespace AcSaveFormats.ArmoredCore4
{
    /// <summary>
    /// Paint save data.
    /// </summary>
    public class Paint
    {
        #region Constants

        /// <summary>
        /// The PS3 version file size.
        /// </summary>
        internal const int FileSizePs3 = 8976;

        /// <summary>
        /// The Xbox 360 version file size.
        /// </summary>
        internal const int FileSizeXbox360 = 8980;

        /// <summary>
        /// The number of colorsets.
        /// </summary>
        public const int ColorSetCount = 4 * 4;

        /// <summary>
        /// The number of colors in the user palette.
        /// </summary>
        public const int PaletteCount = 3 * 12;

        /// <summary>
        /// The number of emblems.
        /// </summary>
        public const int EmblemCount = 64;

        #endregion

        #region Properties

        /// <summary>
        /// Unknown; Usually 0. Only appears for Xbox 360.
        /// </summary>
        public int Unk00 { get; set; }

        /// <summary>
        /// The user saved colorsets.
        /// </summary>
        public ColorSet[] ColorSets { get; private set; }

        /// <summary>
        /// The user saved color palette.
        /// </summary>
        public Color[] UserPalette { get; private set; }

        /// <summary>
        /// The user saved emblems.
        /// </summary>
        public Emblem[] Emblems { get; private set; }

        /// <summary>
        /// Whether or not the data is Xbox 360 formatted.
        /// </summary>
        public bool IsXbox360 { get; set; }

        #endregion

        #region Constructors

        /// <summary>
        /// Create a new <see cref="Paint"/>
        /// </summary>
        public Paint()
        {
            IsXbox360 = false;

            Unk00 = 0;
            ColorSets = new ColorSet[ColorSetCount];
            UserPalette = new Color[PaletteCount];
            Emblems = new Emblem[EmblemCount];
            for (int i = 0; i < EmblemCount; i++)
            {
                Emblems[i] = new Emblem();
            }
        }

        /// <summary>
        /// Read a <see cref="Paint"/> from a stream.
        /// </summary>
        /// <param name="br">The stream reader.</param>
        /// <param name="xbox">Whether or not the data is formatted for Xbox 360.</param>
        internal Paint(BinaryStreamReader br, bool xbox)
        {
            if (xbox)
            {
                Unk00 = br.ReadInt32();
            }

            ColorSets = new ColorSet[ColorSetCount];
            UserPalette = new Color[PaletteCount];
            Emblems = new Emblem[EmblemCount];

            for (int i = 0; i < ColorSetCount; i++)
            {
                ColorSets[i] = new ColorSet(br);
            }

            for (int i = 0; i < PaletteCount; i++)
            {
                UserPalette[i] = br.ReadRgba();
            }

            for (int i = 0; i < EmblemCount; i++)
            {
                Emblems[i] = new Emblem(br);
            }
        }

        #endregion

        #region Read

        /// <summary>
        /// Read a <see cref="Paint"/> from a file.
        /// </summary>
        /// <param name="path">The file path.</param>
        /// <returns>A new <see cref="Paint"/>.</returns>
        public static Paint Read(string path)
        {
            using var br = new BinaryStreamReader(path, true);
            return new Paint(br, br.Length >= FileSizeXbox360);
        }

        /// <summary>
        /// Read a <see cref="Paint"/> from a byte array.
        /// </summary>
        /// <param name="bytes">The byte array.</param>
        /// <returns>A new <see cref="Paint"/>.</returns>
        public static Paint Read(byte[] bytes)
        {
            using var br = new BinaryStreamReader(bytes, true);
            return new Paint(br, br.Length >= FileSizeXbox360);
        }

        /// <summary>
        /// Read a <see cref="Paint"/> from a file.
        /// </summary>
        /// <param name="path">The file path.</param>
        /// <param name="xbox">Whether or not the data is formatted for Xbox 360.</param>
        /// <returns>A new <see cref="Paint"/>.</returns>
        public static Paint Read(string path, bool xbox)
        {
            using var br = new BinaryStreamReader(path, true);
            return new Paint(br, xbox);
        }

        /// <summary>
        /// Read a <see cref="Paint"/> from a byte array.
        /// </summary>
        /// <param name="bytes">The byte array.</param>
        /// <param name="xbox">Whether or not the data is formatted for Xbox 360.</param>
        /// <returns>A new <see cref="Paint"/>.</returns>
        public static Paint Read(byte[] bytes, bool xbox)
        {
            using var br = new BinaryStreamReader(bytes, true);
            return new Paint(br, xbox);
        }

        #endregion

        #region Write

        /// <summary>
        /// Write a <see cref="Paint"/> to a stream.
        /// </summary>
        /// <param name="bw">The stream writer.</param>
        /// <param name="xbox">Whether or not to write the data Xbox 360 formatted.</param>
        internal void Write(BinaryStreamWriter bw, bool xbox)
        {
            if (xbox)
            {
                bw.WriteInt32(Unk00);
            }

            for (int i = 0; i < ColorSetCount; i++)
            {
                ColorSets[i].Write(bw);
            }

            for (int i = 0; i < PaletteCount; i++)
            {
                bw.WriteRgba(UserPalette[i]);
            }

            for (int i = 0; i < EmblemCount; i++)
            {
                Emblems[i].Write(bw);
            }
        }

        /// <summary>
        /// Write this <see cref="Paint"/> to a file.
        /// </summary>
        /// <param name="path">The file path.</param>
        public void Write(string path)
        {
            using var bw = new BinaryStreamWriter(path, true);
            Write(bw, IsXbox360);
        }

        /// <summary>
        /// Write this <see cref="Paint"/> to a byte array.
        /// </summary>
        /// <returns>A byte array.</returns>
        public byte[] Write()
        {
            var bw = new BinaryStreamWriter(true);
            Write(bw, IsXbox360);
            return bw.FinishBytes();
        }

        /// <summary>
        /// Write this <see cref="Paint"/> to a file.
        /// </summary>
        /// <param name="path">The file path.</param>
        /// <param name="xbox">Whether or not to write the data Xbox 360 formatted.</param>
        public void Write(string path, bool xbox)
        {
            using var bw = new BinaryStreamWriter(path, true);
            Write(bw, xbox);
        }

        /// <summary>
        /// Write this <see cref="Paint"/> to a byte array.
        /// </summary>
        /// <returns>A byte array.</returns>
        /// <param name="xbox">Whether or not to write the data Xbox 360 formatted.</param>
        public byte[] Write(bool xbox)
        {
            var bw = new BinaryStreamWriter(true);
            Write(bw, xbox);
            return bw.FinishBytes();
        }

        #endregion
    }
}
