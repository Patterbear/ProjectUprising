using System;
using EB;
using UnityEngine;

// Token: 0x0200018E RID: 398
[AddComponentMenu("NGUI/UI/NGUI Texture")]
[ExecuteInEditMode]
public class UITexture : UIBasicSprite
{
	// Token: 0x17000227 RID: 551
	// (get) Token: 0x06000EE6 RID: 3814 RVA: 0x0007E408 File Offset: 0x0007C608
	// (set) Token: 0x06000EE7 RID: 3815 RVA: 0x0007E454 File Offset: 0x0007C654
	private Material mMat
	{
		get
		{
			if (this._cachedMaterial == null)
			{
				this._cachedMaterial = ((!string.IsNullOrEmpty(this.mMaterialReference)) ? FusionLoader.Load<Material>(this.mMaterialReference, eFileExtension.MAT) : null);
			}
			return this._cachedMaterial;
		}
		set
		{
			this._cachedMaterial = value;
		}
	}

	// Token: 0x17000228 RID: 552
	// (get) Token: 0x06000EE8 RID: 3816 RVA: 0x0007E460 File Offset: 0x0007C660
	// (set) Token: 0x06000EE9 RID: 3817 RVA: 0x0007E4A4 File Offset: 0x0007C6A4
	public override Texture mainTexture
	{
		get
		{
			if (this.mTexture != null)
			{
				return this.mTexture;
			}
			if (this.mMat != null)
			{
				return this.mMat.mainTexture;
			}
			return null;
		}
		set
		{
			if (this.mTexture != value)
			{
				base.RemoveFromPanel();
				this.mTexture = value;
				this.mPMA = -1;
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x17000229 RID: 553
	// (get) Token: 0x06000EEA RID: 3818 RVA: 0x0007E4D4 File Offset: 0x0007C6D4
	// (set) Token: 0x06000EEB RID: 3819 RVA: 0x0007E4DC File Offset: 0x0007C6DC
	public override Material material
	{
		get
		{
			return this.mMat;
		}
		set
		{
			if (this.mMat != value)
			{
				base.RemoveFromPanel();
				this.mShader = null;
				this.mMat = value;
				this.mPMA = -1;
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x1700022A RID: 554
	// (get) Token: 0x06000EEC RID: 3820 RVA: 0x0007E51C File Offset: 0x0007C71C
	// (set) Token: 0x06000EED RID: 3821 RVA: 0x0007E570 File Offset: 0x0007C770
	public override Shader shader
	{
		get
		{
			if (this.mMat != null)
			{
				return this.mMat.shader;
			}
			if (this.mShader == null)
			{
				this.mShader = Shader.Find("Unlit/Transparent Colored");
			}
			return this.mShader;
		}
		set
		{
			if (this.mShader != value)
			{
				base.RemoveFromPanel();
				this.mShader = value;
				this.mPMA = -1;
				this.mMat = null;
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x1700022B RID: 555
	// (get) Token: 0x06000EEE RID: 3822 RVA: 0x0007E5B0 File Offset: 0x0007C7B0
	public override bool premultipliedAlpha
	{
		get
		{
			if (this.mPMA == -1)
			{
				Material material = this.material;
				this.mPMA = ((!(material != null) || !(material.shader != null) || !material.shader.name.Contains("Premultiplied")) ? 0 : 1);
			}
			return this.mPMA == 1;
		}
	}

	// Token: 0x1700022C RID: 556
	// (get) Token: 0x06000EEF RID: 3823 RVA: 0x0007E620 File Offset: 0x0007C820
	// (set) Token: 0x06000EF0 RID: 3824 RVA: 0x0007E628 File Offset: 0x0007C828
	public override Vector4 border
	{
		get
		{
			return this.mBorder;
		}
		set
		{
			if (this.mBorder != value)
			{
				this.mBorder = value;
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x1700022D RID: 557
	// (get) Token: 0x06000EF1 RID: 3825 RVA: 0x0007E648 File Offset: 0x0007C848
	// (set) Token: 0x06000EF2 RID: 3826 RVA: 0x0007E650 File Offset: 0x0007C850
	public Rect uvRect
	{
		get
		{
			return this.mRect;
		}
		set
		{
			if (this.mRect != value)
			{
				this.mRect = value;
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x1700022E RID: 558
	// (get) Token: 0x06000EF3 RID: 3827 RVA: 0x0007E670 File Offset: 0x0007C870
	public override Vector4 drawingDimensions
	{
		get
		{
			Vector2 pivotOffset = base.pivotOffset;
			float num = -pivotOffset.x * (float)this.mWidth;
			float num2 = -pivotOffset.y * (float)this.mHeight;
			float num3 = num + (float)this.mWidth;
			float num4 = num2 + (float)this.mHeight;
			if (this.mTexture != null && this.mType != UIBasicSprite.Type.Tiled)
			{
				int width = this.mTexture.width;
				int height = this.mTexture.height;
				int num5 = 0;
				int num6 = 0;
				float num7 = 1f;
				float num8 = 1f;
				if (width > 0 && height > 0 && (this.mType == UIBasicSprite.Type.Simple || this.mType == UIBasicSprite.Type.Filled))
				{
					if ((width & 1) != 0)
					{
						num5++;
					}
					if ((height & 1) != 0)
					{
						num6++;
					}
					num7 = 1f / (float)width * (float)this.mWidth;
					num8 = 1f / (float)height * (float)this.mHeight;
				}
				if (this.mFlip == UIBasicSprite.Flip.Horizontally || this.mFlip == UIBasicSprite.Flip.Both)
				{
					num += (float)num5 * num7;
				}
				else
				{
					num3 -= (float)num5 * num7;
				}
				if (this.mFlip == UIBasicSprite.Flip.Vertically || this.mFlip == UIBasicSprite.Flip.Both)
				{
					num2 += (float)num6 * num8;
				}
				else
				{
					num4 -= (float)num6 * num8;
				}
			}
			Vector4 border = this.border;
			float num9 = border.x + border.z;
			float num10 = border.y + border.w;
			float x = Mathf.Lerp(num, num3 - num9, this.mDrawRegion.x);
			float y = Mathf.Lerp(num2, num4 - num10, this.mDrawRegion.y);
			float z = Mathf.Lerp(num + num9, num3, this.mDrawRegion.z);
			float w = Mathf.Lerp(num2 + num10, num4, this.mDrawRegion.w);
			return new Vector4(x, y, z, w);
		}
	}

	// Token: 0x06000EF4 RID: 3828 RVA: 0x0007E868 File Offset: 0x0007CA68
	public override void MakePixelPerfect()
	{
		base.MakePixelPerfect();
		if (this.mType == UIBasicSprite.Type.Tiled)
		{
			return;
		}
		Texture mainTexture = this.mainTexture;
		if (mainTexture == null)
		{
			return;
		}
		if ((this.mType == UIBasicSprite.Type.Simple || this.mType == UIBasicSprite.Type.Filled || !base.hasBorder) && mainTexture != null)
		{
			int num = mainTexture.width;
			int num2 = mainTexture.height;
			if ((num & 1) == 1)
			{
				num++;
			}
			if ((num2 & 1) == 1)
			{
				num2++;
			}
			base.width = num;
			base.height = num2;
		}
	}

	// Token: 0x06000EF5 RID: 3829 RVA: 0x0007E900 File Offset: 0x0007CB00
	public override void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols)
	{
		Texture mainTexture = this.mainTexture;
		if (mainTexture == null)
		{
			return;
		}
		Rect rect = new Rect(this.mRect.x * (float)mainTexture.width, this.mRect.y * (float)mainTexture.height, (float)mainTexture.width * this.mRect.width, (float)mainTexture.height * this.mRect.height);
		Rect inner = rect;
		Vector4 border = this.border;
		inner.xMin += border.x;
		inner.yMin += border.y;
		inner.xMax -= border.z;
		inner.yMax -= border.w;
		float num = 1f / (float)mainTexture.width;
		float num2 = 1f / (float)mainTexture.height;
		rect.xMin *= num;
		rect.xMax *= num;
		rect.yMin *= num2;
		rect.yMax *= num2;
		inner.xMin *= num;
		inner.xMax *= num;
		inner.yMin *= num2;
		inner.yMax *= num2;
		int size = verts.size;
		base.Fill(verts, uvs, cols, rect, inner);
		if (this.onPostFill != null)
		{
			this.onPostFill(this, size, verts, uvs, cols);
		}
	}

	// Token: 0x04000BDD RID: 3037
	[HideInInspector]
	[SerializeField]
	private Rect mRect = new Rect(0f, 0f, 1f, 1f);

	// Token: 0x04000BDE RID: 3038
	[SerializeField]
	[HideInInspector]
	private Texture mTexture;

	// Token: 0x04000BDF RID: 3039
	[HideInInspector]
	[SerializeField]
	private Shader mShader;

	// Token: 0x04000BE0 RID: 3040
	[SerializeField]
	[HideInInspector]
	private Vector4 mBorder = Vector4.zero;

	// Token: 0x04000BE1 RID: 3041
	[SerializeField]
	[HideInInspector]
	private string mMaterialReference;

	// Token: 0x04000BE2 RID: 3042
	private Material _cachedMaterial;

	// Token: 0x04000BE3 RID: 3043
	[NonSerialized]
	private int mPMA = -1;
}
