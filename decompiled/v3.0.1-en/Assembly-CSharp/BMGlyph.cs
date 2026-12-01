using System;
using System.Collections.Generic;

// Token: 0x02000133 RID: 307
[Serializable]
public class BMGlyph
{
	// Token: 0x06000A66 RID: 2662 RVA: 0x0005C654 File Offset: 0x0005A854
	public int GetKerning(int previousChar)
	{
		if (this.kerning != null && previousChar != 0)
		{
			int i = 0;
			int count = this.kerning.Count;
			while (i < count)
			{
				if (this.kerning[i] == previousChar)
				{
					return this.kerning[i + 1];
				}
				i += 2;
			}
		}
		return 0;
	}

	// Token: 0x06000A67 RID: 2663 RVA: 0x0005C6B4 File Offset: 0x0005A8B4
	public void SetKerning(int previousChar, int amount)
	{
		if (this.kerning == null)
		{
			this.kerning = new List<int>();
		}
		for (int i = 0; i < this.kerning.Count; i += 2)
		{
			if (this.kerning[i] == previousChar)
			{
				this.kerning[i + 1] = amount;
				return;
			}
		}
		this.kerning.Add(previousChar);
		this.kerning.Add(amount);
	}

	// Token: 0x06000A68 RID: 2664 RVA: 0x0005C730 File Offset: 0x0005A930
	public void Trim(int xMin, int yMin, int xMax, int yMax)
	{
		int num = this.x + this.width;
		int num2 = this.y + this.height;
		if (this.x < xMin)
		{
			int num3 = xMin - this.x;
			this.x += num3;
			this.width -= num3;
			this.offsetX += num3;
		}
		if (this.y < yMin)
		{
			int num4 = yMin - this.y;
			this.y += num4;
			this.height -= num4;
			this.offsetY += num4;
		}
		if (num > xMax)
		{
			this.width -= num - xMax;
		}
		if (num2 > yMax)
		{
			this.height -= num2 - yMax;
		}
	}

	// Token: 0x040008A9 RID: 2217
	public int index;

	// Token: 0x040008AA RID: 2218
	public int x;

	// Token: 0x040008AB RID: 2219
	public int y;

	// Token: 0x040008AC RID: 2220
	public int width;

	// Token: 0x040008AD RID: 2221
	public int height;

	// Token: 0x040008AE RID: 2222
	public int offsetX;

	// Token: 0x040008AF RID: 2223
	public int offsetY;

	// Token: 0x040008B0 RID: 2224
	public int advance;

	// Token: 0x040008B1 RID: 2225
	public int channel;

	// Token: 0x040008B2 RID: 2226
	public List<int> kerning;
}
