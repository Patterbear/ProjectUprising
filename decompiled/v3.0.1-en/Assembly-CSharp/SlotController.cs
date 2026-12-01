using System;
using UnityEngine;

// Token: 0x020009E1 RID: 2529
public abstract class SlotController : MonoBehaviour
{
	// Token: 0x17000C98 RID: 3224
	// (get) Token: 0x06004D0C RID: 19724 RVA: 0x0018C3D0 File Offset: 0x0018A5D0
	// (set) Token: 0x06004D0D RID: 19725 RVA: 0x0018C3E0 File Offset: 0x0018A5E0
	public bool ShowElementHighLight
	{
		get
		{
			return this.gearController.ShowElementHighLight;
		}
		set
		{
			this.gearController.ShowElementHighLight = value;
		}
	}

	// Token: 0x17000C99 RID: 3225
	// (get) Token: 0x06004D0E RID: 19726
	public abstract int SlotNumber { get; }

	// Token: 0x06004D0F RID: 19727 RVA: 0x0018C3F0 File Offset: 0x0018A5F0
	public void SetHighlight(bool highlight)
	{
		if (this.highlightFrame != null)
		{
			NGUITools.SetActive(this.highlightFrame, highlight);
		}
	}

	// Token: 0x06004D10 RID: 19728 RVA: 0x0018C410 File Offset: 0x0018A610
	protected virtual void Awake()
	{
		if (this.gearController == null)
		{
			this.gearController = base.GetComponent<GearController>();
		}
		this.PrepareComponents();
	}

	// Token: 0x06004D11 RID: 19729 RVA: 0x0018C438 File Offset: 0x0018A638
	protected void PrepareComponents()
	{
		this._itemInventoryComponent = PlayerManager.LocalPlayerController().ItemInventory;
		this._spiritInventoryComponent = PlayerManager.LocalPlayerController().SpiritInventory;
		this._abilityComponent = PlayerManager.LocalPlayerController().AbilityComponent;
	}

	// Token: 0x040051A2 RID: 20898
	public GameObject highlightFrame;

	// Token: 0x040051A3 RID: 20899
	public GearController gearController;

	// Token: 0x040051A4 RID: 20900
	public bool hideGearWhenEmpty = true;

	// Token: 0x040051A5 RID: 20901
	protected ItemInventoryComponent _itemInventoryComponent;

	// Token: 0x040051A6 RID: 20902
	protected SpiritInventoryComponent _spiritInventoryComponent;

	// Token: 0x040051A7 RID: 20903
	protected AbilityComponent _abilityComponent;
}
