using System;
using System.Collections.Generic;
using System.Text;

namespace TISecondLab
{
    public class LFSR
    {
        private uint register;
        private readonly int degree = 23;
        private readonly uint mask;
        private readonly int[] taps = { 22, 4 };

        public LFSR(uint initialState)
        {
            mask = (1u << degree) - 1;
            register = initialState & mask;

            if (register == 0)
                register = 1;
        }

        public byte GetNextBit()
        {
            byte outputBit = (byte)((register >> (degree - 1)) & 1);

            uint feedback = 0;
            foreach (int tap in taps)
            {
                feedback ^= (register >> tap) & 1;
            }

            register = (register << 1) & mask;

            register |= feedback;

            return outputBit;
        }

        public byte GetNextByte()
        {
            byte result = 0;
            for (int i = 0; i < 8; i++)
            {
                result = (byte)((result << 1) | GetNextBit());
            }
            return result;
        }

        public byte[] GenerateKeyStream(int length)
        {
            byte[] keyStream = new byte[length];
            for (int i = 0; i < length; i++)
            {
                keyStream[i] = GetNextByte();
            }
            return keyStream;
        }

        public void Reset(uint initialState)
        {
            register = initialState & mask;
            if (register == 0)
                register = 1;
        }

        public static byte[] ProcessData(byte[] data, uint initialState)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            LFSR lfsr = new LFSR(initialState);
            byte[] result = new byte[data.Length];

            for (int i = 0; i < data.Length; i++)
            {
                result[i] = (byte)(data[i] ^ lfsr.GetNextByte());
            }

            return result;
        }

        public static byte[] ProcessDataWithKeyStream(byte[] data, uint initialState, out string keyStream)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            LFSR lfsr = new LFSR(initialState);
            byte[] result = new byte[data.Length];
            StringBuilder keyBits = new StringBuilder();

            for (int i = 0; i < data.Length; i++)
            {
                byte keyByte = lfsr.GetNextByte();
                result[i] = (byte)(data[i] ^ keyByte);
                keyBits.Append(Convert.ToString(keyByte, 2).PadLeft(8, '0'));
            }

            keyStream = keyBits.ToString();
            return result;
        }
    }
}