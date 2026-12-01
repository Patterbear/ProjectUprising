using System;
using System.Collections;
using EB;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020006F2 RID: 1778
[ActionCategory("Fusion UI")]
public class FUSION_NoWindowsOpen : FsmStateAction
{
	// Token: 0x060034E9 RID: 13545 RVA: 0x00129B00 File Offset: 0x00127D00
	private bool AnyWindowOpen()
	{
		return !(UIWindowingSystem.Instance == null) && UIWindowingSystem.Instance.Topmost != null && !UIWindowingSystem.Instance.HudOnTop();
	}

	// Token: 0x060034EA RID: 13546 RVA: 0x00129B44 File Offset: 0x00127D44
	private IEnumerator WaitForClose()
	{
		do
		{
			yield return new WaitForSeconds(1f);
		}
		while (this.AnyWindowOpen());
		base.Fsm.Event(this.eventToCall);
		yield break;
	}

	// Token: 0x060034EB RID: 13547 RVA: 0x00129B60 File Offset: 0x00127D60
	public override void OnEnter()
	{
		base.OnEnter();
		if (!this.AnyWindowOpen())
		{
			base.Fsm.Event(this.eventToCall);
		}
		else
		{
			Coroutines.Run(this.WaitForClose());
		}
	}

	// Token: 0x04003CE5 RID: 15589
	public FsmEvent eventToCall;
}
