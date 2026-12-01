using System;
using System.Text;

namespace Org.BouncyCastle.Utilities
{
	// Token: 0x02000227 RID: 551
	public abstract class Strings
	{
		// Token: 0x06000E3B RID: 3643 RVA: 0x0004F3B8 File Offset: 0x0004D5B8
		public static string FromByteArray(byte[] bs)
		{
			char[] array = new char[bs.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Convert.ToChar(bs[i]);
			}
			return new string(array);
		}

		// Token: 0x06000E3C RID: 3644 RVA: 0x0004F3F4 File Offset: 0x0004D5F4
		public static byte[] ToByteArray(string s)
		{
			byte[] array = new byte[s.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Convert.ToByte(s[i]);
			}
			return array;
		}

		// Token: 0x06000E3D RID: 3645 RVA: 0x0004F434 File Offset: 0x0004D634
		public static string FromAsciiByteArray(byte[] bytes)
		{
			return Encoding.ASCII.GetString(bytes, 0, bytes.Length);
		}

		// Token: 0x06000E3E RID: 3646 RVA: 0x0004F448 File Offset: 0x0004D648
		public static byte[] ToAsciiByteArray(string s)
		{
			return Encoding.ASCII.GetBytes(s);
		}
	}
}
