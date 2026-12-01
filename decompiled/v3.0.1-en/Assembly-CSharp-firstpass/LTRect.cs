using System;
using UnityEngine;

// Token: 0x020006D5 RID: 1749
public class LTRect
{
	// Token: 0x060030BD RID: 12477 RVA: 0x000CDD34 File Offset: 0x000CBF34
	public LTRect(float x, float y, float width, float height)
	{
		this._rect = new Rect(x, y, width, height);
		this.alpha = 1f;
		this.rotation = 0f;
		this.rotateEnabled = (this.alphaEnabled = false);
	}

	// Token: 0x060030BE RID: 12478 RVA: 0x000CDD80 File Offset: 0x000CBF80
	public LTRect(float x, float y, float width, float height, float alpha)
	{
		this._rect = new Rect(x, y, width, height);
		this.alpha = alpha;
		this.rotation = 0f;
		this.rotateEnabled = (this.alphaEnabled = false);
	}

	// Token: 0x060030BF RID: 12479 RVA: 0x000CDDC8 File Offset: 0x000CBFC8
	public LTRect(float x, float y, float width, float height, float alpha, float rotation)
	{
		this._rect = new Rect(x, y, width, height);
		this.alpha = alpha;
		this.rotation = rotation;
		this.rotateEnabled = (this.alphaEnabled = false);
		if (rotation != 0f)
		{
			this.rotateEnabled = true;
			this.resetForRotation();
		}
	}

	// Token: 0x060030C0 RID: 12480 RVA: 0x000CDE24 File Offset: 0x000CC024
	public void resetForRotation()
	{
		if (this.pivot == Vector2.zero)
		{
			this.pivot = new Vector2(this._rect.x + this._rect.width * 0.5f, this._rect.y + this._rect.height * 0.5f);
			this._rect.x = this._rect.x + -this.pivot.x;
			this._rect.y = this._rect.y + -this.pivot.y;
		}
	}

	// Token: 0x170007E4 RID: 2020
	// (get) Token: 0x060030C1 RID: 12481 RVA: 0x000CDEC8 File Offset: 0x000CC0C8
	// (set) Token: 0x060030C2 RID: 12482 RVA: 0x000CDFD4 File Offset: 0x000CC1D4
	public Rect rect
	{
		get
		{
			if (this.rotateEnabled)
			{
				if (this.rotateFinished)
				{
					this.rotateFinished = false;
					this.rotateEnabled = false;
					this._rect.x = this._rect.x + this.pivot.x;
					this._rect.y = this._rect.y + this.pivot.y;
					this.pivot = Vector2.zero;
					GUI.matrix = Matrix4x4.identity;
				}
				else
				{
					Matrix4x4 identity = Matrix4x4.identity;
					identity.SetTRS(this.pivot, Quaternion.Euler(0f, 0f, this.rotation), Vector3.one);
					GUI.matrix = identity;
				}
			}
			else if (this.alphaEnabled)
			{
				GUI.color = new Color(GUI.color.r, GUI.color.g, GUI.color.b, this.alpha);
			}
			return this._rect;
		}
		set
		{
			this._rect = value;
		}
	}

	// Token: 0x04001F02 RID: 7938
	public Rect _rect;

	// Token: 0x04001F03 RID: 7939
	public float alpha;

	// Token: 0x04001F04 RID: 7940
	public float rotation;

	// Token: 0x04001F05 RID: 7941
	public Vector2 pivot;

	// Token: 0x04001F06 RID: 7942
	public bool rotateEnabled;

	// Token: 0x04001F07 RID: 7943
	public bool rotateFinished;

	// Token: 0x04001F08 RID: 7944
	public bool alphaEnabled;
}
