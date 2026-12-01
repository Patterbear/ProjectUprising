using System;
using HutongGames.PlayMaker;

// Token: 0x020006EE RID: 1774
[ActionCategory("Fusion Tutorial")]
public class FUSION_CreateHudElement : FsmStateAction
{
	// Token: 0x060034E1 RID: 13537 RVA: 0x00129A44 File Offset: 0x00127C44
	public override void OnEnter()
	{
		base.OnEnter();
		UIHierarchyHelper.Instance.CreateHUDElement(this.element);
		base.Finish();
	}

	// Token: 0x04003CE0 RID: 15584
	public eHUDElement element;
}
