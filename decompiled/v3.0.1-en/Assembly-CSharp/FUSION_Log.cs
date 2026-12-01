using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x0200068F RID: 1679
[ActionCategory("Fusion")]
public class FUSION_Log : FsmStateAction
{
	// Token: 0x060033E8 RID: 13288 RVA: 0x001265D4 File Offset: 0x001247D4
	public override void OnEnter()
	{
		base.OnEnter();
		Debug.Log(this.message);
		base.Finish();
	}

	// Token: 0x04003BF0 RID: 15344
	public string message;
}
