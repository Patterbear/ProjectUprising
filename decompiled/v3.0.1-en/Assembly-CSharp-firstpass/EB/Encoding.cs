using System;
using System.Text;

namespace EB
{
	// Token: 0x02000357 RID: 855
	public static class Encoding
	{
		// Token: 0x06001500 RID: 5376 RVA: 0x00056748 File Offset: 0x00054948
		public static byte[] GetBytes(string str)
		{
			return Encoding._encoding.GetBytes(str ?? string.Empty);
		}

		// Token: 0x06001501 RID: 5377 RVA: 0x00056764 File Offset: 0x00054964
		public static string GetString(byte[] bytes)
		{
			return Encoding._encoding.GetString(bytes);
		}

		// Token: 0x06001502 RID: 5378 RVA: 0x00056774 File Offset: 0x00054974
		public static string GetString(Buffer buffer)
		{
			ArraySegment<byte> arraySegment = buffer.ToArraySegment(true);
			return Encoding.GetString(arraySegment.Array, arraySegment.Offset, arraySegment.Count);
		}

		// Token: 0x06001503 RID: 5379 RVA: 0x000567A4 File Offset: 0x000549A4
		public static string GetString(byte[] bytes, int offset, int count)
		{
			return Encoding._encoding.GetString(bytes, offset, count);
		}

		// Token: 0x06001504 RID: 5380 RVA: 0x000567B4 File Offset: 0x000549B4
		public static string ToBase64String(string buffer)
		{
			return Convert.ToBase64String(Encoding.GetBytes(buffer));
		}

		// Token: 0x06001505 RID: 5381 RVA: 0x000567C4 File Offset: 0x000549C4
		public static string ToBase64String(byte[] bytes)
		{
			return Convert.ToBase64String(bytes);
		}

		// Token: 0x06001506 RID: 5382 RVA: 0x000567CC File Offset: 0x000549CC
		public static byte[] FromBase64String(string base64)
		{
			return Convert.FromBase64String(base64);
		}

		// Token: 0x06001507 RID: 5383 RVA: 0x000567D4 File Offset: 0x000549D4
		public static string ToBase64Url(byte[] data)
		{
			string text = Convert.ToBase64String(data);
			text = text.Replace("=", string.Empty);
			text = text.Replace("+", "-");
			return text.Replace("/", "_");
		}

		// Token: 0x06001508 RID: 5384 RVA: 0x0005681C File Offset: 0x00054A1C
		public static string ToBase64Url(string data)
		{
			return Encoding.ToBase64Url(Encoding.GetBytes(data));
		}

		// Token: 0x06001509 RID: 5385 RVA: 0x0005682C File Offset: 0x00054A2C
		public static byte[] BytesFromBase64Url(string base64Url)
		{
			string text = base64Url.Replace("-", "+");
			text = text.Replace("_", "/");
			while (text.Length % 4 != 0)
			{
				text += '=';
			}
			return Convert.FromBase64String(text);
		}

		// Token: 0x0600150A RID: 5386 RVA: 0x00056884 File Offset: 0x00054A84
		public static string StringFromBase64Url(string base64Url)
		{
			return Encoding.GetString(Encoding.BytesFromBase64Url(base64Url));
		}

		// Token: 0x0600150B RID: 5387 RVA: 0x00056894 File Offset: 0x00054A94
		public static byte[] FromHexString(string str)
		{
			str = str.Replace(" ", string.Empty);
			if ((str.Length & 1) != 0)
			{
				throw new Exception("str must be even length");
			}
			int num = str.Length / 2;
			byte[] array = new byte[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = Convert.ToByte(str.Substring(i * 2, 2), 16);
			}
			return array;
		}

		// Token: 0x0600150C RID: 5388 RVA: 0x00056904 File Offset: 0x00054B04
		public static string ToHexString(byte[] bytes, int spacing = 0)
		{
			return Encoding.ToHexString(bytes, 0, bytes.Length, spacing);
		}

		// Token: 0x0600150D RID: 5389 RVA: 0x00056914 File Offset: 0x00054B14
		public static string ToHexString(byte[] bytes, int offset, int count, int spacing = 0)
		{
			StringBuilder stringBuilder = StringBuilderPool.Acquire();
			string text = string.Empty;
			for (int i = 0; i < spacing; i++)
			{
				text += " ";
			}
			for (int j = 0; j < count; j++)
			{
				stringBuilder.AppendFormat("{0:X2}", bytes[offset + j]);
				stringBuilder.Append(text);
			}
			return StringBuilderPool.ReleaseAndReturn(stringBuilder);
		}

		// Token: 0x04000DA8 RID: 3496
		private static Encoding _encoding = Encoding.UTF8;
	}
}
