using System;
using System.IO;

namespace Org.BouncyCastle.Utilities.IO
{
	// Token: 0x02000223 RID: 547
	public sealed class Streams
	{
		// Token: 0x06000E28 RID: 3624 RVA: 0x0004F1D8 File Offset: 0x0004D3D8
		public static byte[] ReadAll(Stream inStr)
		{
			MemoryStream memoryStream = new MemoryStream();
			Streams.PipeAll(inStr, memoryStream);
			return memoryStream.ToArray();
		}

		// Token: 0x06000E29 RID: 3625 RVA: 0x0004F1F8 File Offset: 0x0004D3F8
		public static int ReadFully(Stream inStr, byte[] buf)
		{
			return Streams.ReadFully(inStr, buf, 0, buf.Length);
		}

		// Token: 0x06000E2A RID: 3626 RVA: 0x0004F208 File Offset: 0x0004D408
		public static int ReadFully(Stream inStr, byte[] buf, int off, int len)
		{
			int i;
			int num;
			for (i = 0; i < len; i += num)
			{
				num = inStr.Read(buf, off + i, len - i);
				if (num < 1)
				{
					break;
				}
			}
			return i;
		}

		// Token: 0x06000E2B RID: 3627 RVA: 0x0004F244 File Offset: 0x0004D444
		public static void PipeAll(Stream inStr, Stream outStr)
		{
			byte[] array = new byte[512];
			int count;
			while ((count = inStr.Read(array, 0, array.Length)) > 0)
			{
				outStr.Write(array, 0, count);
			}
		}

		// Token: 0x04000986 RID: 2438
		private const int BufferSize = 512;
	}
}
