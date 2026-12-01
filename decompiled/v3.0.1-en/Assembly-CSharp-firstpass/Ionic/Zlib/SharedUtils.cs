using System;
using System.IO;
using System.Text;

namespace Ionic.Zlib
{
	// Token: 0x020002C6 RID: 710
	internal class SharedUtils
	{
		// Token: 0x0600105C RID: 4188 RVA: 0x00042DF0 File Offset: 0x00040FF0
		public static int URShift(int number, int bits)
		{
			return (int)((uint)number >> bits);
		}

		// Token: 0x0600105D RID: 4189 RVA: 0x00042DF8 File Offset: 0x00040FF8
		public static int ReadInput(TextReader sourceTextReader, byte[] target, int start, int count)
		{
			if (target.Length == 0)
			{
				return 0;
			}
			char[] array = new char[target.Length];
			int num = sourceTextReader.Read(array, start, count);
			if (num == 0)
			{
				return -1;
			}
			for (int i = start; i < start + num; i++)
			{
				target[i] = (byte)array[i];
			}
			return num;
		}

		// Token: 0x0600105E RID: 4190 RVA: 0x00042E48 File Offset: 0x00041048
		internal static byte[] ToByteArray(string sourceString)
		{
			return Encoding.UTF8.GetBytes(sourceString);
		}

		// Token: 0x0600105F RID: 4191 RVA: 0x00042E58 File Offset: 0x00041058
		internal static char[] ToCharArray(byte[] byteArray)
		{
			return Encoding.UTF8.GetChars(byteArray);
		}
	}
}
