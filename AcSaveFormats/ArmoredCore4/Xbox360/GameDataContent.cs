using Edoke.IO;
using static AcSaveFormats.ArmoredCore4.PlayerData;

namespace AcSaveFormats.ArmoredCore4.Xbox360
{
    public class GameDataContent
    {
        #region Properties

        public int Index { get; set; }
        public string LynxName { get; set; }
        public string AcName { get; set; }
        public byte[] UnkA4 { get; private set; }
        public TotalRank Rank { get; set; }
        public byte Complete { get; set; }
        public byte Unk106 { get; set; }
        public byte Unk107 { get; set; }
        public int Coam { get; set; }
        public float PlayTimeSeconds { get; set; }

        #endregion

        #region Constructors

        public GameDataContent()
        {
            Index = 0;
            LynxName = DefaultLynxName;
            AcName = DefaultAcName;

            // Seems to be null
            UnkA4 = new byte[96];
            Rank = TotalRank.None;
            Complete = 0;
            Unk106 = 244;
            Unk107 = 129;
            Coam = IndependentStartingCoam;
            PlayTimeSeconds = 0.0f;
        }

        internal GameDataContent(BinaryStreamReader br)
        {
            Index = br.ReadInt32();
            LynxName = br.ReadUTF16BigEndian(32);
            AcName = br.ReadUTF16BigEndian(48);
            UnkA4 = br.ReadBytes(96);
            Rank = br.ReadEnumSByte<TotalRank>();
            Complete = br.ReadByte();
            Unk106 = br.ReadByte();
            Unk107 = br.ReadByte();
            Coam = br.ReadInt32();
            PlayTimeSeconds = br.ReadSingle();
        }

        #endregion

        #region Read

        public static GameDataContent Read(string path)
        {
            using var br = new BinaryStreamReader(path, true);
            return new GameDataContent(br);
        }

        public static GameDataContent Read(byte[] bytes)
        {
            using var br = new BinaryStreamReader(bytes, true);
            return new GameDataContent(br);
        }

        #endregion

        #region Write

        internal void Write(BinaryStreamWriter bw)
        {
            bw.WriteInt32(Index);
            bw.WriteUTF16BigEndian(LynxName, 32 * 2, 0);
            bw.WriteUTF16BigEndian(AcName, 48 * 2, 0);
            bw.WriteBytes(UnkA4);
            bw.WriteSByte((sbyte)Rank);
            bw.WriteByte(Complete);
            bw.WriteByte(Unk106);
            bw.WriteByte(Unk107);
            bw.WriteInt32(Coam);
            bw.WriteSingle(PlayTimeSeconds);
        }

        public void Write(string path)
        {
            using var bw = new BinaryStreamWriter(path, true);
            Write(bw);
        }

        public byte[] Write()
        {
            var bw = new BinaryStreamWriter(true);
            Write(bw);
            return bw.FinishBytes();
        }

        #endregion
    }
}
