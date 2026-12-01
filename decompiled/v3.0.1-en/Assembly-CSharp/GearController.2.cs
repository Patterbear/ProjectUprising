using System;
using System.Collections;
using UnityEngine;

// Token: 0x020009D0 RID: 2512
public abstract class GearController<T> : GearController, ITooltippable<T>, ITooltippable where T : GearInstance
{
	// Token: 0x140000D1 RID: 209
	// (add) Token: 0x06004C8C RID: 19596 RVA: 0x00189C30 File Offset: 0x00187E30
	// (remove) Token: 0x06004C8D RID: 19597 RVA: 0x00189C4C File Offset: 0x00187E4C
	public event Action<bool, bool> OnPressEvent;

	// Token: 0x140000D2 RID: 210
	// (add) Token: 0x06004C8E RID: 19598 RVA: 0x00189C68 File Offset: 0x00187E68
	// (remove) Token: 0x06004C8F RID: 19599 RVA: 0x00189C84 File Offset: 0x00187E84
	public event Action<bool> OnDragEvent;

	// Token: 0x17000C89 RID: 3209
	// (get) Token: 0x06004C90 RID: 19600 RVA: 0x00189CA0 File Offset: 0x00187EA0
	public T GearInstance
	{
		get
		{
			return this._gearInstance;
		}
	}

	// Token: 0x17000C8A RID: 3210
	// (get) Token: 0x06004C91 RID: 19601 RVA: 0x00189CA8 File Offset: 0x00187EA8
	public T TooltipData
	{
		get
		{
			return this._gearInstance;
		}
	}

	// Token: 0x17000C8B RID: 3211
	// (get) Token: 0x06004C92 RID: 19602 RVA: 0x00189CB0 File Offset: 0x00187EB0
	public override bool IsHighlighted
	{
		get
		{
			return (this._isPressed || base.IsDragged) && base.DisplayMode.IsListScreen();
		}
	}

	// Token: 0x17000C8C RID: 3212
	// (get) Token: 0x06004C93 RID: 19603 RVA: 0x00189CE4 File Offset: 0x00187EE4
	public virtual bool shouldStackItems
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000C8D RID: 3213
	// (get) Token: 0x06004C94 RID: 19604 RVA: 0x00189CE8 File Offset: 0x00187EE8
	protected virtual bool UseDoubleClickDelay
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000C8E RID: 3214
	// (get) Token: 0x06004C95 RID: 19605 RVA: 0x00189CEC File Offset: 0x00187EEC
	protected new FusionDragDropInventory<T> ParentInventory
	{
		get
		{
			if (this._parentDragDropInventory == null)
			{
				this._parentDragDropInventory = (base.ParentInventory as FusionDragDropInventory<T>);
			}
			return this._parentDragDropInventory;
		}
	}

	// Token: 0x06004C96 RID: 19606 RVA: 0x00189D24 File Offset: 0x00187F24
	public void SetGearInstance(T gearInstance)
	{
		this.SetGearInstance(base.DisplayMode, gearInstance);
	}

	// Token: 0x06004C97 RID: 19607 RVA: 0x00189D34 File Offset: 0x00187F34
	protected override void SetGearIcon()
	{
		this.gearIcon.SetInstance(this.GearInstance, 1);
	}

	// Token: 0x06004C98 RID: 19608 RVA: 0x00189D50 File Offset: 0x00187F50
	public void SetGearInstance(eGearDisplayMode mode, T gearInstance)
	{
		if (this.selectedFrame != null)
		{
			this.selectedFrame.enabled = false;
		}
		this._gearInstance = gearInstance;
		base.SetDisplayMode(mode, true);
		base.UpdateTexture();
	}

	// Token: 0x06004C99 RID: 19609 RVA: 0x00189D90 File Offset: 0x00187F90
	public sealed override void SetGearInstance(eGearDisplayMode mode, GearController controller)
	{
		if (controller is GearController<T>)
		{
			this.SetGearInstance(mode, (controller as GearController<T>).GearInstance);
			return;
		}
		throw new InvalidCastException(string.Format("Could not cast to type GearController<{0}>", typeof(T).ToString()));
	}

