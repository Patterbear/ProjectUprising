using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000053 RID: 83
	public struct IntRect
	{
		// Token: 0x0600036B RID: 875 RVA: 0x00018D88 File Offset: 0x00016F88
		public IntRect(int xmin, int ymin, int xmax, int ymax)
		{
			this.xmin = xmin;
			this.xmax = xmax;
			this.ymin = ymin;
			this.ymax = ymax;
		}

		// Token: 0x0600036D RID: 877 RVA: 0x00018DC4 File Offset: 0x00016FC4
		public bool Contains(int x, int y)
		{
			return x >= this.xmin && y >= this.ymin && x <= this.xmax && y <= this.ymax;
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600036E RID: 878 RVA: 0x00018DFC File Offset: 0x00016FFC
		public int Width
		{
			get
			{
				return this.xmax - this.xmin + 1;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600036F RID: 879 RVA: 0x00018E10 File Offset: 0x00017010
		public int Height
		{
			get
			{
				return this.ymax - this.ymin + 1;
			}
		}

		// Token: 0x06000370 RID: 880 RVA: 0x00018E24 File Offset: 0x00017024
		public bool IsValid()
		{
			return this.xmin <= this.xmax && this.ymin <= this.ymax;
		}

		// Token: 0x06000371 RID: 881 RVA: 0x00018E4C File Offset: 0x0001704C
		public override bool Equals(object _b)
		{
			IntRect intRect = (IntRect)_b;
			return this.xmin == intRect.xmin && this.xmax == intRect.xmax && this.ymin == intRect.ymin && this.ymax == intRect.ymax;
		}

		// Token: 0x06000372 RID: 882 RVA: 0x00018EA8 File Offset: 0x000170A8
		public override int GetHashCode()
		{
			return this.xmin * 131071 ^ this.xmax * 3571 ^ this.ymin * 3109 ^ this.ymax * 7;
		}

		// Token: 0x06000373 RID: 883 RVA: 0x00018EDC File Offset: 0x000170DC
		public static IntRect Intersection(IntRect a, IntRect b)
		{
			IntRect result = new IntRect(Math.Max(a.xmin, b.xmin), Math.Max(a.ymin, b.ymin), Math.Min(a.xmax, b.xmax), Math.Min(a.ymax, b.ymax));
			return result;
		}

		// Token: 0x06000374 RID: 884 RVA: 0x00018F40 File Offset: 0x00017140
		public static bool Intersects(IntRect a, IntRect b)
		{
			return a.xmin <= b.xmax && a.ymin <= b.ymax && a.xmax >= b.xmin && a.ymax >= b.ymin;
		}

		// Token: 0x06000375 RID: 885 RVA: 0x00018F9C File Offset: 0x0001719C
		public static IntRect Union(IntRect a, IntRect b)
		{
			IntRect result = new IntRect(Math.Min(a.xmin, b.xmin), Math.Min(a.ymin, b.ymin), Math.Max(a.xmax, b.xmax), Math.Max(a.ymax, b.ymax));
			return result;
		}

		// Token: 0x06000376 RID: 886 RVA: 0x00019000 File Offset: 0x00017200
		public IntRect ExpandToContain(int x, int y)
		{
			IntRect result = new IntRect(Math.Min(this.xmin, x), Math.Min(this.ymin, y), Math.Max(this.xmax, x), Math.Max(this.ymax, y));
			return result;
		}

		// Token: 0x06000377 RID: 887 RVA: 0x00019048 File Offset: 0x00017248
		public IntRect Expand(int range)
		{
			return new IntRect(this.xmin - range, this.ymin - range, this.xmax + range, this.ymax + range);
		}

		// Token: 0x06000378 RID: 888 RVA: 0x00019070 File Offset: 0x00017270
		public IntRect Rotate(int r)
		{
			int num = IntRect.Rotations[r * 4];
			int num2 = IntRect.Rotations[r * 4 + 1];
			int num3 = IntRect.Rotations[r * 4 + 2];
			int num4 = IntRect.Rotations[r * 4 + 3];
			int val = num * this.xmin + num2 * this.ymin;
			int val2 = num3 * this.xmin + num4 * this.ymin;
			int val3 = num * this.xmax + num2 * this.ymax;
			int val4 = num3 * this.xmax + num4 * this.ymax;
			return new IntRect(Math.Min(val, val3), Math.Min(val2, val4), Math.Max(val, val3), Math.Max(val2, val4));
		}

		// Token: 0x06000379 RID: 889 RVA: 0x00019120 File Offset: 0x00017320
		public IntRect Offset(Int2 offset)
		{
			return new IntRect(this.xmin + offset.x, this.ymin + offset.y, this.xmax + offset.x, this.ymax + offset.y);
		}

		// Token: 0x0600037A RID: 890 RVA: 0x00019160 File Offset: 0x00017360
		public IntRect Offset(int x, int y)
		{
			return new IntRect(this.xmin + x, this.ymin + y, this.xmax + x, this.ymax + y);
		}

		// Token: 0x0600037B RID: 891 RVA: 0x00019188 File Offset: 0x00017388
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				"[x: ",
				this.xmin,
				"...",
				this.xmax,
				", y: ",
				this.ymin,
				"...",
				this.ymax,
				"]"
			});
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00019204 File Offset: 0x00017404
		public void DebugDraw(Matrix4x4 matrix, Color col)
		{
			Vector3 vector = matrix.MultiplyPoint3x4(new Vector3((float)this.xmin, 0f, (float)this.ymin));
			Vector3 vector2 = matrix.MultiplyPoint3x4(new Vector3((float)this.xmin, 0f, (float)this.ymax));
			Vector3 vector3 = matrix.MultiplyPoint3x4(new Vector3((float)this.xmax, 0f, (float)this.ymax));
			Vector3 vector4 = matrix.MultiplyPoint3x4(new Vector3((float)this.xmax, 0f, (float)this.ymin));
			Debug.DrawLine(vector, vector2, col);
			Debug.DrawLine(vector2, vector3, col);
			Debug.DrawLine(vector3, vector4, col);
			Debug.DrawLine(vector4, vector, col);
		}

		// Token: 0x0600037D RID: 893 RVA: 0x000192B4 File Offset: 0x000174B4
		public static bool operator ==(IntRect a, IntRect b)
		{
			return a.xmin == b.xmin && a.xmax == b.xmax && a.ymin == b.ymin && a.ymax == b.ymax;
		}

		// Token: 0x0600037E RID: 894 RVA: 0x00019310 File Offset: 0x00017510
		public static bool operator !=(IntRect a, IntRect b)
		{
			return a.xmin != b.xmin || a.xmax != b.xmax || a.ymin != b.ymin || a.ymax != b.ymax;
		}

		// Token: 0x0400027C RID: 636
		public int xmin;

		// Token: 0x0400027D RID: 637
		public int ymin;

		// Token: 0x0400027E RID: 638
		public int xmax;

		// Token: 0x0400027F RID: 639
		public int ymax;

		// Token: 0x04000280 RID: 640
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
