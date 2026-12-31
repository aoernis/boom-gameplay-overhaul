using System.IO;

namespace ManagedDoom
{
    /// <summary>API missing from Unity's runtime (netstandard2.1) that managed-doom relies on.</summary>
    internal static class Compat
    {
        public static void ReadExactly(this Stream stream, byte[] buffer)
        {
            var offset = 0;
            while (offset < buffer.Length)
            {
                var read = stream.Read(buffer, offset, buffer.Length - offset);
                if (read == 0)
                {
                    throw new EndOfStreamException();
                }
                offset += read;
            }
        }
    }
}
