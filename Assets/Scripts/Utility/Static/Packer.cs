using PurrNet.Packing;
using UnityEngine;

public static class Packer
{
    public static byte[] PackToBytes<T>(in T value)
    {
        using var packer = BitPackerPool.Get();

        Packer<T>.Write(packer, value);

        int bitCount = packer.positionInBits;
        int byteCount = (bitCount + 7) / 8;

        var bytes = new byte[byteCount];
        packer.ResetPositionAndMode(true); // switch to read mode at start
        for (int i = 0; i < byteCount; i++)
            bytes[i] = (byte)packer.ReadBits(8);

        return bytes;
    }

    public static T UnpackFromBytes<T>(byte[] bytes)
    {
        using var packer = BitPackerPool.Get();

        for (int i = 0; i < bytes.Length; i++)
            packer.WriteBits(bytes[i], 8);

        packer.ResetPositionAndMode(true);

        var value = default(T);
        Packer<T>.Read(packer, ref value);
        return value;
    }
}
