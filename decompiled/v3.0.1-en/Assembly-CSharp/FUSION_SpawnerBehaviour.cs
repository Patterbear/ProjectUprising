using System;
using HutongGames.PlayMaker;

// Token: 0x020006B3 RID: 1715
[ActionCategory("Fusion Spawner Behaviour")]
public abstract class FUSION_SpawnerBehaviour : FsmStateAction
{
	// Token: 0x0600344A RID: 13386 RVA: 0x00127C2C File Offset: 0x00125E2C
	public override void OnEnter()
	{
		base.OnEnter();
		if (this.spawnerGO != null && this.spawnerGO.Value != null)
		{
			this._spawnerComponent = this.spawnerGO.Value.GetComponent<SpawnerComponent>();
		}
		if (this._spawnerComponent == null)
		{
			this._spawnerComponent = base.Owner.GetComponent<SpawnerComponent>();
		}
		if (this._spawnerComponent == null)
		{
			base.Finish();
			return;
		}
	}

	// Token: 0x04003C5C RID: 15452
	protected SpawnerComponent _spawnerComponent;

	// Token: 0x04003C5D RID: 15453
	public FsmGameObject spawnerGO;
}
