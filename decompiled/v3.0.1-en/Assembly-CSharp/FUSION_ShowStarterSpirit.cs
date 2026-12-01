using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020006E4 RID: 1764
[ActionCategory("Fusion")]
public class FUSION_ShowStarterSpirit : FsmStateAction
{
	// Token: 0x060034CA RID: 13514 RVA: 0x001297B8 File Offset: 0x001279B8
	public override void OnEnter()
	{
		base.OnEnter();
		this.OnSpiritChosen(SpiritSelectorUI.ChooseSpirit());
	}

	// Token: 0x060034CB RID: 13515 RVA: 0x001297CC File Offset: 0x001279CC
	private void OnSpiritChosen(SpiritInstance instance)
	{
		GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/GachaMachine/UI_GachaReveal_Container", UIHierarchyHelper.eUIType.NewPanel, null, false);
		RelicRevealUI reveal = gameObject.GetComponent<RelicRevealUI>();
		reveal.RevealSpirit(instance, delegate
		{
			if (this == null)
			{
				return;
			}
			reveal.Close();
			this.Finish();
		}, null, null, false, null);
	}

	// Token: 0x04003CD3 RID: 15571
	private SpiritSelectorUI _selector;
}
