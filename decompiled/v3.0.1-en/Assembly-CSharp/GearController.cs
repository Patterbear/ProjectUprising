using System;
using UnityEngine;

// Token: 0x020009CF RID: 2511
public abstract class GearController : MonoBehaviour, ITooltippable
{
	// Token: 0x17000C7B RID: 3195
	// (get) Token: 0x06004C67 RID: 19559 RVA: 0x001898C0 File Offset: 0x00187AC0
	// (set) Token: 0x06004C68 RID: 19560 RVA: 0x001898C8 File Offset: 0x00187AC8
	public bool ShowElementHighLight { get; set; }

	// Token: 0x17000C7C RID: 3196
	// (get) Token: 0x06004C69 RID: 19561
	protected abstract GearModel Model { get; }

	// Token: 0x17000C7D RID: 3197
	// (get) Token: 0x06004C6A RID: 19562 RVA: 0x001898D4 File Offset: 0x00187AD4
	protected CharacterRecord Character
	{
		get
		{
			if (this._character == null)
			{
				this._character = CharacterManager.Instance.CurrentCharacter;
			}
			return this._character;
		}
	}

	// Token: 0x17000C7E RID: 3198
	// (get) Token: 0x06004C6B RID: 19563 RVA: 0x001898F8 File Offset: 0x00187AF8
	public FusionDragDropInventory ParentInventory
	{
		get
		{
			if (this._parentDragDropInventory == null)
			{
				this._parentDragDropInventory = base.GetComponentInParent<FusionDragDropInventory>();
			}
			return this._parentDragDropInventory;
		}
	}

	// Token: 0x17000C7F RID: 3199
	// (get) Token: 0x06004C6C RID: 19564 RVA: 0x00189920 File Offset: 0x00187B20
	// (set) Token: 0x06004C6D RID: 19565 RVA: 0x00189928 File Offset: 0x00187B28
	public bool IsDragged
	{
		get
		{
			return this._isDragged;
		}
		set
		{
			if (this._isDragged != value)
			{
				this._isDragged = value;
				if (value)
				{
					this.DragStarts();
				}
				else
				{
					this.DragEnds();
				}
				this.UpdateIconStatus();
			}
		}
	}

	// Token: 0x17000C80 RID: 3200
	// (get) Token: 0x06004C6E RID: 19566 RVA: 0x00189968 File Offset: 0x00187B68
	// (set) Token: 0x06004C6F RID: 19567 RVA: 0x00189970 File Offset: 0x00187B70
	public eGearDisplayMode DisplayMode { get; protected set; }

	// Token: 0x17000C81 RID: 3201
	// (get) Token: 0x06004C70 RID: 19568
	public abstract bool IsDraggable { get; }

	// Token: 0x17000C82 RID: 3202
	// (get) Token: 0x06004C71 RID: 19569
	public abstract bool IsEquipped { get; }

	// Token: 0x17000C83 RID: 3203
	// (get) Token: 0x06004C72 RID: 19570
	public abstract bool IsGreyedOut { get; }

	// Token: 0x17000C84 RID: 3204
	// (get) Token: 0x06004C73 RID: 19571
	public abstract bool IsHighlighted { get; }

	// Token: 0x17000C85 RID: 3205
	// (get) Token: 0x06004C74 RID: 19572
	public abstract bool IsBlocked { get; }

	// Token: 0x17000C86 RID: 3206
	// (get) Token: 0x06004C75 RID: 19573 RVA: 0x0018997C File Offset: 0x00187B7C
	public UIDragDropItem.Restriction DragDropRestriction
	{
		get
		{
			return (!this.DisplayMode.IsListScreen() || this.ParentInventory.ListContentsFit) ? UIDragDropItem.Restriction.None : UIDragDropItem.Restriction.Horizontal;
		}
	}

	// Token: 0x17000C87 RID: 3207
	// (get) Token: 0x06004C76 RID: 19574 RVA: 0x001899B0 File Offset: 0x00187BB0
	public virtual Color BlockedFrameColor
	{
		get
		{
			return GlobalUIData.Instance.blockedFrameColor;
		}
	}

	// Token: 0x17000C88 RID: 3208
	// (get) Token: 0x06004C77 RID: 19575 RVA: 0x001899BC File Offset: 0x00187BBC
	public virtual Color HighlightFrameColor
	{
		get
		{
			return GlobalUIData.Instance.highlightFrameColor;
		}
	}

	// Token: 0x06004C78 RID: 19576 RVA: 0x001899C8 File Offset: 0x00187BC8
	public virtual void UpdateElementHighLight(bool showHiLight)
	{
	}

	// Token: 0x06004C79 RID: 19577 RVA: 0x001899CC File Offset: 0x00187BCC
	public virtual void SetStackedNumber(int number)
	{
	}

	// Token: 0x06004C7A RID: 19578 RVA: 0x001899D0 File Offset: 0x00187BD0
	public virtual void SetRemainingStackedNumber(int number)
	{
	}

	// Token: 0x06004C7B RID: 19579 RVA: 0x001899D4 File Offset: 0x00187BD4
	public void SetCharacter(CharacterRecord record)
	{
		this._character = record;
		this.SetGearIcon();
	}

	// Token: 0x06004C7C RID: 19580 RVA: 0x001899E4 File Offset: 0x00187BE4
	public void UpdateIconStatus()
	{
		this.SetEquippedStatus(this.IsEquipped);
		this.SetGreyOut(this._isDragged || this.IsGreyedOut);
		this.SetHightLightFrame(this.IsHighlighted);
	}

