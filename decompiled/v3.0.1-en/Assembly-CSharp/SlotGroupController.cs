using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020009E3 RID: 2531
public abstract class SlotGroupController : MonoBehaviour
{
	// Token: 0x17000C9B RID: 3227
	// (get) Token: 0x06004D1F RID: 19743 RVA: 0x0018C59C File Offset: 0x0018A79C
	// (set) Token: 0x06004D20 RID: 19744 RVA: 0x0018C5A4 File Offset: 0x0018A7A4
	public List<eElement> ElementTypes { get; set; }

	// Token: 0x17000C9C RID: 3228
	// (get) Token: 0x06004D21 RID: 19745 RVA: 0x0018C5B0 File Offset: 0x0018A7B0
	public CharacterRecord Record
	{
		get
		{
			return this._record;
		}
	}

	// Token: 0x17000C9D RID: 3229
	// (get) Token: 0x06004D22 RID: 19746 RVA: 0x0018C5B8 File Offset: 0x0018A7B8
	// (set) Token: 0x06004D23 RID: 19747 RVA: 0x0018C5C0 File Offset: 0x0018A7C0
	public eGearDisplayMode MainDisplayMode { get; set; }

	// Token: 0x17000C9E RID: 3230
	// (get) Token: 0x06004D24 RID: 19748 RVA: 0x0018C5CC File Offset: 0x0018A7CC
	public int SlotCount
	{
		get
		{
			return this.slots.Length;
		}
	}

	// Token: 0x06004D25 RID: 19749
	public abstract void OnDragDropEnd();

	// Token: 0x06004D26 RID: 19750
	public abstract void OnDragDropStart();

	// Token: 0x06004D27 RID: 19751
	public abstract void HandleDrop(FusionDragDropItem dropped);

	// Token: 0x06004D28 RID: 19752
	public abstract void ClearSlot(int slotIndex);

	// Token: 0x06004D29 RID: 19753 RVA: 0x0018C5D8 File Offset: 0x0018A7D8
	public void SetCharacter(CharacterRecord character)
	{
		if (character != null)
		{
			this._record = character;
			this._itemInventoryComponent = null;
			this._spiritInventoryComponent = null;
			this._abilityComponent = null;
		}
		else
		{
			this._record = CharacterManager.Instance.CurrentCharacter;
			this._itemInventoryComponent = PlayerManager.LocalPlayerController().ItemInventory;
			this._spiritInventoryComponent = PlayerManager.LocalPlayerController().SpiritInventory;
			this._abilityComponent = PlayerManager.LocalPlayerController().AbilityComponent;
		}
	}

	// Token: 0x06004D2A RID: 19754 RVA: 0x0018C64C File Offset: 0x0018A84C
	protected virtual void Awake()
	{
		this.SetCharacter(null);
		this.ElementTypes = new List<eElement>();
	}

	// Token: 0x040051AC RID: 20908
	public SlotController[] slots;

	// Token: 0x040051AD RID: 20909
	public UIDragDropContainer[] dragDropDetectors;

	// Token: 0x040051AE RID: 20910
	protected ItemInventoryComponent _itemInventoryComponent;

	// Token: 0x040051AF RID: 20911
	protected SpiritInventoryComponent _spiritInventoryComponent;

	// Token: 0x040051B0 RID: 20912
	protected AbilityComponent _abilityComponent;

	// Token: 0x040051B1 RID: 20913
	public bool ignoreSlots;

	// Token: 0x040051B2 RID: 20914
	protected CharacterRecord _record;
}
