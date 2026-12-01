using System;
using HutongGames.PlayMaker;

// Token: 0x020006ED RID: 1773
[ActionCategory("Fusion Tutorial")]
public class FUSION_BlockUIInteraction : FsmStateAction
{
	// Token: 0x060034DD RID: 13533 RVA: 0x001299A4 File Offset: 0x00127BA4
	public override void OnEnter()
	{
		base.OnEnter();
		if (UIHierarchyHelper.Instance != null)
		{
			EventManager.instance.AddListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton), true);
			UIHierarchyHelper.Instance.EnableUIInteraction(false);
		}
		base.Finish();
	}

	// Token: 0x060034DE RID: 13534 RVA: 0x001299F0 File Offset: 0x00127BF0
	public override void OnExit()
	{
		base.OnExit();
		if (UIHierarchyHelper.Instance != null)
		{
			EventManager.instance.RemoveListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton));
			UIHierarchyHelper.Instance.EnableUIInteraction(true);
		}
	}

	// Token: 0x060034DF RID: 13535 RVA: 0x00129A34 File Offset: 0x00127C34
	private void OnBackButton(UnhandledBackButtonEvent evt)
	{
		evt.Use();
	}
}
