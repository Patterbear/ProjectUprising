using System;

namespace Org.BouncyCastle.Utilities
{
	// Token: 0x02000214 RID: 532
	public abstract class Arrays
	{
		// Token: 0x06000DD7 RID: 3543 RVA: 0x0004E5B8 File Offset: 0x0004C7B8
		public static bool AreEqual(byte[] a, byte[] b)
		{
			return a == b || (a != null && b != null && Arrays.HaveSameContents(a, b));
		}

		// Token: 0x06000DD8 RID: 3544 RVA: 0x0004E5D8 File Offset: 0x0004C7D8
		public static bool ConstantTimeAreEqual(byte[] a, byte[] b)
		{
			int num = a.Length;
			if (num != b.Length)
			{
				return false;
			}
			int num2 = 0;
			while (num != 0)
			{
				num--;
				num2 |= (int)(a[num] ^ b[num]);
			}
			return num2 == 0;
		}

		// Token: 0x06000DD9 RID: 3545 RVA: 0x0004E614 File Offset: 0x0004C814
		public static bool AreEqual(int[] a, int[] b)
		{
			return a == b || (a != null && b != null && Arrays.HaveSameContents(a, b));
		}

		// Token: 0x06000DDA RID: 3546 RVA: 0x0004E634 File Offset: 0x0004C834
		[CLSCompliant(false)]
		public static bool AreEqual(uint[] a, uint[] b)
		{
			return a == b || (a != null && b != null && Arrays.HaveSameContents(a, b));
		}

