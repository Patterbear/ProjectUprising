using System;
using UnityEngine;

// Token: 0x02000B1E RID: 2846
public class UIRectContainer : UIWidget
{
	// Token: 0x17000DCD RID: 3533
	// (get) Token: 0x060056F6 RID: 22262 RVA: 0x001C00F8 File Offset: 0x001BE2F8
	public override Vector3[] localCorners
	{
		get
		{
			this.RefreshSize();
			return this._localCorners;
		}
	}

	// Token: 0x17000DCE RID: 3534
	// (get) Token: 0x060056F7 RID: 22263 RVA: 0x001C0108 File Offset: 0x001BE308
	public override Vector3[] worldCorners
	{
		get
		{
			this.RefreshSize();
			return this._worldCorners;
		}
	}

	// Token: 0x17000DCF RID: 3535
	// (get) Token: 0x060056F8 RID: 22264 RVA: 0x001C0118 File Offset: 0x001BE318
	public override bool canBeAnchored
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000DD0 RID: 3536
	// (get) Token: 0x060056F9 RID: 22265 RVA: 0x001C011C File Offset: 0x001BE31C
	public override int minHeight
	{
		get
		{
			return 0;
		}
	}

	// Token: 0x17000DD1 RID: 3537
	// (get) Token: 0x060056FA RID: 22266 RVA: 0x001C0120 File Offset: 0x001BE320
	public override int minWidth
	{
		get
		{
			return 0;
		}
	}

	// Token: 0x060056FB RID: 22267 RVA: 0x001C0124 File Offset: 0x001BE324
	[ContextMenu("Execute")]
	public void ForceRefreshBounds()
	{
		this.CleanupCallbacks();
		this._childrenRects = base.GetComponentsInChildren<UIWidget>(true);
		for (int i = 0; i < this._childrenRects.Length; i++)
		{
			if (this._childrenRects[i] != this)
			{
				UIWidget uiwidget = this._childrenRects[i];
				uiwidget.onChange = (UIWidget.OnDimensionsChanged)Delegate.Combine(uiwidget.onChange, new UIWidget.OnDimensionsChanged(this.OnChanged));
			}
		}
		this.RefreshSize();
	}

	// Token: 0x060056FC RID: 22268 RVA: 0x001C01A0 File Offset: 0x001BE3A0
	protected override void Awake()
	{
		base.Awake();
		this.ForceRefreshBounds();
	}

	// Token: 0x060056FD RID: 22269 RVA: 0x001C01B0 File Offset: 0x001BE3B0
	private void OnChanged()
	{
		this.RefreshSize();
		if (this.onChange != null)
		{
			this.onChange();
		}
		if (this.autoResizeBoxCollider)
		{
			base.ResizeCollider();
		}
	}

	// Token: 0x060056FE RID: 22270 RVA: 0x001C01E0 File Offset: 0x001BE3E0
	private void RefreshSize()
	{
		Bounds worldBounds = this.GetWorldBounds();
		this._worldCorners[0] = worldBounds.min;
		this._worldCorners[1] = new Vector3(worldBounds.min.x, worldBounds.max.y);
		this._worldCorners[2] = worldBounds.max;
		this._worldCorners[3] = new Vector3(worldBounds.max.x, worldBounds.min.y);
		for (int i = 0; i < 4; i++)
		{
			this._localCorners[i] = base.cachedTransform.InverseTransformPoint(this._worldCorners[i]);
		}
	}

	// Token: 0x060056FF RID: 22271 RVA: 0x001C02D0 File Offset: 0x001BE4D0
	private Bounds GetWorldBounds()
	{
		Bounds result = default(Bounds);
		bool flag = false;
		if (this._childrenRects != null)
		{
			for (int i = 0; i < this._childrenRects.Length; i++)
			{
				UIWidget uiwidget = this._childrenRects[i];
				if (uiwidget != null && uiwidget != this && ((uiwidget.gameObject.activeInHierarchy && uiwidget.enabled) || this.includeDisabled))
				{
					Vector3[] worldCorners = uiwidget.worldCorners;
					for (int j = 0; j < 4; j++)
					{
						if (!flag)
						{
							result.SetMinMax(worldCorners[j], worldCorners[j]);
							flag = true;
						}
						else
						{
							result.Encapsulate(worldCorners[j]);
						}
					}
				}
			}
		}
		if (!flag || result.size.x == 0f || result.size.y == 0f)
		{
			result = new Bounds(base.transform.position, Vector3.one * 0.0013020834f);
		}
		this.mWidth = Mathf.CeilToInt(result.size.x);
		this.mHeight = Mathf.CeilToInt(result.size.y);
		return result;
	}

	// Token: 0x06005700 RID: 22272 RVA: 0x001C0448 File Offset: 0x001BE648
	public override Vector3[] GetSides(Transform relativeTo)
	{
		Bounds worldBounds = this.GetWorldBounds();
		float x = worldBounds.min.x;
		float x2 = worldBounds.max.x;
		float y = worldBounds.min.y;
		float y2 = worldBounds.max.y;
		float x3 = (x + x2) / 2f;
		float y3 = (y + y2) / 2f;
		Vector3[] array = new Vector3[]
		{
			new Vector3(x, y3, 0f),
			new Vector3(x3, y2, 0f),
			new Vector3(x2, y3, 0f),
			new Vector3(x3, y, 0f)
		};
		if (relativeTo != null)
		{
			for (int i = 0; i < 4; i++)
			{
				array[i] = relativeTo.InverseTransformPoint(array[i]);
			}
		}
		return array;
	}

	// Token: 0x06005701 RID: 22273 RVA: 0x001C056C File Offset: 0x001BE76C
	public override void SetRect(float x, float y, float width, float height)
	{
	}

	// Token: 0x06005702 RID: 22274 RVA: 0x001C0570 File Offset: 0x001BE770
	private void OnDestroy()
	{
		this.CleanupCallbacks();
	}

	// Token: 0x06005703 RID: 22275 RVA: 0x001C0578 File Offset: 0x001BE778
	private void CleanupCallbacks()
	{
		if (this._childrenRects != null)
		{
			for (int i = 0; i < this._childrenRects.Length; i++)
			{
				if (this._childrenRects[i] != null)
				{
					UIWidget uiwidget = this._childrenRects[i];
					uiwidget.onChange = (UIWidget.OnDimensionsChanged)Delegate.Remove(uiwidget.onChange, new UIWidget.OnDimensionsChanged(this.OnChanged));
				}
			}
		}
	}

	// Token: 0x04005BB9 RID: 23481
	private Vector3[] _localCorners = new Vector3[4];

	// Token: 0x04005BBA RID: 23482
	private Vector3[] _worldCorners = new Vector3[4];

	// Token: 0x04005BBB RID: 23483
	public bool includeDisabled;

	// Token: 0x04005BBC RID: 23484
	private UIWidget[] _childrenRects;
}
