using System;
using UnityEngine;

// Token: 0x020006D6 RID: 1750
public class LTBezier
{
	// Token: 0x060030C3 RID: 12483 RVA: 0x000CDFE0 File Offset: 0x000CC1E0
	public LTBezier(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float precision)
	{
		this.a = a;
		this.aa = -a + 3f * (b - c) + d;
		this.bb = 3f * (a + c) - 6f * b;
		this.cc = 3f * (b - a);
		this.len = 1f / precision;
		this.arcLengths = new float[(int)this.len + 1];
		this.arcLengths[0] = 0f;
		Vector3 vector = a;
		float num = 0f;
		int num2 = 1;
		while ((float)num2 <= this.len)
		{
			Vector3 vector2 = this.bezierPoint((float)num2 * precision);
			num += (vector - vector2).magnitude;
			this.arcLengths[num2] = num;
			vector = vector2;
			num2++;
		}
		this.length = num;
	}

	// Token: 0x060030C4 RID: 12484 RVA: 0x000CE0E4 File Offset: 0x000CC2E4
	private float map(float u)
	{
		float num = u * this.arcLengths[(int)this.len];
		int i = 0;
		int num2 = (int)this.len;
		int num3 = 0;
		while (i < num2)
		{
			num3 = i + ((int)((float)(num2 - i) / 2f) | 0);
			if (this.arcLengths[num3] < num)
			{
				i = num3 + 1;
			}
			else
			{
				num2 = num3;
			}
		}
		if (this.arcLengths[num3] > num)
		{
			num3--;
		}
		if (num3 < 0)
		{
			num3 = 0;
		}
		return ((float)num3 + (num - this.arcLengths[num3]) / (this.arcLengths[num3 + 1] - this.arcLengths[num3])) / this.len;
	}

	// Token: 0x060030C5 RID: 12485 RVA: 0x000CE188 File Offset: 0x000CC388
	private Vector3 bezierPoint(float t)
	{
		return ((this.aa * t + this.bb) * t + this.cc) * t + this.a;
	}

	// Token: 0x060030C6 RID: 12486 RVA: 0x000CE1C4 File Offset: 0x000CC3C4
	public Vector3 point(float t)
	{
		return this.bezierPoint(this.map(t));
	}

	// Token: 0x04001F09 RID: 7945
	public float length;

	// Token: 0x04001F0A RID: 7946
	private Vector3 a;

	// Token: 0x04001F0B RID: 7947
	private Vector3 aa;

	// Token: 0x04001F0C RID: 7948
	private Vector3 bb;

	// Token: 0x04001F0D RID: 7949
	private Vector3 cc;

	// Token: 0x04001F0E RID: 7950
	private float len;

	// Token: 0x04001F0F RID: 7951
	private float[] arcLengths;
}
