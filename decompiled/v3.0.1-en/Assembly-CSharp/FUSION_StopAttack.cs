using System;
using HutongGames.PlayMaker;

// Token: 0x020006C6 RID: 1734
[ActionCategory("Fusion AI")]
public class FUSION_StopAttack : FsmStateAction
{
	// Token: 0x0600347B RID: 13435 RVA: 0x00128B54 File Offset: 0x00126D54
	public override void OnEnter()
	{
		EnemyController component = base.Fsm.GameObject.GetComponent<EnemyController>();
		component.StopAttack();
		base.Finish();
	}
}
