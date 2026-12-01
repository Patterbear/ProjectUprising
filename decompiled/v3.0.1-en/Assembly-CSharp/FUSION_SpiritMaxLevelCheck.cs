using System;
using System.Collections.Generic;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020006B6 RID: 1718
[ActionCategory("Fusion")]
public class FUSION_SpiritMaxLevelCheck : FsmStateAction
{
	// Token: 0x06003450 RID: 13392 RVA: 0x00127DE0 File Offset: 0x00125FE0
	public override void OnEnter()
	{
		GameObject gameObject = PlayerManager.LocalPlayerGameObject();
		if (gameObject == null)
		{
			base.Fsm.Event(this.isNotMaxLevel);
			base.Finish();
			return;
		}
		SpiritInventoryComponent component = gameObject.GetComponent<SpiritInventoryComponent>();
		if (component == null)
		{
			base.Fsm.Event(this.isNotMaxLevel);
			base.Finish();
			return;
		}
		List<SpiritInstance> mutableSpiritInventory = component.GetMutableSpiritInventory();
		foreach (SpiritInstance spiritInstance in mutableSpiritInventory)
		{
			if (spiritInstance.Model.GetId() == this.spiritModelId && spiritInstance.Level == spiritInstance.Model.maxLevel)
			{
				base.Fsm.Event(this.isMaxLevel);
				base.Finish();
				return;
			}
		}
		base.Fsm.Event(this.isNotMaxLevel);
		base.Finish();
	}

	// Token: 0x04003C62 RID: 15458
	public FsmEvent isMaxLevel;

	// Token: 0x04003C63 RID: 15459
	public FsmEvent isNotMaxLevel;

	// Token: 0x04003C64 RID: 15460
	public int spiritModelId;
}
