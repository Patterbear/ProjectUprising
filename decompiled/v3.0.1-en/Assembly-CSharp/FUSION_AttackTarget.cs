using System;
using HutongGames.PlayMaker;

// Token: 0x02000662 RID: 1634
[ActionCategory("Fusion AI")]
public class FUSION_AttackTarget : FsmStateAction
{
	// Token: 0x06003373 RID: 13171 RVA: 0x00124AEC File Offset: 0x00122CEC
	public override void OnEnter()
	{
		EnemyController component = base.Fsm.GameObject.GetComponent<EnemyController>();
		component.SetAttackTarget(this.target.Value, true);
	}

	// Token: 0x06003374 RID: 13172 RVA: 0x00124B1C File Offset: 0x00122D1C
	public override void OnExit()
	{
	}

	// Token: 0x04003B6A RID: 15210
	public FsmGameObject target;
}
