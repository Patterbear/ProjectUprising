using System;
using EB.Replication;
using HutongGames.PlayMaker;

// Token: 0x0200067E RID: 1662
[ActionCategory("Fusion")]
public class FUSION_GetNumberOfPlayers : FsmStateAction
{
	// Token: 0x060033BE RID: 13246 RVA: 0x00125AC4 File Offset: 0x00123CC4
	public override void OnEnter()
	{
		this.ExecuteAction();
		if (!this.everyFrame.Value)
		{
			base.Finish();
		}
	}

	// Token: 0x060033BF RID: 13247 RVA: 0x00125AE4 File Offset: 0x00123CE4
	public override void OnUpdate()
	{
		if (this.everyFrame.Value)
		{
			this.ExecuteAction();
		}
	}

	// Token: 0x060033C0 RID: 13248 RVA: 0x00125AFC File Offset: 0x00123CFC
	private void ExecuteAction()
	{
		this.storeResult.Value = Manager.Players.Count;
	}

	// Token: 0x04003BB8 RID: 15288
	public FsmInt storeResult;

	// Token: 0x04003BB9 RID: 15289
	public FsmBool everyFrame;
}
