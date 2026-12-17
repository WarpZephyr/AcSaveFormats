using Edoke.IO;

namespace AcSaveFormats.ArmoredCore4.Options
{
    public class KeySet
    {
        #region Properties

        public Key Forward { get; set; }
        public Key Backward { get; set; }
        public Key Right { get; set; }
        public Key Left { get; set; }
        public Key LookRight { get; set; }
        public Key LookLeft { get; set; }
        public Key LookUp { get; set; }
        public Key LookDown { get; set; }
        public Key ResetView { get; set; }
        public Key LockOn { get; set; }
        public Key Boost { get; set; }
        public Key OverBoost { get; set; }
        public Key QuickBoost { get; set; }
        public Key UseRight { get; set; }
        public Key UseLeft { get; set; }
        public Key UseShoulder { get; set; }
        public Key SwitchRight { get; set; }
        public Key SwitchLeft { get; set; }
        public Key Pause { get; set; }
        public Key UnkKey20 { get; set; }
        public Key UnkKey21 { get; set; }
        public Key UnkKey22 { get; set; }
        public Key UnkKey23 { get; set; }
        public Key UnkKey24 { get; set; }
        public bool IsXbox360 { get; set; }

        #endregion

        #region Constructors

        public KeySet()
        {
            IsXbox360 = false;

            // Regular A Configuration
            Forward = Key.LeftStickUpArrow;
            Backward = Key.LeftStickDownArrow;
            Right = Key.LeftStickRightArrow;
            Left = Key.LeftStickLeftArrow;
            LookRight = Key.RightStickRightArrow;
            LookLeft = Key.RightStickLeftArrow;
            LookUp = Key.RightStickUpArrow;
            LookDown = Key.RightStickDownArrow;
            ResetView = Key.R3;
            LockOn = Key.L3;
            Boost = Key.L2;
            OverBoost = Key.Triangle;
            QuickBoost = Key.R2;
            UseRight = Key.X;
            UseLeft = Key.Square;
            UseShoulder = Key.Circle;
            SwitchRight = Key.R1;
            SwitchLeft = Key.L1;
            Pause = Key.Start;
            UnkKey20 = Key.LeftStickUpArrow;
            UnkKey21 = Key.LeftStickUpArrow;
            UnkKey22 = Key.LeftStickUpArrow;
            UnkKey23 = Key.LeftStickUpArrow;
            UnkKey24 = Key.LeftStickUpArrow;
        }

        internal KeySet(BinaryStreamReader br, bool xbox)
        {
            IsXbox360 = xbox;
            Forward = br.ReadEnumByte<Key>();
            Backward = br.ReadEnumByte<Key>();
            Right = br.ReadEnumByte<Key>();
            Left = br.ReadEnumByte<Key>();
            LookRight = br.ReadEnumByte<Key>();
            LookLeft = br.ReadEnumByte<Key>();
            LookUp = br.ReadEnumByte<Key>();
            LookDown = br.ReadEnumByte<Key>();
            ResetView = br.ReadEnumByte<Key>();
            LockOn = br.ReadEnumByte<Key>();
            Boost = br.ReadEnumByte<Key>();
            OverBoost = br.ReadEnumByte<Key>();
            QuickBoost = br.ReadEnumByte<Key>();
            UseRight = br.ReadEnumByte<Key>();
            UseLeft = br.ReadEnumByte<Key>();
            UseShoulder = br.ReadEnumByte<Key>();
            SwitchRight = br.ReadEnumByte<Key>();
            SwitchLeft = br.ReadEnumByte<Key>();
            Pause = br.ReadEnumByte<Key>();

            if (xbox)
            {
                UnkKey20 = br.ReadEnumByte<Key>();
                UnkKey21 = br.ReadEnumByte<Key>();
                UnkKey22 = br.ReadEnumByte<Key>();
                UnkKey23 = br.ReadEnumByte<Key>();
                UnkKey24 = br.ReadEnumByte<Key>();
            }
        }

        #endregion

        #region Write

