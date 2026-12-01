using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000132 RID: 306
[Serializable]
public class BMFont
{
	// Token: 0x1700010A RID: 266
	// (get) Token: 0x06000A54 RID: 2644 RVA: 0x0005C49C File Offset: 0x0005A69C
	public bool isValid
	{
		get
		{
			return this.mSaved.Count > 0;
		}
	}

	// Token: 0x1700010B RID: 267
	// (get) Token: 0x06000A55 RID: 2645 RVA: 0x0005C4AC File Offset: 0x0005A6AC
	// (set) Token: 0x06000A56 RID: 2646 RVA: 0x0005C4B4 File Offset: 0x0005A6B4
	public int charSize
	{
		get
		{
			return this.mSize;
		}
		set
		{
			this.mSize = value;
		}
	}

	// Token: 0x1700010C RID: 268
	// (get) Token: 0x06000A57 RID: 2647 RVA: 0x0005C4C0 File Offset: 0x0005A6C0
	// (set) Token: 0x06000A58 RID: 2648 RVA: 0x0005C4C8 File Offset: 0x0005A6C8
	public int baseOffset
	{
		get
		{
			return this.mBase;
		}
		set
		{
			this.mBase = value;
		}
	}

	// Token: 0x1700010D RID: 269
	// (get) Token: 0x06000A59 RID: 2649 RVA: 0x0005C4D4 File Offset: 0x0005A6D4
	// (set) Token: 0x06000A5A RID: 2650 RVA: 0x0005C4DC File Offset: 0x0005A6DC
	public int texWidth
	{
		get
		{
			return this.mWidth;
		}
		set
		{
			this.mWidth = value;
		}
	}

	// Token: 0x1700010E RID: 270
	// (get) Token: 0x06000A5B RID: 2651 RVA: 0x0005C4E8 File Offset: 0x0005A6E8
	// (set) Token: 0x06000A5C RID: 2652 RVA: 0x0005C4F0 File Offset: 0x0005A6F0
	public int texHeight
	{
		get
		{
			return this.mHeight;
		}
		set
		{
			this.mHeight = value;
		}
	}

	// Token: 0x1700010F RID: 271
	// (get) Token: 0x06000A5D RID: 2653 RVA: 0x0005C4FC File Offset: 0x0005A6FC
	public int glyphCount
	{
		get
		{
			return (!this.isValid) ? 0 : this.mSaved.Count;
		}
	}

	// Token: 0x17000110 RID: 272
	// (get) Token: 0x06000A5E RID: 2654 RVA: 0x0005C51C File Offset: 0x0005A71C
	// (set) Token: 0x06000A5F RID: 2655 RVA: 0x0005C524 File Offset: 0x0005A724
	public string spriteName
	{
		get
		{
			return this.mSpriteName;
		}
		set
		{
			this.mSpriteName = value;
		}
	}

	// Token: 0x17000111 RID: 273
	// (get) Token: 0x06000A60 RID: 2656 RVA: 0x0005C530 File Offset: 0x0005A730
	public List<BMGlyph> glyphs
	{
		get
		{
			return this.mSaved;
		}
	}

	// Token: 0x06000A61 RID: 2657 RVA: 0x0005C538 File Offset: 0x0005A738
	public BMGlyph GetGlyph(int index, bool createIfMissing)
	{
		BMGlyph bmglyph = null;
		if (this.mDict.Count == 0)
		{
			int i = 0;
			int count = this.mSaved.Count;
			while (i < count)
			{
				BMGlyph bmglyph2 = this.mSaved[i];
				this.mDict.Add(bmglyph2.index, bmglyph2);
				i++;
			}
		}
		if (!this.mDict.TryGetValue(index, out bmglyph) && createIfMissing)
		{
			bmglyph = new BMGlyph();
			bmglyph.index = index;
			this.mSaved.Add(bmglyph);
			this.mDict.Add(index, bmglyph);
		}
		return bmglyph;
	}

	// Token: 0x06000A62 RID: 2658 RVA: 0x0005C5D4 File Offset: 0x0005A7D4
	public BMGlyph GetGlyph(int index)
	{
		return this.GetGlyph(index, false);
	}

	// Token: 0x06000A63 RID: 2659 RVA: 0x0005C5E0 File Offset: 0x0005A7E0
	public void Clear()
	{
		this.mDict.Clear();
		this.mSaved.Clear();
	}

	// Token: 0x06000A64 RID: 2660 RVA: 0x0005C5F8 File Offset: 0x0005A7F8
	public void Trim(int xMin, int yMin, int xMax, int yMax)
	{
		if (this.isValid)
		{
			int i = 0;
			int count = this.mSaved.Count;
			while (i < count)
			{
				BMGlyph bmglyph = this.mSaved[i];
				if (bmglyph != null)
				{
					bmglyph.Trim(xMin, yMin, xMax, yMax);
				}
				i++;
			}
		}
	}

	// Token: 0x040008A2 RID: 2210
	[HideInInspector]
	[SerializeField]
	private int mSize = 16;

	// Token: 0x040008A3 RID: 2211
	[HideInInspector]
	[SerializeField]
	private int mBase;

	// Token: 0x040008A4 RID: 2212
	[SerializeField]
	[HideInInspector]
	private int mWidth;

	// Token: 0x040008A5 RID: 2213
	[HideInInspector]
	[SerializeField]
	private int mHeight;

	// Token: 0x040008A6 RID: 2214
	[SerializeField]
	[HideInInspector]
	private string mSpriteName;

	// Token: 0x040008A7 RID: 2215
	[SerializeField]
	[HideInInspector]
	private List<BMGlyph> mSaved = new List<BMGlyph>();

	// Token: 0x040008A8 RID: 2216
	private Dictionary<int, BMGlyph> mDict = new Dictionary<int, BMGlyph>();
}
