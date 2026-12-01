using System;
using HutongGames.PlayMaker;

// Token: 0x02000681 RID: 1665
[ActionCategory("Fusion")]
public class FUSION_GetPlayerClass : FsmStateAction
{
	// Token: 0x060033C4 RID: 13252 RVA: 0x00125C84 File Offset: 0x00123E84
	public override void OnEnter()
	{
		base.OnEnter();
		PlayerController playerController = PlayerManager.LocalPlayerController();
		if (playerController != null)
		{
			int num = (int)playerController.ClassId.ToPlayerClass();
			if (num >= this.fsmEvents.Length)
			{
				DebugSystem.LogError(string.Format("No event for class {0}. You should update the playmaker action (FSM name: {1}).", playerController.ClassId, base.Fsm.Name));
			}
			else
			{
				base.Fsm.Event(this.fsmEvents[num]);
			}
		}
		base.Finish();
	}

	// Token: 0x04003BC0 RID: 15296
	public FsmEvent[] fsmEvents;
}