        internal void Write(BinaryStreamWriter bw, bool xbox)
        {
            bw.WriteByte((byte)Forward);
            bw.WriteByte((byte)Backward);
            bw.WriteByte((byte)Right);
            bw.WriteByte((byte)Left);
            bw.WriteByte((byte)LookRight);
            bw.WriteByte((byte)LookLeft);
            bw.WriteByte((byte)LookUp);
            bw.WriteByte((byte)LookDown);
            bw.WriteByte((byte)ResetView);
            bw.WriteByte((byte)LockOn);
            bw.WriteByte((byte)Boost);
            bw.WriteByte((byte)OverBoost);
            bw.WriteByte((byte)QuickBoost);
            bw.WriteByte((byte)UseRight);
            bw.WriteByte((byte)UseLeft);
            bw.WriteByte((byte)UseShoulder);
            bw.WriteByte((byte)SwitchRight);
            bw.WriteByte((byte)SwitchLeft);
            bw.WriteByte((byte)Pause);

            if (xbox)
            {
                bw.WriteByte((byte)UnkKey20);
                bw.WriteByte((byte)UnkKey21);
                bw.WriteByte((byte)UnkKey22);
                bw.WriteByte((byte)UnkKey23);
                bw.WriteByte((byte)UnkKey24);
            }
        }

        #endregion

        #region Default Methods

        public static KeySet CreateDefaultRegularA()
        {
            KeySet keys = new()
            {
                Forward = Key.LeftStickUpArrow,
                Backward = Key.LeftStickDownArrow,
                Right = Key.LeftStickRightArrow,
                Left = Key.LeftStickLeftArrow,
                LookRight = Key.RightStickRightArrow,
                LookLeft = Key.RightStickLeftArrow,
                LookUp = Key.RightStickUpArrow,
                LookDown = Key.RightStickDownArrow,
                ResetView = Key.R3,
                LockOn = Key.L3,
                Boost = Key.L2,
                OverBoost = Key.Triangle,
                QuickBoost = Key.R2,
                UseRight = Key.X,
                UseLeft = Key.Square,
                UseShoulder = Key.Circle,
                SwitchRight = Key.R1,
                SwitchLeft = Key.L1,
                Pause = Key.Start,
                UnkKey20 = Key.LeftStickUpArrow,
                UnkKey21 = Key.LeftStickUpArrow,
                UnkKey22 = Key.LeftStickUpArrow,
                UnkKey23 = Key.LeftStickUpArrow,
                UnkKey24 = Key.LeftStickUpArrow
            };
            return keys;
        }

        public static KeySet CreateDefaultRegularB()
        {
            KeySet keys = new()
            {
                Forward = Key.LeftStickUpArrow,
                Backward = Key.LeftStickDownArrow,
                Right = Key.LeftStickRightArrow,
                Left = Key.LeftStickLeftArrow,
                LookRight = Key.RightStickRightArrow,
                LookLeft = Key.RightStickLeftArrow,
                LookUp = Key.RightStickUpArrow,
                LookDown = Key.RightStickDownArrow,
                ResetView = Key.R3,
                LockOn = Key.L3,
                Boost = Key.L2,
                OverBoost = Key.Triangle,
                QuickBoost = Key.R2,
                UseRight = Key.R1,
                UseLeft = Key.L1,
                UseShoulder = Key.Circle,
                SwitchRight = Key.X,
                SwitchLeft = Key.Square,
                Pause = Key.Start,
                UnkKey20 = Key.LeftStickUpArrow,
                UnkKey21 = Key.LeftStickUpArrow,
                UnkKey22 = Key.LeftStickUpArrow,
                UnkKey23 = Key.LeftStickUpArrow,
                UnkKey24 = Key.LeftStickUpArrow
            };
            return keys;
        }

        #endregion

        #region Enums

        public enum Key : byte
        {
            LeftStickUpArrow = 0,
            LeftStickDownArrow = 1,
            LeftStickRightArrow = 2,
            LeftStickLeftArrow = 3,
            RightStickUpArrow = 4,
            RightStickDownArrow = 5,
            RightStickRightArrow = 6,
            RightStickLeftArrow = 7,
            Circle = 8,
            Triangle = 9,
            Square = 10,
            X = 11,
            L1 = 12,
            L2 = 13,
            R1 = 14,
            R2 = 15,
            L3 = 16,
            R3 = 17,
            Select = 18,
            Start = 19,
            UpArrow = 20,
            DownArrow = 21,
            RightArrow = 22,
            LeftArrow = 23,
            Compound = 254,
            Unassigned = 255
        }

        #endregion
    }
}
