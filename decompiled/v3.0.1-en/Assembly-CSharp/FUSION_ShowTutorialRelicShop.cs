using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020006AE RID: 1710
[ActionCategory("Fusion Tutorial")]
public class FUSION_ShowTutorialRelicShop : FsmStateAction
{
	// Token: 0x0600343D RID: 13373 RVA: 0x00127A34 File Offset: 0x00125C34
	public override void OnEnter()
	{
		if (!CharacterManager.Instance.CurrentCharacter.GeneralRecord.hasRedeemedFTESpirit)
		{
			GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/General/UI_RelicShop_Container", UIHierarchyHelper.eUIType.NewPanel, null, false);
			RelicShopUI component = gameObject.GetComponent<RelicShopUI>();
			component.isFromTutorial = true;
			base.Fsm.Event(this.onShowRelicShop);
		}
		else
		{
			Debug.LogError("Player Has Redeemed Relic Already");
			QuestManager.Instance().OnSpiritChanged(null);
			base.Fsm.Event(this.onAlreadyRedeemed);
		}
	}

	// Token: 0x04003C54 RID: 15444
	public FsmEvent onShowRelicShop;

	// Token: 0x04003C55 RID: 15445
	public FsmEvent onAlreadyRedeemed;
}