	// Token: 0x06004C7D RID: 19581 RVA: 0x00189A24 File Offset: 0x00187C24
	public void SetDisplayMode(eGearDisplayMode mode, bool forceUpdateGearInstance = false)
	{
		bool flag = mode != this.DisplayMode || forceUpdateGearInstance;
		if (mode != this.DisplayMode)
		{
			this.DisplayMode = mode;
			this.UpdateIconStatus();
		}
		if (flag)
		{
			this.UpdateGearInstance();
		}
	}

	// Token: 0x06004C7E RID: 19582
	public abstract void SetGearInstance(eGearDisplayMode mode, GearController controller);

	// Token: 0x06004C7F RID: 19583 RVA: 0x00189A68 File Offset: 0x00187C68
	public virtual void OnTooltipped(ITooltipController tooltip)
	{
		this._wasTooltipped = true;
	}

	// Token: 0x06004C80 RID: 19584 RVA: 0x00189A74 File Offset: 0x00187C74
	protected virtual void Awake()
	{
		this._character = CharacterManager.Instance.CurrentCharacter;
		this._itemInventoryComponent = PlayerManager.LocalPlayerController().ItemInventory;
		this._spiritInventoryComponent = PlayerManager.LocalPlayerController().SpiritInventory;
		this._abilityComponent = PlayerManager.LocalPlayerController().AbilityComponent;
		this.SetHightLightFrame(false);
	}

	// Token: 0x06004C81 RID: 19585 RVA: 0x00189AC8 File Offset: 0x00187CC8
	protected void UpdateTexture()
	{
		if (this._isVisible && this.Model != null)
		{
			NGUITools.SetActive(this.gearIcon.gameObject, true);
			this.SetGearIcon();
		}
		else
		{
			NGUITools.SetActive(this.gearIcon.gameObject, false);
		}
	}

	// Token: 0x06004C82 RID: 19586 RVA: 0x00189B20 File Offset: 0x00187D20
	protected virtual void SetGearIcon()
	{
		this.gearIcon.SetModel(this.Model, 1);
	}

	// Token: 0x06004C83 RID: 19587 RVA: 0x00189B34 File Offset: 0x00187D34
	protected void OnSetVisible(bool isVisible)
	{
		if (isVisible != this._isVisible)
		{
			this._isVisible = isVisible;
			this.UpdateTexture();
		}
	}

	// Token: 0x06004C84 RID: 19588 RVA: 0x00189B50 File Offset: 0x00187D50
	protected virtual void DragStarts()
	{
	}

	// Token: 0x06004C85 RID: 19589 RVA: 0x00189B54 File Offset: 0x00187D54
	protected virtual void DragEnds()
	{
	}

	// Token: 0x06004C86 RID: 19590
	protected abstract void UpdateGearInstance();

	// Token: 0x06004C87 RID: 19591 RVA: 0x00189B58 File Offset: 0x00187D58
	private void SetGreyOut(bool greyOut)
	{
		if (this._isVisible && this.gearIcon != null)
		{
			this.gearIcon.SetGreyOut(greyOut);
		}
	}

	// Token: 0x06004C88 RID: 19592 RVA: 0x00189B90 File Offset: 0x00187D90
	protected virtual void SetEquippedStatus(bool equipped)
	{
		if (this._equippedIcon != null)
		{
			this._equippedIcon.SetActive(equipped);
		}
	}

	// Token: 0x06004C89 RID: 19593 RVA: 0x00189BB0 File Offset: 0x00187DB0
	private void SetHightLightFrame(bool isPress)
	{
		if (this.selectedFrame != null && this.DisplayMode != eGearDisplayMode.RecipeIngredient)
		{
			this.selectedFrame.enabled = isPress;
		}
	}

	// Token: 0x06004C8A RID: 19594 RVA: 0x00189BE8 File Offset: 0x00187DE8
	private void SetFrameColor(Color frameColor)
	{
		if (this.selectedFrame != null && this.DisplayMode != eGearDisplayMode.RecipeIngredient)
		{
			this.selectedFrame.color = frameColor;
		}
	}

	// Token: 0x0400512E RID: 20782
	public FusionIcon gearIcon;

	// Token: 0x0400512F RID: 20783
	public UISprite selectedFrame;

	// Token: 0x04005130 RID: 20784
	public GameObject _selectedIcon;

	// Token: 0x04005131 RID: 20785
	public GameObject _equippedIcon;

	// Token: 0x04005132 RID: 20786
	public bool preventClick;

	// Token: 0x04005133 RID: 20787
	public bool preventDrag;

	// Token: 0x04005134 RID: 20788
	public bool preventDoubleClick;

	// Token: 0x04005135 RID: 20789
	[Tooltip("The root game object for the element container")]
	public GameObject elementTypeContainer;

	// Token: 0x04005136 RID: 20790
	[Tooltip("The element icon image uiSprite")]
	public UISprite elementTypeImage;

	// Token: 0x04005137 RID: 20791
	[Tooltip("The element hiLight game object")]
	public UIInsert elementHiLight;

	// Token: 0x04005138 RID: 20792
	protected ItemInventoryComponent _itemInventoryComponent;

	// Token: 0x04005139 RID: 20793
	protected SpiritInventoryComponent _spiritInventoryComponent;

	// Token: 0x0400513A RID: 20794
	protected AbilityComponent _abilityComponent;

	// Token: 0x0400513B RID: 20795
	private CharacterRecord _character;

	// Token: 0x0400513C RID: 20796
	protected bool _wasTooltipped;

	// Token: 0x0400513D RID: 20797
	private FusionDragDropInventory _parentDragDropInventory;

	// Token: 0x0400513E RID: 20798
	private bool _isDragged;

	// Token: 0x0400513F RID: 20799
	private bool _isVisible = true;
}
