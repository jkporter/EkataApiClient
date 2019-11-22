using System;
using System.Collections.Generic;
using System.Text;
using Dahomey.Cbor.Serialization;
using Dahomey.Cbor.Serialization.Converters;

namespace EkataClient
{
    public abstract class NullableConverter<T> : CborConverterBase<T?> where T: struct
    {
        public override T? Read(ref CborReader reader)
        {
            return reader.ReadNull() ? null : Read(ref reader);
        }

        public abstract T Write(ref CborReader writer);

        public override void Write(ref CborWriter writer, T? value)
        {
            if (value.HasValue)
                Write(ref writer, value.Value);
            else
                writer.WriteNull();
        }

        public abstract void Write(ref CborWriter writer, T value);
    }

    public class NullableInt32Converter : NullableConverter<int>
    {
        public override int Write(ref CborReader writer) => writer.ReadInt32();

        public override void Write(ref CborWriter writer, int value) => writer.WriteInt32(value);
    }

    public class NullableInt64Converter : NullableConverter<long>
    {
        public override long Write(ref CborReader writer) => writer.ReadInt64();

        public override void Write(ref CborWriter writer, long value) => writer.WriteInt64(value);
    }

    public class NullableBoolConverter : NullableConverter<bool>
    {
        public override bool Write(ref CborReader writer) => writer.ReadBoolean();

        public override void Write(ref CborWriter writer, bool value) => writer.WriteBoolean(value);
    }
}
