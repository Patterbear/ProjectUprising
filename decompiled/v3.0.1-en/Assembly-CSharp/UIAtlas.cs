using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200016C RID: 364
[AddComponentMenu("NGUI/UI/Atlas")]
public class UIAtlas : MonoBehaviour
{
	// Token: 0x1700019E RID: 414
	// (get) Token: 0x06000D2C RID: 3372 RVA: 0x0007098C File Offset: 0x0006EB8C
	// (set) Token: 0x06000D2D RID: 3373 RVA: 0x000709C0 File Offset: 0x0006EBC0
	public Material spriteMaterial
	{
		get
		{
			return (!(this.replacement != null)) ? this.material : this.replacement.spriteMaterial;
		}
		set
		{
			if (this.replacement != null)
			{
				this.replacement.spriteMaterial = value;
			}
			else if (this.material == null)
			{
				this.mPMA = 0;
				this.material = value;
			}
			else
			{
				this.MarkAsChanged();
				this.mPMA = -1;
				this.material = value;
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x1700019F RID: 415
	// (get) Token: 0x06000D2E RID: 3374 RVA: 0x00070A30 File Offset: 0x0006EC30
	public bool premultipliedAlpha
	{
		get
		{
			if (this.replacement != null)
			{
				return this.replacement.premultipliedAlpha;
			}
			if (this.mPMA == -1)
			{
				Material spriteMaterial = this.spriteMaterial;
				this.mPMA = ((!(spriteMaterial != null) || !(spriteMaterial.shader != null) || !spriteMaterial.shader.name.Contains("Premultiplied")) ? 0 : 1);
			}
			return this.mPMA == 1;
		}
	}

	// Token: 0x170001A0 RID: 416
	// (get) Token: 0x06000D2F RID: 3375 RVA: 0x00070ABC File Offset: 0x0006ECBC
	// (set) Token: 0x06000D30 RID: 3376 RVA: 0x00070B04 File Offset: 0x0006ED04
	public List<UISpriteData> spriteList
	{
		get
		{
			if (this.replacement != null)
			{
				return this.replacement.spriteList;
			}
			if (this.mSprites.Count == 0)
			{
				this.Upgrade();
			}
			return this.mSprites;
		}
		set
		{
			if (this.replacement != null)
			{
				this.replacement.spriteList = value;
			}
			else
			{
				this.mSprites = value;
			}
		}
	}

	// Token: 0x170001A1 RID: 417
	// (get) Token: 0x06000D31 RID: 3377 RVA: 0x00070B3C File Offset: 0x0006ED3C
	public Texture texture
	{
		get
		{
			return (!(this.replacement != null)) ? ((!(this.material != null)) ? null : this.material.mainTexture) : this.replacement.texture;
		}
	}

	// Token: 0x170001A2 RID: 418
	// (get) Token: 0x06000D32 RID: 3378 RVA: 0x00070B8C File Offset: 0x0006ED8C
	// (set) Token: 0x06000D33 RID: 3379 RVA: 0x00070BC0 File Offset: 0x0006EDC0
	public float pixelSize
	{
		get
		{
			return (!(this.replacement != null)) ? this.mPixelSize : this.replacement.pixelSize;
		}
		set
		{
			if (this.replacement != null)
			{
				this.replacement.pixelSize = value;
			}
			else
			{
				float num = Mathf.Clamp(value, 0.25f, 4f);
				if (this.mPixelSize != num)
				{
					this.mPixelSize = num;
					this.MarkAsChanged();
				}
			}
		}
	}

	// Token: 0x170001A3 RID: 419
	// (get) Token: 0x06000D34 RID: 3380 RVA: 0x00070C1C File Offset: 0x0006EE1C
	// (set) Token: 0x06000D35 RID: 3381 RVA: 0x00070C24 File Offset: 0x0006EE24
	public virtual UIAtlas replacement
	{
		get
		{
			return this.mReplacement;
		}
		set
		{
			UIAtlas uiatlas = value;
			if (uiatlas == this)
			{
				uiatlas = null;
			}
			if (this.mReplacement != uiatlas)
			{
				if (uiatlas != null && uiatlas.replacement == this)
				{
					uiatlas.replacement = null;
				}
				if (this.mReplacement != null)
				{
					this.MarkAsChanged();
				}
				this.mReplacement = uiatlas;
				if (uiatlas != null)
				{
					this.material = null;
				}
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x06000D36 RID: 3382 RVA: 0x00070CB0 File Offset: 0x0006EEB0
	public UISpriteData GetSprite(string name)
	{
		if (this.replacement != null)
		{
			return this.replacement.GetSprite(name);
		}
		if (!string.IsNullOrEmpty(name))
		{
			if (this.mSprites.Count == 0)
			{
				this.Upgrade();
			}
			if (this.mSprites.Count == 0)
			{
				return null;
			}
			if (this.mSpriteIndices.Count != this.mSprites.Count)
			{
				this.MarkSpriteListAsChanged();
			}
			int num;
			if (this.mSpriteIndices.TryGetValue(name, out num))
			{
				if (num > -1 && num < this.mSprites.Count)
				{
					return this.mSprites[num];
				}
				this.MarkSpriteListAsChanged();
				return (!this.mSpriteIndices.TryGetValue(name, out num)) ? null : this.mSprites[num];
			}
			else
			{
				int i = 0;
				int count = this.mSprites.Count;
				while (i < count)
				{
					UISpriteData uispriteData = this.mSprites[i];
					if (!string.IsNullOrEmpty(uispriteData.name) && name == uispriteData.name)
					{
						this.MarkSpriteListAsChanged();
						return uispriteData;
					}
					i++;
				}
			}
		}
		return null;
	}

	// Token: 0x06000D37 RID: 3383 RVA: 0x00070DEC File Offset: 0x0006EFEC
	public void MarkSpriteListAsChanged()
	{
		this.mSpriteIndices.Clear();
		int i = 0;
		int count = this.mSprites.Count;
		while (i < count)
		{
			this.mSpriteIndices[this.mSprites[i].name] = i;
			i++;
		}
	}

	// Token: 0x06000D38 RID: 3384 RVA: 0x00070E40 File Offset: 0x0006F040
	public void SortAlphabetically()
	{
		this.mSprites.Sort((UISpriteData s1, UISpriteData s2) => s1.name.CompareTo(s2.name));
	}

	// Token: 0x06000D39 RID: 3385 RVA: 0x00070E78 File Offset: 0x0006F078
	public BetterList<string> GetListOfSprites()
	{
		if (this.replacement != null)
		{
			return this.replacement.GetListOfSprites();
		}
		if (this.mSprites.Count == 0)
		{
			this.Upgrade();
		}
		BetterList<string> betterList = new BetterList<string>();
		int i = 0;
		int count = this.mSprites.Count;
		while (i < count)
		{
			UISpriteData uispriteData = this.mSprites[i];
			if (uispriteData != null && !string.IsNullOrEmpty(uispriteData.name))
			{
				betterList.Add(uispriteData.name);
			}
			i++;
		}
		return betterList;
	}

	// Token: 0x06000D3A RID: 3386 RVA: 0x00070F10 File Offset: 0x0006F110
	public BetterList<string> GetListOfSprites(string match)
	{
		if (this.replacement)
		{
			return this.replacement.GetListOfSprites(match);
		}
		if (string.IsNullOrEmpty(match))
		{
			return this.GetListOfSprites();
		}
		if (this.mSprites.Count == 0)
		{
			this.Upgrade();
		}
		BetterList<string> betterList = new BetterList<string>();
		int i = 0;
		int count = this.mSprites.Count;
		while (i < count)
		{
			UISpriteData uispriteData = this.mSprites[i];
			if (uispriteData != null && !string.IsNullOrEmpty(uispriteData.name) && string.Equals(match, uispriteData.name, StringComparison.OrdinalIgnoreCase))
			{
				betterList.Add(uispriteData.name);
				return betterList;
			}
			i++;
		}
		string[] array = match.Split(new char[]
		{
			' '
		}, StringSplitOptions.RemoveEmptyEntries);
		for (int j = 0; j < array.Length; j++)
		{
			array[j] = array[j].ToLower();
		}
		int k = 0;
		int count2 = this.mSprites.Count;
		while (k < count2)
		{
			UISpriteData uispriteData2 = this.mSprites[k];
			if (uispriteData2 != null && !string.IsNullOrEmpty(uispriteData2.name))
			{
				string text = uispriteData2.name.ToLower();
				int num = 0;
				for (int l = 0; l < array.Length; l++)
				{
					if (text.Contains(array[l]))
					{
						num++;
					}
				}
				if (num == array.Length)
				{
					betterList.Add(uispriteData2.name);
				}
			}
			k++;
		}
		return betterList;
	}

	// Token: 0x06000D3B RID: 3387 RVA: 0x000710AC File Offset: 0x0006F2AC
	private bool References(UIAtlas atlas)
	{
		return !(atlas == null) && (atlas == this || (this.replacement != null && this.replacement.References(atlas)));
	}

	// Token: 0x06000D3C RID: 3388 RVA: 0x000710F8 File Offset: 0x0006F2F8
	public static bool CheckIfRelated(UIAtlas a, UIAtlas b)
	{
		return !(a == null) && !(b == null) && (a == b || a.References(b) || b.References(a));
	}

	// Token: 0x06000D3D RID: 3389 RVA: 0x00071144 File Offset: 0x0006F344
	public void MarkAsChanged()
	{
		if (this.replacement != null)
		{
			this.replacement.MarkAsChanged();
		}
		UISprite[] array = NGUITools.FindActive<UISprite>();
		int i = 0;
		int num = array.Length;
		while (i < num)
		{
			UISprite uisprite = array[i];
			if (UIAtlas.CheckIfRelated(this, uisprite.atlas))
			{
				UIAtlas atlas = uisprite.atlas;
				uisprite.atlas = null;
				uisprite.atlas = atlas;
			}
			i++;
		}
		UIFont[] array2 = Resources.FindObjectsOfTypeAll(typeof(UIFont)) as UIFont[];
		int j = 0;
		int num2 = array2.Length;
		while (j < num2)
		{
			UIFont uifont = array2[j];
			if (UIAtlas.CheckIfRelated(this, uifont.atlas))
			{
				UIAtlas atlas2 = uifont.atlas;
				uifont.atlas = null;
				uifont.atlas = atlas2;
			}
			j++;
		}
		UILabel[] array3 = NGUITools.FindActive<UILabel>();
		int k = 0;
		int num3 = array3.Length;
		while (k < num3)
		{
			UILabel uilabel = array3[k];
			if (uilabel.bitmapFont != null && UIAtlas.CheckIfRelated(this, uilabel.bitmapFont.atlas))
			{
				UIFont bitmapFont = uilabel.bitmapFont;
				uilabel.bitmapFont = null;
				uilabel.bitmapFont = bitmapFont;
			}
			k++;
		}
	}

	// Token: 0x06000D3E RID: 3390 RVA: 0x0007128C File Offset: 0x0006F48C
	private bool Upgrade()
	{
		if (this.replacement)
		{
			return this.replacement.Upgrade();
		}
		if (this.mSprites.Count == 0 && this.sprites.Count > 0 && this.material)
		{
			Texture mainTexture = this.material.mainTexture;
			int width = (!(mainTexture != null)) ? 512 : mainTexture.width;
			int height = (!(mainTexture != null)) ? 512 : mainTexture.height;
			for (int i = 0; i < this.sprites.Count; i++)
			{
				UIAtlas.Sprite sprite = this.sprites[i];
				Rect outer = sprite.outer;
				Rect inner = sprite.inner;
				if (this.mCoordinates == UIAtlas.Coordinates.TexCoords)
				{
					NGUIMath.ConvertToPixels(outer, width, height, true);
					NGUIMath.ConvertToPixels(inner, width, height, true);
				}
				UISpriteData uispriteData = new UISpriteData();
				uispriteData.name = sprite.name;
				uispriteData.x = Mathf.RoundToInt(outer.xMin);
				uispriteData.y = Mathf.RoundToInt(outer.yMin);
				uispriteData.width = Mathf.RoundToInt(outer.width);
				uispriteData.height = Mathf.RoundToInt(outer.height);
				uispriteData.paddingLeft = Mathf.RoundToInt(sprite.paddingLeft * outer.width);
				uispriteData.paddingRight = Mathf.RoundToInt(sprite.paddingRight * outer.width);
				uispriteData.paddingBottom = Mathf.RoundToInt(sprite.paddingBottom * outer.height);
				uispriteData.paddingTop = Mathf.RoundToInt(sprite.paddingTop * outer.height);
				uispriteData.borderLeft = Mathf.RoundToInt(inner.xMin - outer.xMin);
				uispriteData.borderRight = Mathf.RoundToInt(outer.xMax - inner.xMax);
				uispriteData.borderBottom = Mathf.RoundToInt(outer.yMax - inner.yMax);
				uispriteData.borderTop = Mathf.RoundToInt(inner.yMin - outer.yMin);
				this.mSprites.Add(uispriteData);
			}
			this.sprites.Clear();
			return true;
		}
		return false;
	}

	// Token: 0x04000A5F RID: 2655
	[SerializeField]
	[HideInInspector]
	private Material material;

	// Token: 0x04000A60 RID: 2656
	[SerializeField]
	[HideInInspector]
	private List<UISpriteData> mSprites = new List<UISpriteData>();

	// Token: 0x04000A61 RID: 2657
	[SerializeField]
	[HideInInspector]
	private float mPixelSize = 1f;

	// Token: 0x04000A62 RID: 2658
	[HideInInspector]
	[SerializeField]
	private UIAtlas mReplacement;

	// Token: 0x04000A63 RID: 2659
	[SerializeField]
	[HideInInspector]
	private UIAtlas.Coordinates mCoordinates;

	// Token: 0x04000A64 RID: 2660
	[SerializeField]
	[HideInInspector]
	private List<UIAtlas.Sprite> sprites = new List<UIAtlas.Sprite>();

	// Token: 0x04000A65 RID: 2661
	private int mPMA = -1;

	// Token: 0x04000A66 RID: 2662
	private Dictionary<string, int> mSpriteIndices = new Dictionary<string, int>();

	// Token: 0x0200016D RID: 365
	[Serializable]
	private class Sprite
	{
		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000D41 RID: 3393 RVA: 0x00071550 File Offset: 0x0006F750
		public bool hasPadding
		{
			get
			{
				return this.paddingLeft != 0f || this.paddingRight != 0f || this.paddingTop != 0f || this.paddingBottom != 0f;
			}
		}

		// Token: 0x04000A68 RID: 2664
		public string name = "Unity Bug";

		// Token: 0x04000A69 RID: 2665
		public Rect outer = new Rect(0f, 0f, 1f, 1f);

		// Token: 0x04000A6A RID: 2666
		public Rect inner = new Rect(0f, 0f, 1f, 1f);

		// Token: 0x04000A6B RID: 2667
		public bool rotated;

		// Token: 0x04000A6C RID: 2668
		public float paddingLeft;

		// Token: 0x04000A6D RID: 2669
		public float paddingRight;

		// Token: 0x04000A6E RID: 2670
		public float paddingTop;

		// Token: 0x04000A6F RID: 2671
		public float paddingBottom;
	}

	// Token: 0x0200016E RID: 366
	private enum Coordinates
	{
		// Token: 0x04000A71 RID: 2673
		Pixels,
		// Token: 0x04000A72 RID: 2674
		TexCoords
	}
}
