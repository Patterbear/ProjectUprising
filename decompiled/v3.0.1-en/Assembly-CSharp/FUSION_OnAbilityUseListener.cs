using System;
using HutongGames.PlayMaker;

// Token: 0x02000693 RID: 1683
[ActionCategory("Fusion AI")]
public class FUSION_OnAbilityUseListener : FUSION_EventListener<OnAbilityEvent>
{
	// Token: 0x060033F3 RID: 13299 RVA: 0x00126880 File Offset: 0x00124A80
	protected override void OnEventReceived()
	{
		this.storeAnimationName.Value = this.evt.ability.Model.abilityName;
		this.storeGameObject.Value = this.evt.ability.Owner;
		base.Fsm.Event(this.callEvent);
	}

	// Token: 0x04003BFB RID: 15355
	[UIHint(UIHint.Variable)]
	public FsmGameObject storeGameObject;

	// Token: 0x04003BFC RID: 15356
	[UIHint(UIHint.Variable)]
	public FsmString storeAnimationName;

	// Token: 0x04003BFD RID: 15357
	public FsmEvent callEvent;
}