		// Token: 0x06000DDB RID: 3547 RVA: 0x0004E654 File Offset: 0x0004C854
		private static bool HaveSameContents(byte[] a, byte[] b)
		{
			int num = a.Length;
			if (num != b.Length)
			{
				return false;
			}
			while (num != 0)
			{
				num--;
				if (a[num] != b[num])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000DDC RID: 3548 RVA: 0x0004E690 File Offset: 0x0004C890
		private static bool HaveSameContents(int[] a, int[] b)
		{
			int num = a.Length;
			if (num != b.Length)
			{
				return false;
			}
			while (num != 0)
			{
				num--;
				if (a[num] != b[num])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000DDD RID: 3549 RVA: 0x0004E6CC File Offset: 0x0004C8CC
		private static bool HaveSameContents(uint[] a, uint[] b)
		{
			int num = a.Length;
			if (num != b.Length)
			{
				return false;
			}
			while (num != 0)
			{
				num--;
				if (a[num] != b[num])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000DDE RID: 3550 RVA: 0x0004E708 File Offset: 0x0004C908
		public static int GetHashCode(byte[] data)
		{
			if (data == null)
			{
				return 0;
			}
			int num = data.Length;
			int num2 = num + 1;
			while (--num >= 0)
			{
				num2 *= 257;
				num2 ^= (int)data[num];
			}
			return num2;
		}

		// Token: 0x06000DDF RID: 3551 RVA: 0x0004E744 File Offset: 0x0004C944
		public static int GetHashCode(int[] data)
		{
			if (data == null)
			{
				return 0;
			}
			int num = data.Length;
			int num2 = num + 1;
			while (--num >= 0)
			{
				num2 *= 257;
				num2 ^= data[num];
			}
			return num2;
		}

		// Token: 0x06000DE0 RID: 3552 RVA: 0x0004E780 File Offset: 0x0004C980
		[CLSCompliant(false)]
		public static int GetHashCode(uint[] data, int off, int len)
		{
			if (data == null)
			{
				return 0;
			}
			int num = len;
			int num2 = num + 1;
			while (--num >= 0)
			{
				num2 *= 257;
				num2 ^= (int)data[off + num];
			}
			return num2;
		}

		// Token: 0x06000DE1 RID: 3553 RVA: 0x0004E7BC File Offset: 0x0004C9BC
		public static byte[] Clone(byte[] data)
		{
			return (data != null) ? ((byte[])data.Clone()) : null;
		}

		// Token: 0x06000DE2 RID: 3554 RVA: 0x0004E7D8 File Offset: 0x0004C9D8
		public static int[] Clone(int[] data)
		{
			return (data != null) ? ((int[])data.Clone()) : null;
		}

		// Token: 0x06000DE3 RID: 3555 RVA: 0x0004E7F4 File Offset: 0x0004C9F4
		internal static uint[] Clone(uint[] data)
		{
			return (data != null) ? ((uint[])data.Clone()) : null;
		}

		// Token: 0x06000DE4 RID: 3556 RVA: 0x0004E810 File Offset: 0x0004CA10
		public static long[] Clone(long[] data)
		{
			return (data != null) ? ((long[])data.Clone()) : null;
		}

		// Token: 0x06000DE5 RID: 3557 RVA: 0x0004E82C File Offset: 0x0004CA2C
		public static bool Contains(byte[] a, byte n)
		{
			for (int i = 0; i < a.Length; i++)
			{
				if (a[i] == n)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000DE6 RID: 3558 RVA: 0x0004E85C File Offset: 0x0004CA5C
		public static bool Contains(int[] a, int n)
		{
			for (int i = 0; i < a.Length; i++)
			{
				if (a[i] == n)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000DE7 RID: 3559 RVA: 0x0004E88C File Offset: 0x0004CA8C
		public static void Fill(byte[] buf, byte b)
		{
			int i = buf.Length;
			while (i > 0)
			{
				buf[--i] = b;
			}
		}

		// Token: 0x06000DE8 RID: 3560 RVA: 0x0004E8B4 File Offset: 0x0004CAB4
		public static byte[] CopyOf(byte[] data, int newLength)
		{
			byte[] array = new byte[newLength];
			Array.Copy(data, 0, array, 0, Math.Min(newLength, data.Length));
			return array;
		}

		// Token: 0x06000DE9 RID: 3561 RVA: 0x0004E8DC File Offset: 0x0004CADC
		public static byte[] CopyOfRange(byte[] data, int from, int to)
		{
			int length = Arrays.GetLength(from, to);
			byte[] array = new byte[length];
			Array.Copy(data, from, array, 0, Math.Min(length, data.Length - from));
			return array;
		}

		// Token: 0x06000DEA RID: 3562 RVA: 0x0004E910 File Offset: 0x0004CB10
		private static int GetLength(int from, int to)
		{
			int num = to - from;
			if (num < 0)
			{
				throw new ArgumentException(from + " > " + to);
			}
			return num;
		}

		// Token: 0x06000DEB RID: 3563 RVA: 0x0004E948 File Offset: 0x0004CB48
		public static byte[] Append(byte[] a, byte b)
		{
			if (a == null)
			{
				return new byte[]
				{
					b
				};
			}
			int num = a.Length;
			byte[] array = new byte[num + 1];
			Array.Copy(a, 0, array, 0, num);
			array[num] = b;
			return array;
		}

		// Token: 0x06000DEC RID: 3564 RVA: 0x0004E984 File Offset: 0x0004CB84
		public static int[] Append(int[] a, int b)
		{
			if (a == null)
			{
				return new int[]
				{
					b
				};
			}
			int num = a.Length;
			int[] array = new int[num + 1];
			Array.Copy(a, 0, array, 0, num);
			array[num] = b;
			return array;
		}

		// Token: 0x06000DED RID: 3565 RVA: 0x0004E9C0 File Offset: 0x0004CBC0
		public static byte[] Prepend(byte[] a, byte b)
		{
			if (a == null)
			{
				return new byte[]
				{
					b
				};
			}
			int num = a.Length;
			byte[] array = new byte[num + 1];
			Array.Copy(a, 0, array, 1, num);
			array[0] = b;
			return array;
		}
	}
}
