using System;
using System.IO;

namespace Org.BouncyCastle.Utilities.Encoders
{
	// Token: 0x0200021A RID: 538
	public sealed class Hex
	{
		// Token: 0x06000DF9 RID: 3577 RVA: 0x0004EC3C File Offset: 0x0004CE3C
		public static string ToHexString(byte[] data)
		{
			return Hex.ToHexString(data, 0, data.Length);
		}

		// Token: 0x06000DFA RID: 3578 RVA: 0x0004EC48 File Offset: 0x0004CE48
		public static string ToHexString(byte[] data, int off, int length)
		{
			byte[] bytes = Hex.Encode(data, off, length);
			return Strings.FromAsciiByteArray(bytes);
		}

		// Token: 0x06000DFB RID: 3579 RVA: 0x0004EC64 File Offset: 0x0004CE64
		public static byte[] Encode(byte[] data, int off, int length)
		{
			MemoryStream memoryStream = new MemoryStream(length * 2);
			Hex.encoder.Encode(data, off, length, memoryStream);
			return memoryStream.ToArray();
		}

		// Token: 0x06000DFC RID: 3580 RVA: 0x0004EC90 File Offset: 0x0004CE90
		public static byte[] Decode(string data)
		{
			MemoryStream memoryStream = new MemoryStream((data.Length + 1) / 2);
			Hex.encoder.DecodeString(data, memoryStream);
			return memoryStream.ToArray();
		}

		// Token: 0x04000980 RID: 2432
		private static readonly IEncoder encoder = new HexEncoder();
	}
}
