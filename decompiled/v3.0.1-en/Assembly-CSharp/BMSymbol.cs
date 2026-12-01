using System;
using UnityEngine;

// Token: 0x02000134 RID: 308
[Serializable]
public class BMSymbol
{
	// Token: 0x17000112 RID: 274
	// (get) Token: 0x06000A6A RID: 2666 RVA: 0x0005C810 File Offset: 0x0005AA10
	public int length
	{
		get
		{
			if (this.mLength == 0)
			{
				this.mLength = this.sequence.Length;
			}
			return this.mLength;
		}
	}

	// Token: 0x17000113 RID: 275
	// (get) Token: 0x06000A6B RID: 2667 RVA: 0x0005C840 File Offset: 0x0005AA40
	public int offsetX
	{
		get
		{
			return this.mOffsetX;
		}
	}

	// Token: 0x17000114 RID: 276
	// (get) Token: 0x06000A6C RID: 2668 RVA: 0x0005C848 File Offset: 0x0005AA48
	public int offsetY
	{
		get
		{
			return this.mOffsetY;
		}
	}

	// Token: 0x17000115 RID: 277
	// (get) Token: 0x06000A6D RID: 2669 RVA: 0x0005C850 File Offset: 0x0005AA50
	public int width
	{
		get
		{
			return this.mWidth;
		}
	}

	// Token: 0x17000116 RID: 278
	// (get) Token: 0x06000A6E RID: 2670 RVA: 0x0005C858 File Offset: 0x0005AA58
	public int height
	{
		get
		{
			return this.mHeight;
		}
	}

	// Token: 0x17000117 RID: 279
	// (get) Token: 0x06000A6F RID: 2671 RVA: 0x0005C860 File Offset: 0x0005AA60
	public int advance
	{
		get
		{
			return this.mAdvance;
		}
	}

	// Token: 0x17000118 RID: 280
	// (get) Token: 0x06000A70 RID: 2672 RVA: 0x0005C868 File Offset: 0x0005AA68
	public Rect uvRect
	{
		get
		{
			return this.mUV;
		}
	}

	// Token: 0x06000A71 RID: 2673 RVA: 0x0005C870 File Offset: 0x0005AA70
	public void MarkAsChanged()
	{
		this.mIsValid = false;
	}

	// Token: 0x06000A72 RID: 2674 RVA: 0x0005C87C File Offset: 0x0005AA7C
	public bool Validate(UIAtlas atlas)
	{
		if (atlas == null)
		{
			return false;
		}
		if (!this.mIsValid)
		{
			if (string.IsNullOrEmpty(this.spriteName))
			{
				return false;
			}
			this.mSprite = ((!(atlas != null)) ? null : atlas.GetSprite(this.spriteName));
			if (this.mSprite != null)
			{
				Texture texture = atlas.texture;
				if (texture == null)
				{
					this.mSprite = null;
				}
				else
				{
					this.mUV = new Rect((float)this.mSprite.x, (float)this.mSprite.y, (float)this.mSprite.width, (float)this.mSprite.height);
					this.mUV = NGUIMath.ConvertToTexCoords(this.mUV, texture.width, texture.height);
					this.mOffsetX = this.mSprite.paddingLeft;
					this.mOffsetY = this.mSprite.paddingTop;
					this.mWidth = this.mSprite.width;
					this.mHeight = this.mSprite.height;
					this.mAdvance = this.mSprite.width + (this.mSprite.paddingLeft + this.mSprite.paddingRight);
					this.mIsValid = true;
				}
			}
		}
		return this.mSprite != null;
	}

	// Token: 0x040008B3 RID: 2227
	public string sequence;

	// Token: 0x040008B4 RID: 2228
	public string spriteName;

	// Token: 0x040008B5 RID: 2229
	private UISpriteData mSprite;

	// Token: 0x040008B6 RID: 2230
	private bool mIsValid;

	// Token: 0x040008B7 RID: 2231
	private int mLength;

	// Token: 0x040008B8 RID: 2232
	private int mOffsetX;

	// Token: 0x040008B9 RID: 2233
	private int mOffsetY;

	// Token: 0x040008BA RID: 2234
	private int mWidth;

	// Token: 0x040008BB RID: 2235
	private int mHeight;

	// Token: 0x040008BC RID: 2236
	private int mAdvance;

	// Token: 0x040008BD RID: 2237
	private Rect mUV;
}
