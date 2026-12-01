using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020006E3 RID: 1763
[ActionCategory("Fusion Tutorial")]
public class FUSION_SetGestureUIEnabled : FsmStateAction
{
	// Token: 0x060034C8 RID: 13512 RVA: 0x00129724 File Offset: 0x00127924
	public override void OnEnter()
	{
		base.OnEnter();
		if (this.gesture != eSpiritEquipSlotType.None)
		{
			if (this.gesture == eSpiritEquipSlotType.Auto)
			{
				GameObject x = UIHierarchyHelper.Instance.GetFirstHUDElement(eHUDElement.Abilities) ?? UIHierarchyHelper.Instance.GetFirstHUDElement(eHUDElement.Abilities_SD);
				if (x == null)
				{
					base.Finish();
					return;
				}
			}
			else
			{
				AbilityComponent abilityComponent = PlayerManager.LocalPlayerController().AbilityComponent;
				abilityComponent.SetUIEnabled((eSlotNumber)this.gesture, this.enabled.Value);
			}
		}
		base.Finish();
	}

	// Token: 0x04003CD1 RID: 15569
	public eSpiritEquipSlotType gesture = eSpiritEquipSlotType.None;

	// Token: 0x04003CD2 RID: 15570
	public FsmBool enabled;
}
