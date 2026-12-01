using System;
using UnityEngine;

// Token: 0x0200098C RID: 2444
public class FusionDragDropItem : UIDragDropItem
{
	// Token: 0x060049D9 RID: 18905 RVA: 0x0017E2B0 File Offset: 0x0017C4B0
	protected void OnDestroy()
	{
		if (this.originalGearController != null && this.originalGearController.IsDragged)
		{
			this.originalGearController.IsDragged = false;
		}
		if (this.mClone != null)
		{
			UnityEngine.Object.Destroy(this.mClone.gameObject);
		}
	}

	// Token: 0x060049DA RID: 18906 RVA: 0x0017E30C File Offset: 0x0017C50C
	protected override void OnDragStart()
	{
	}

	// Token: 0x060049DB RID: 18907 RVA: 0x0017E310 File Offset: 0x0017C510
	protected override void OnDragDropStart()
	{
		if (UIDragDropRoot.root != null)
		{
			this.mTrans.parent = UIDragDropRoot.root;
			GameUtils.ChangeChildrenLayers(this.mTrans.gameObject, UIDragDropRoot.root.gameObject.layer);
		}
		base.OnDragDropStart();
		if (this.originalGearController != null && (this.originalGearController.DisplayMode.IsListScreen() || this.originalGearController.DisplayMode == eGearDisplayMode.PowerUpSpiritsScreen))
		{
			FusionAudio.PostEvent(this.pickupSound, true);
		}
	}

	// Token: 0x060049DC RID: 18908 RVA: 0x0017E3A8 File Offset: 0x0017C5A8
	protected override void OnDragDropRelease(GameObject surface)
	{
		if (this.originalGearController != null)
		{
			this.originalGearController.IsDragged = false;
			this.originalGearController.ParentInventory.HandleDrop(this, surface);
		}
		if (!this.cloneOnDrag)
		{
			base.OnDragDropRelease(surface);
		}
		else
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		if (this.originalGearController != null && (this.originalGearController.DisplayMode.IsListScreen() || this.originalGearController.DisplayMode == eGearDisplayMode.PowerUpSpiritsScreen))
		{
			FusionAudio.PostEvent(this.dropSound, true);
		}
	}

	// Token: 0x04004F23 RID: 20259
	public GearController originalGearController;

	// Token: 0x04004F24 RID: 20260
	public FusionDragDropItem.eDragDropAction[] actions = new FusionDragDropItem.eDragDropAction[1];

	// Token: 0x04004F25 RID: 20261
	public string targetTag = "DragDropTarget";

	// Token: 0x04004F26 RID: 20262
	public bool playSFX = true;

	// Token: 0x04004F27 RID: 20263
	public FusionAudio.eEvent pickupSound = FusionAudio.eEvent.SFX_UI_Inventory_Select;

	// Token: 0x04004F28 RID: 20264
	public FusionAudio.eEvent dropSound = FusionAudio.eEvent.SFX_UI_Inventory_Select;

	// Token: 0x0200098D RID: 2445
	public enum eDragDropAction
	{
		// Token: 0x04004F2A RID: 20266
		Equip,
		// Token: 0x04004F2B RID: 20267
		Unequip
	}
}