	// Token: 0x06004C9A RID: 19610 RVA: 0x00189DE0 File Offset: 0x00187FE0
	public virtual void OnItemClick()
	{
		if (this.preventClick)
		{
			return;
		}
		if (this._wasTooltipped)
		{
			this._wasTooltipped = false;
			return;
		}
		if (this.ParentInventory != null)
		{
			if (this.UseDoubleClickDelay)
			{
				this._didDoubleClick = false;
				this.ShowClickFeedback(true);
				if (!FTETutorialManager.Instance.IsTutorialOngoing)
				{
					base.StartCoroutine(this.SingleClickCoroutine(delegate
					{
						this.ParentInventory.HandleSelect(this);
					}));
				}
			}
			else
			{
				this.ParentInventory.HandleSelect(this);
			}
		}
		if (this.useClickAutoEquip && this.ParentInventory != null)
		{
			this.ParentInventory.HandleAutoEquip(this);
		}
	}

	// Token: 0x06004C9B RID: 19611 RVA: 0x00189E98 File Offset: 0x00188098
	public IEnumerator SingleClickCoroutine(Action action)
	{
		yield return new WaitForSeconds(0.25f);
		if (!this._didDoubleClick)
		{
			action();
		}
		yield break;
	}

	// Token: 0x06004C9C RID: 19612 RVA: 0x00189EC4 File Offset: 0x001880C4
	public void OnItemDoubleClick()
	{
		if (this.preventDoubleClick)
		{
			return;
		}
		if (FTETutorialManager.Instance.IsTutorialOngoing)
		{
			return;
		}
		if (this.UseDoubleClickDelay)
		{
			this._didDoubleClick = true;
			this.ShowClickFeedback(false);
			base.StopAllCoroutines();
		}
		if (this.useDoubleClickAutoEquip && this.ParentInventory != null)
		{
			this.ParentInventory.HandleAutoEquip(this);
		}
	}

	// Token: 0x06004C9D RID: 19613 RVA: 0x00189F34 File Offset: 0x00188134
	protected virtual void ShowClickFeedback(bool show)
	{
	}

	// Token: 0x06004C9E RID: 19614 RVA: 0x00189F38 File Offset: 0x00188138
	public virtual void SetSelected(bool isSelected)
	{
		if (this._selectedIcon != null)
		{
			this._isSelected = isSelected;
			this._selectedIcon.SetActive(this._isSelected);
		}
	}

	// Token: 0x06004C9F RID: 19615 RVA: 0x00189F64 File Offset: 0x00188164
	protected virtual void OnSelected(bool selected)
	{
	}

	// Token: 0x06004CA0 RID: 19616 RVA: 0x00189F68 File Offset: 0x00188168
	protected virtual void OnPress(bool isPress)
	{
		this._isPressed = isPress;
		base.UpdateIconStatus();
		if (this.OnPressEvent != null)
		{
			this.OnPressEvent(isPress, this._wasDragged);
		}
	}

	// Token: 0x06004CA1 RID: 19617 RVA: 0x00189FA0 File Offset: 0x001881A0
	protected sealed override void DragStarts()
	{
		if (this.preventDrag)
		{
			return;
		}
		this._wasDragged = true;
		if (this.OnDragEvent != null)
		{
			this.OnDragEvent(true);
		}
		if (this.ParentInventory != null && this.ParentInventory.slotGroup != null)
		{
			this.ParentInventory.OnDragDropStart(this.GearInstance);
		}
	}

	// Token: 0x06004CA2 RID: 19618 RVA: 0x0018A010 File Offset: 0x00188210
	protected sealed override void DragEnds()
	{
		FusionDragDropInventory<T> parentInventory = this.ParentInventory;
		this._wasDragged = false;
		if (this.OnDragEvent != null)
		{
			this.OnDragEvent(false);
		}
		if (parentInventory != null && parentInventory.slotGroup != null)
		{
			parentInventory.OnDragDropEnd();
		}
	}

	// Token: 0x04005142 RID: 20802
	private const float kMaxDoubleClickDuration = 0.25f;

	// Token: 0x04005143 RID: 20803
	private T _gearInstance;

	// Token: 0x04005144 RID: 20804
	protected bool _isSelected;

	// Token: 0x04005145 RID: 20805
	protected bool _isPressed;

	// Token: 0x04005146 RID: 20806
	protected bool _wasDragged;

	// Token: 0x04005147 RID: 20807
	public bool useClickAutoEquip;

	// Token: 0x04005148 RID: 20808
	public bool useDoubleClickAutoEquip = true;

	// Token: 0x04005149 RID: 20809
	private FusionDragDropInventory<T> _parentDragDropInventory;

	// Token: 0x0400514A RID: 20810
	private bool _didDoubleClick;
}
