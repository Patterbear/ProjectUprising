using System;
using System.Collections.Generic;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020006B5 RID: 1717
[ActionCategory("Fusion")]
public class FUSION_SpiritInInventoryCheck : FsmStateAction
{
	// Token: 0x0600344E RID: 13390 RVA: 0x00127CD4 File Offset: 0x00125ED4
	public override void OnEnter()
	{
		GameObject gameObject = PlayerManager.LocalPlayerGameObject();
		if (gameObject == null)
		{
			base.Fsm.Event(this.isNotInInventory);
			base.Finish();
			return;
		}
		SpiritInventoryComponent component = gameObject.GetComponent<SpiritInventoryComponent>();
		if (component == null)
		{
			base.Fsm.Event(this.isNotInInventory);
			base.Finish();
			return;
		}
		List<SpiritInstance> mutableSpiritInventory = component.GetMutableSpiritInventory();
		foreach (SpiritInstance spiritInstance in mutableSpiritInventory)
		{
			if (spiritInstance.Model.GetId() == this.spiritModelId)
			{
				base.Fsm.Event(this.isInInventory);
				base.Finish();
				return;
			}
		}
		base.Fsm.Event(this.isNotInInventory);
		base.Finish();
	}

	// Token: 0x04003C5F RID: 15455
	public FsmEvent isInInventory;

	// Token: 0x04003C60 RID: 15456
	public FsmEvent isNotInInventory;

	// Token: 0x04003C61 RID: 15457
	public int spiritModelId;
}
