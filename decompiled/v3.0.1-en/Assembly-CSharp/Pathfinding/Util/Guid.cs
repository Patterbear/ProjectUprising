using System;
using System.Text;

namespace Pathfinding.Util
{
	// Token: 0x020000CC RID: 204
	public struct Guid
	{
		// Token: 0x0600076C RID: 1900 RVA: 0x00044C90 File Offset: 0x00042E90
		public Guid(byte[] bytes)
		{
			this._a = ((ulong)bytes[0] | (ulong)bytes[1] << 8 | (ulong)bytes[2] << 16 | (ulong)bytes[3] << 24 | (ulong)bytes[4] << 32 | (ulong)bytes[5] << 40 | (ulong)bytes[6] << 48 | (ulong)bytes[7] << 56);
			this._b = ((ulong)bytes[8] | (ulong)bytes[9] << 8 | (ulong)bytes[10] << 16 | (ulong)bytes[11] << 24 | (ulong)bytes[12] << 32 | (ulong)bytes[13] << 40 | (ulong)bytes[14] << 48 | (ulong)bytes[15] << 56);
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x00044D28 File Offset: 0x00042F28
		public Guid(string str)
		{
			this._a = 0UL;
			this._b = 0UL;
			if (str.Length < 32)
			{
				throw new FormatException("Invalid Guid format");
			}
			int i = 0;
			int num = 0;
			int num2 = 60;
			while (i < 16)
			{
				if (num >= str.Length)
				{
					throw new FormatException("Invalid Guid format. String too short");
				}
				char c = str[num];
				if (c != '-')
				{
					int num3 = "0123456789ABCDEF".IndexOf(char.ToUpperInvariant(c));
					if (num3 == -1)
					{
						throw new FormatException("Invalid Guid format : " + c + " is not a hexadecimal character");
					}
					this._a |= (ulong)((ulong)((long)num3) << num2);
					num2 -= 4;
					i++;
				}
				num++;
			}
			num2 = 60;
			while (i < 32)
			{
				if (num >= str.Length)
				{
					throw new FormatException("Invalid Guid format. String too short");
				}
				char c2 = str[num];
				if (c2 != '-')
				{
					int num4 = "0123456789ABCDEF".IndexOf(char.ToUpperInvariant(c2));
					if (num4 == -1)
					{
						throw new FormatException("Invalid Guid format : " + c2 + " is not a hexadecimal character");
					}
					this._b |= (ulong)((ulong)((long)num4) << num2);
					num2 -= 4;
					i++;
				}
				num++;
			}
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x00044E90 File Offset: 0x00043090
		// Note: this type is marked as 'beforefieldinit'.
		static Guid()
		{
			Guid guid = new Guid(new byte[16]);
			Guid.zeroString = guid.ToString();
			Guid.random = new Random();
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x00044ED4 File Offset: 0x000430D4
		public static Guid Parse(string input)
		{
			return new Guid(input);
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x00044EDC File Offset: 0x000430DC
		public byte[] ToByteArray()
		{
			byte[] array = new byte[16];
			byte[] bytes = BitConverter.GetBytes(this._a);
			byte[] bytes2 = BitConverter.GetBytes(this._b);
			for (int i = 0; i < 8; i++)
			{
				array[i] = bytes[i];
				array[i + 8] = bytes2[i];
			}
			return array;
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x00044F2C File Offset: 0x0004312C
		public static Guid NewGuid()
		{
			byte[] array = new byte[16];
			Guid.random.NextBytes(array);
			return new Guid(array);
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x00044F54 File Offset: 0x00043154
		public override bool Equals(object _rhs)
		{
			if (!(_rhs is Guid))
			{
				return false;
			}
			Guid guid = (Guid)_rhs;
			return this._a == guid._a && this._b == guid._b;
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x00044F9C File Offset: 0x0004319C
		public override int GetHashCode()
		{
			ulong num = this._a ^ this._b;
			return (int)(num >> 32) ^ (int)num;
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x00044FC0 File Offset: 0x000431C0
		public override string ToString()
		{
			if (Guid.text == null)
			{
				Guid.text = new StringBuilder();
			}
			StringBuilder obj = Guid.text;
			string result;
			lock (obj)
			{
				Guid.text.Length = 0;
				Guid.text.Append(this._a.ToString("x16")).Append('-').Append(this._b.ToString("x16"));
				result = Guid.text.ToString();
			}
			return result;
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x00045068 File Offset: 0x00043268
		public static bool operator ==(Guid lhs, Guid rhs)
		{
			return lhs._a == rhs._a && lhs._b == rhs._b;
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x0004509C File Offset: 0x0004329C
		public static bool operator !=(Guid lhs, Guid rhs)
		{
			return lhs._a != rhs._a || lhs._b != rhs._b;
		}

		// Token: 0x040005C3 RID: 1475
		private const string hex = "0123456789ABCDEF";

		// Token: 0x040005C4 RID: 1476
		public static readonly Guid zero = new Guid(new byte[16]);

		// Token: 0x040005C5 RID: 1477
		public static readonly string zeroString;

		// Token: 0x040005C6 RID: 1478
		private ulong _a;

		// Token: 0x040005C7 RID: 1479
		private ulong _b;

		// Token: 0x040005C8 RID: 1480
		private static Random random;

		// Token: 0x040005C9 RID: 1481
		private static StringBuilder text;
	}
}
