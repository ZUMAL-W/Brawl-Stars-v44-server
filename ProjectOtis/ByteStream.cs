using System;
using System.Buffers.Binary;
using System.Text;

namespace ProjectOtis;

public class ByteStream
{
    // TG: @ApkServerBS
    public byte[] buffer;
    public int length;
    public int offset;
    public int bitOffset;

    public ByteStream(byte[] buffer, int length)
    {
        ArgumentNullException.ThrowIfNull(buffer);

        if (length < 0 || length > buffer.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(length));
        }

        this.buffer = buffer;
        this.length = length;
        offset = 0;
        bitOffset = 0;
    }

    public ByteStream()
    {
        buffer = new byte[256];
        length = 0;
        offset = 0;
        bitOffset = 0;
    }

    private void CheckRead(int count)
    {
        if (count < 0 || offset < 0 || offset > length - count)
        {
            throw new InvalidOperationException("Not enough data in stream");
        }
    }

    private void EnsureCapacity(int count)
    {
        if (count < 0 || offset < 0 || offset > int.MaxValue - count)
        {
            throw new ArgumentOutOfRangeException(nameof(count));
        }

        int requiredLength = offset + count;
        if (requiredLength > buffer.Length)
        {
            int newSize = Math.Max(buffer.Length * 2, requiredLength);
            byte[] newBuffer = new byte[newSize];
            Buffer.BlockCopy(buffer, 0, newBuffer, 0, length);
            buffer = newBuffer;
        }

        if (requiredLength > length)
        {
            length = requiredLength;
        }
    }

    public byte ReadByte()
    {
        bitOffset = 0;
        CheckRead(1);
        return buffer[offset++];
    }

    public short ReadShort()
    {
        bitOffset = 0;
        CheckRead(2);
        short value = BinaryPrimitives.ReadInt16BigEndian(buffer.AsSpan(offset, 2));
        offset += 2;
        return value;
    }

    public int ReadInt()
    {
        bitOffset = 0;
        CheckRead(4);
        int value = BinaryPrimitives.ReadInt32BigEndian(buffer.AsSpan(offset, 4));
        offset += 4;
        return value;
    }

    public long ReadLong()
    {
        bitOffset = 0;
        CheckRead(8);
        long value = BinaryPrimitives.ReadInt64BigEndian(buffer.AsSpan(offset, 8));
        offset += 8;
        return value;
    }

    public void WriteByte(byte value)
    {
        bitOffset = 0;
        EnsureCapacity(1);
        buffer[offset++] = value;
    }

    public void WriteShort(short value)
    {
        bitOffset = 0;
        EnsureCapacity(2);
        BinaryPrimitives.WriteInt16BigEndian(buffer.AsSpan(offset, 2), value);
        offset += 2;
    }

    public void WriteInt(int value)
    {
        bitOffset = 0;
        EnsureCapacity(4);
        BinaryPrimitives.WriteInt32BigEndian(buffer.AsSpan(offset, 4), value);
        offset += 4;
    }

    public void WriteLong(long value)
    {
        bitOffset = 0;
        EnsureCapacity(8);
        BinaryPrimitives.WriteInt64BigEndian(buffer.AsSpan(offset, 8), value);
        offset += 8;
    }

    public void WriteString(string? text)
    {
        if (text == null)
        {
            WriteInt(-1);
            return;
        }

        byte[] bytes = Encoding.UTF8.GetBytes(text);
        WriteInt(bytes.Length);
        WriteBytesCore(bytes);
    }

    public string? ReadString()
    {
        int stringLength = ReadInt();
        if (stringLength == -1)
        {
            return null;
        }

        if (stringLength < 0)
        {
            throw new ArgumentException("Invalid string length");
        }

        CheckRead(stringLength);
        string value = Encoding.UTF8.GetString(buffer, offset, stringLength);
        offset += stringLength;
        bitOffset = 0;
        return value;
    }

    public void WriteVint(int value)
    {
        bool negative = value < 0;
        int first = value & 0x3F;
        if (negative)
        {
            first |= 0x40;
        }

        int rest = value >> 6;
        bool more = negative ? rest != -1 : rest != 0;
        if (more)
        {
            first |= 0x80;
        }
        WriteByte((byte)first);

        while (more)
        {
            int next = rest & 0x7F;
            rest >>= 7;
            more = negative ? rest != -1 : rest != 0;
            if (more)
            {
                next |= 0x80;
            }
            WriteByte((byte)next);
        }
    }

    public int ReadVint()
    {
        byte first = ReadByte();
        bool sign = (first & 0x40) != 0;
        int value = first & 0x3F;
        int shift = 6;
        int bytesRead = 1;

        while ((first & 0x80) != 0)
        {
            if (++bytesRead > 5)
            {
                throw new InvalidOperationException("VInt is too long");
            }

            byte next = ReadByte();
            value += (next & 0x7F) << shift;
            shift += 7;
            first = next;
        }

        if (sign && shift < 32)
        {
            value |= -1 << shift;
        }

        return value;
    }

    public void WriteBoolean(bool value)
    {
        if (bitOffset == 0)
        {
            WriteByte(0);
        }

        if (value)
        {
            buffer[offset - 1] |= (byte)(1 << bitOffset);
        }

        bitOffset++;
        if (bitOffset == 8)
        {
            bitOffset = 0;
        }
    }

    public bool ReadBoolean()
    {
        if (bitOffset == 0)
        {
            ReadByte();
        }

        if (offset == 0)
        {
            throw new InvalidOperationException("No byte available for boolean");
        }

        bool value = (buffer[offset - 1] & (1 << bitOffset)) != 0;
        bitOffset++;
        if (bitOffset == 8)
        {
            bitOffset = 0;
        }

        return value;
    }

    public void WriteBytes(byte[]? data)
    {
        if (data == null)
        {
            WriteInt(-1);
            return;
        }

        WriteInt(data.Length);
        WriteBytesCore(data);
    }

    private void WriteBytesCore(byte[] data)
    {
        bitOffset = 0;
        EnsureCapacity(data.Length);
        Buffer.BlockCopy(data, 0, buffer, offset, data.Length);
        offset += data.Length;
    }

    public byte[]? ReadBytes()
    {
        int dataLength = ReadInt();
        if (dataLength == -1)
        {
            return null;
        }

        if (dataLength < 0)
        {
            throw new ArgumentException("Invalid byte array length");
        }

        CheckRead(dataLength);
        byte[] data = new byte[dataLength];
        Buffer.BlockCopy(buffer, offset, data, 0, dataLength);
        offset += dataLength;
        bitOffset = 0;
        return data;
    }

    public byte[] ToArray()
    {
        byte[] result = new byte[length];
        Buffer.BlockCopy(buffer, 0, result, 0, length);
        return result;
    }

    public int ReadDataReference()
    {
        int classId = ReadVint();
        if (classId <= 0)
        {
            return 0;
        }

        int instanceId = ReadVint();
        return classId * 1000000 + instanceId;
    }

    public void WriteDataReference(int globalId)
    {
        if (globalId <= 0)
        {
            WriteVint(0);
            return;
        }

        WriteVint(globalId / 1000000);
        WriteVint(globalId % 1000000);
    }
    public void WriteDataReference(int classId, int instanceId)
    {
        WriteVint(classId);
        WriteVint(instanceId);
    }

    public void WriteVlong(long value)
    {
        if (value < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(value), "Negative VLong values are not supported");
        }

        int first = (int)(value >> 32);
        int second = (int)value;
        WriteVint(first);
        WriteVint(second);
    }

    public long ReadVlong()
    {
        int first = ReadVint();
        int second = ReadVint();
        return ((long)first << 32) | (uint)second;
    }
    public void WriteInt24(int value)
    {
        bitOffset = 0;
        EnsureCapacity(3);
        buffer[offset++] = (byte)(value >> 16);
        buffer[offset++] = (byte)(value >> 8);
        buffer[offset++] = (byte)value;
    }
    public int ReadInt24()
    {
        bitOffset = 0;
        CheckRead(3);
        int value = (buffer[offset++] << 16) | (buffer[offset++] << 8) | buffer[offset++];
        return value;
    }
}
