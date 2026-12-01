using System;
using System.Text;
using HutongGames.PlayMaker;

// Token: 0x02000656 RID: 1622
[ActionCategory("Fusion AI")]
public class FUSION_SetCharacterState : FUSION_AIAction
{
	// Token: 0x06003354 RID: 13140 RVA: 0x001244A0 File Offset: 0x001226A0
	public override void OnEnter()
	{
		base.OnEnter();
		this._enemyController = (EnemyController)this._controller;
		this._enemyController.SetCharacterState(this.state);
		if (!this.waitUntilEnd)
		{
			base.Finish();
		}
	}

	// Token: 0x06003355 RID: 13141 RVA: 0x001244DC File Offset: 0x001226DC
	public override void OnUpdate()
	{
		base.OnUpdate();
		if (this._enemyController.CharacterComponent.State != this.state)
		{
			base.Finish();
		}
	}

	// Token: 0x06003356 RID: 13142 RVA: 0x00124510 File Offset: 0x00122710
	public override void GetDescriptionString(StringBuilder sb)
	{
		base.GetDescriptionString(sb);
		sb.AppendLine("State: " + this.state.ToString());
	}

	// Token: 0x04003B4B RID: 15179
	public eCharacterState state;

	// Token: 0x04003B4C RID: 15180
	public bool waitUntilEnd;

	// Token: 0x04003B4D RID: 15181
	private EnemyController _enemyController;
}
