using System;

namespace Pathfinding
{
	// Token: 0x02000021 RID: 33
	public struct Int2
	{
		// Token: 0x06000184 RID: 388 RVA: 0x0000E5C8 File Offset: 0x0000C7C8
		public Int2(int x, int y)
		{
			this.x = x;
			this.y = y;
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000186 RID: 390 RVA: 0x0000E5F4 File Offset: 0x0000C7F4
		public int sqrMagnitude
		{
			get
			{
				return this.x * this.x + this.y * this.y;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000187 RID: 391 RVA: 0x0000E614 File Offset: 0x0000C814
		public long sqrMagnitudeLong
		{
			get
			{
				return (long)this.x * (long)this.x + (long)this.y * (long)this.y;
			}
		}

		// Token: 0x06000188 RID: 392 RVA: 0x0000E638 File Offset: 0x0000C838
		public static int Dot(Int2 a, Int2 b)
		{
			return a.x * b.x + a.y * b.y;
		}

		// Token: 0x06000189 RID: 393 RVA: 0x0000E65C File Offset: 0x0000C85C
		public static long DotLong(Int2 a, Int2 b)
		{
			return (long)a.x * (long)b.x + (long)a.y * (long)b.y;
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0000E684 File Offset: 0x0000C884
		public override bool Equals(object o)
		{
			if (o == null)
			{
				return false;
			}
			Int2 @int = (Int2)o;
			return this.x == @int.x && this.y == @int.y;
		}

		// Token: 0x0600018B RID: 395 RVA: 0x0000E6C4 File Offset: 0x0000C8C4
		public override int GetHashCode()
		{
			return this.x * 49157 + this.y * 98317;
		}

		// Token: 0x0600018C RID: 396 RVA: 0x0000E6E0 File Offset: 0x0000C8E0
		public static Int2 Rotate(Int2 v, int r)
		{
			r %= 4;
			return new Int2(v.x * Int2.Rotations[r * 4] + v.y * Int2.Rotations[r * 4 + 1], v.x * Int2.Rotations[r * 4 + 2] + v.y * Int2.Rotations[r * 4 + 3]);
		}

		// Token: 0x0600018D RID: 397 RVA: 0x0000E744 File Offset: 0x0000C944
		public static Int2 Min(Int2 a, Int2 b)
		{
			return new Int2(Math.Min(a.x, b.x), Math.Min(a.y, b.y));
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0000E774 File Offset: 0x0000C974
		public static Int2 Max(Int2 a, Int2 b)
		{
			return new Int2(Math.Max(a.x, b.x), Math.Max(a.y, b.y));
		}

		// Token: 0x0600018F RID: 399 RVA: 0x0000E7A4 File Offset: 0x0000C9A4
		public static Int2 FromInt3XZ(Int3 o)
		{
			return new Int2(o.x, o.z);
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0000E7BC File Offset: 0x0000C9BC
		public static Int3 ToInt3XZ(Int2 o)
		{
			return new Int3(o.x, 0, o.y);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x0000E7D4 File Offset: 0x0000C9D4
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				"(",
				this.x,
				", ",
				this.y,
				")"
			});
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0000E820 File Offset: 0x0000CA20
		public static Int2 operator +(Int2 a, Int2 b)
		{
			return new Int2(a.x + b.x, a.y + b.y);
		}

		// Token: 0x06000193 RID: 403 RVA: 0x0000E848 File Offset: 0x0000CA48
		public static Int2 operator -(Int2 a, Int2 b)
		{
			return new Int2(a.x - b.x, a.y - b.y);
		}

		// Token: 0x06000194 RID: 404 RVA: 0x0000E870 File Offset: 0x0000CA70
		public static bool operator ==(Int2 a, Int2 b)
		{
			return a.x == b.x && a.y == b.y;
		}

		// Token: 0x06000195 RID: 405 RVA: 0x0000E8A4 File Offset: 0x0000CAA4
		public static bool operator !=(Int2 a, Int2 b)
		{
			return a.x != b.x || a.y != b.y;
		}

		// Token: 0x04000140 RID: 320
		public int x;

		// Token: 0x04000141 RID: 321
		public int y;

		// Token: 0x04000142 RID: 322
		private static readonly int[] Rotations = new int[]
		{
			1,
			0,
			0,
			1,
			0,
			1,
			-1,
			0,
			-1,
			0,
			0,
			-1,
			0,
			-1,
			1,
			0
		};
	}
}
