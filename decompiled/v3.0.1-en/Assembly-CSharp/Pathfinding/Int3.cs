using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000020 RID: 32
	public struct Int3
	{
		// Token: 0x06000160 RID: 352 RVA: 0x0000DCD4 File Offset: 0x0000BED4
		public Int3(Vector3 position)
		{
			this.x = (int)Math.Round((double)(position.x * 1000f));
			this.y = (int)Math.Round((double)(position.y * 1000f));
			this.z = (int)Math.Round((double)(position.z * 1000f));
		}

		// Token: 0x06000161 RID: 353 RVA: 0x0000DD30 File Offset: 0x0000BF30
		public Int3(int _x, int _y, int _z)
		{
			this.x = _x;
			this.y = _y;
			this.z = _z;
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000163 RID: 355 RVA: 0x0000DD58 File Offset: 0x0000BF58
		public static Int3 zero
		{
			get
			{
				return Int3._zero;
			}
		}

		// Token: 0x06000164 RID: 356 RVA: 0x0000DD60 File Offset: 0x0000BF60
		public Int3 DivBy2()
		{
			this.x >>= 1;
			this.y >>= 1;
			this.z >>= 1;
			return this;
		}

		// Token: 0x17000015 RID: 21
		public int this[int i]
		{
			get
			{
				return (i != 0) ? ((i != 1) ? this.z : this.y) : this.x;
			}
			set
			{
				if (i == 0)
				{
					this.x = value;
				}
				else if (i == 1)
				{
					this.y = value;
				}
				else
				{
					this.z = value;
				}
			}
		}

		// Token: 0x06000167 RID: 359 RVA: 0x0000DE08 File Offset: 0x0000C008
		public static float Angle(Int3 lhs, Int3 rhs)
		{
			double num = (double)Int3.Dot(lhs, rhs) / ((double)lhs.magnitude * (double)rhs.magnitude);
			num = ((num >= -1.0) ? ((num <= 1.0) ? num : 1.0) : -1.0);
			return (float)Math.Acos(num);
		}

		// Token: 0x06000168 RID: 360 RVA: 0x0000DE74 File Offset: 0x0000C074
		public static int Dot(Int3 lhs, Int3 rhs)
		{
			return lhs.x * rhs.x + lhs.y * rhs.y + lhs.z * rhs.z;
		}

		// Token: 0x06000169 RID: 361 RVA: 0x0000DEA8 File Offset: 0x0000C0A8
		public static long DotLong(Int3 lhs, Int3 rhs)
		{
			return (long)lhs.x * (long)rhs.x + (long)lhs.y * (long)rhs.y + (long)lhs.z * (long)rhs.z;
		}

		// Token: 0x0600016A RID: 362 RVA: 0x0000DEE0 File Offset: 0x0000C0E0
		public Int3 Normal2D()
		{
			return new Int3(this.z, this.y, -this.x);
		}

		// Token: 0x0600016B RID: 363 RVA: 0x0000DEFC File Offset: 0x0000C0FC
		public Int3 NormalizeTo(int newMagn)
		{
			float magnitude = this.magnitude;
			if (magnitude == 0f)
			{
				return this;
			}
			this.x *= newMagn;
			this.y *= newMagn;
			this.z *= newMagn;
			this.x = (int)Math.Round((double)((float)this.x / magnitude));
			this.y = (int)Math.Round((double)((float)this.y / magnitude));
			this.z = (int)Math.Round((double)((float)this.z / magnitude));
			return this;
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600016C RID: 364 RVA: 0x0000DF94 File Offset: 0x0000C194
		public float magnitude
		{
			get
			{
				double num = (double)this.x;
				double num2 = (double)this.y;
				double num3 = (double)this.z;
				return (float)Math.Sqrt(num * num + num2 * num2 + num3 * num3);
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600016D RID: 365 RVA: 0x0000DFCC File Offset: 0x0000C1CC
		public int costMagnitude
		{
			get
			{
				return (int)Math.Round((double)this.magnitude);
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600016E RID: 366 RVA: 0x0000DFDC File Offset: 0x0000C1DC
		public float worldMagnitude
		{
			get
			{
				double num = (double)this.x;
				double num2 = (double)this.y;
				double num3 = (double)this.z;
				return (float)Math.Sqrt(num * num + num2 * num2 + num3 * num3) * 0.001f;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600016F RID: 367 RVA: 0x0000E018 File Offset: 0x0000C218
		public float sqrMagnitude
		{
			get
			{
				double num = (double)this.x;
				double num2 = (double)this.y;
				double num3 = (double)this.z;
				return (float)(num * num + num2 * num2 + num3 * num3);
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000170 RID: 368 RVA: 0x0000E04C File Offset: 0x0000C24C
		public long sqrMagnitudeLong
		{
			get
			{
				long num = (long)this.x;
				long num2 = (long)this.y;
				long num3 = (long)this.z;
				return num * num + num2 * num2 + num3 * num3;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000171 RID: 369 RVA: 0x0000E07C File Offset: 0x0000C27C
		public int unsafeSqrMagnitude
		{
			get
			{
				return this.x * this.x + this.y * this.y + this.z * this.z;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000172 RID: 370 RVA: 0x0000E0A8 File Offset: 0x0000C2A8
		[Obsolete("Same implementation as .magnitude")]
		public float safeMagnitude
		{
			get
			{
				double num = (double)this.x;
				double num2 = (double)this.y;
				double num3 = (double)this.z;
				return (float)Math.Sqrt(num * num + num2 * num2 + num3 * num3);
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000173 RID: 371 RVA: 0x0000E0E0 File Offset: 0x0000C2E0
		[Obsolete(".sqrMagnitude is now per default safe (.unsafeSqrMagnitude can be used for unsafe operations)")]
		public float safeSqrMagnitude
		{
			get
			{
				float num = (float)this.x * 0.001f;
				float num2 = (float)this.y * 0.001f;
				float num3 = (float)this.z * 0.001f;
				return num * num + num2 * num2 + num3 * num3;
			}
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0000E124 File Offset: 0x0000C324
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				"( ",
				this.x,
				", ",
				this.y,
				", ",
				this.z,
				")"
			});
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0000E188 File Offset: 0x0000C388
		public override bool Equals(object o)
		{
			if (o == null)
			{
				return false;
			}
			try
			{
				Int3 @int = (Int3)o;
				return this.x == @int.x && this.y == @int.y && this.z == @int.z;
			}
			catch
			{
			}
			return false;
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0000E20C File Offset: 0x0000C40C
		public override int GetHashCode()
		{
			return this.x * 9 + this.y * 10 + this.z * 11;
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0000E22C File Offset: 0x0000C42C
		public static bool operator ==(Int3 lhs, Int3 rhs)
		{
			return lhs.x == rhs.x && lhs.y == rhs.y && lhs.z == rhs.z;
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0000E268 File Offset: 0x0000C468
		public static bool operator !=(Int3 lhs, Int3 rhs)
		{
			return lhs.x != rhs.x || lhs.y != rhs.y || lhs.z != rhs.z;
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0000E2B4 File Offset: 0x0000C4B4
		public static explicit operator Int3(Vector3 ob)
		{
			return new Int3((int)Math.Round((double)(ob.x * 1000f)), (int)Math.Round((double)(ob.y * 1000f)), (int)Math.Round((double)(ob.z * 1000f)));
		}

		// Token: 0x0600017A RID: 378 RVA: 0x0000E304 File Offset: 0x0000C504
		public static explicit operator Vector3(Int3 ob)
		{
			return new Vector3((float)ob.x * 0.001f, (float)ob.y * 0.001f, (float)ob.z * 0.001f);
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0000E338 File Offset: 0x0000C538
		public static Int3 operator -(Int3 lhs, Int3 rhs)
		{
			lhs.x -= rhs.x;
			lhs.y -= rhs.y;
			lhs.z -= rhs.z;
			return lhs;
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0000E388 File Offset: 0x0000C588
		public static Int3 operator -(Int3 lhs)
		{
			lhs.x = -lhs.x;
			lhs.y = -lhs.y;
			lhs.z = -lhs.z;
			return lhs;
		}

		// Token: 0x0600017D RID: 381 RVA: 0x0000E3C4 File Offset: 0x0000C5C4
		public static Int3 operator +(Int3 lhs, Int3 rhs)
		{
			lhs.x += rhs.x;
			lhs.y += rhs.y;
			lhs.z += rhs.z;
			return lhs;
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0000E414 File Offset: 0x0000C614
		public static Int3 operator *(Int3 lhs, int rhs)
		{
			lhs.x *= rhs;
			lhs.y *= rhs;
			lhs.z *= rhs;
			return lhs;
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0000E450 File Offset: 0x0000C650
		public static Int3 operator *(Int3 lhs, float rhs)
		{
			lhs.x = (int)Math.Round((double)((float)lhs.x * rhs));
			lhs.y = (int)Math.Round((double)((float)lhs.y * rhs));
			lhs.z = (int)Math.Round((double)((float)lhs.z * rhs));
			return lhs;
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0000E4A8 File Offset: 0x0000C6A8
		public static Int3 operator *(Int3 lhs, double rhs)
		{
			lhs.x = (int)Math.Round((double)lhs.x * rhs);
			lhs.y = (int)Math.Round((double)lhs.y * rhs);
			lhs.z = (int)Math.Round((double)lhs.z * rhs);
			return lhs;
		}

		// Token: 0x06000181 RID: 385 RVA: 0x0000E4FC File Offset: 0x0000C6FC
		public static Int3 operator *(Int3 lhs, Vector3 rhs)
		{
			lhs.x = (int)Math.Round((double)((float)lhs.x * rhs.x));
			lhs.y = (int)Math.Round((double)((float)lhs.y * rhs.y));
			lhs.z = (int)Math.Round((double)((float)lhs.z * rhs.z));
			return lhs;
		}

		// Token: 0x06000182 RID: 386 RVA: 0x0000E564 File Offset: 0x0000C764
		public static Int3 operator /(Int3 lhs, float rhs)
		{
			lhs.x = (int)Math.Round((double)((float)lhs.x / rhs));
			lhs.y = (int)Math.Round((double)((float)lhs.y / rhs));
			lhs.z = (int)Math.Round((double)((float)lhs.z / rhs));
			return lhs;
		}

		// Token: 0x06000183 RID: 387 RVA: 0x0000E5BC File Offset: 0x0000C7BC
		public static implicit operator string(Int3 ob)
		{
			return ob.ToString();
		}

		// Token: 0x04000139 RID: 313
		public const int Precision = 1000;

		// Token: 0x0400013A RID: 314
		public const float FloatPrecision = 1000f;

		// Token: 0x0400013B RID: 315
		public const float PrecisionFactor = 0.001f;

		// Token: 0x0400013C RID: 316
		public int x;

		// Token: 0x0400013D RID: 317
		public int y;

		// Token: 0x0400013E RID: 318
		public int z;

		// Token: 0x0400013F RID: 319
		private static Int3 _zero = new Int3(0, 0, 0);
	}
}
