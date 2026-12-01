using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x02000683 RID: 1667
[ActionCategory("Fusion AI")]
public class FUSION_GetSpawner : FsmStateAction
{
	// Token: 0x060033CA RID: 13258 RVA: 0x00125DC8 File Offset: 0x00123FC8
	public override void OnEnter()
	{
		GameObject gameObject = (this.enemyGameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.enemyGameObject.GameObject.Value : base.Owner;
		if (gameObject != null)
		{
			EnemyController component = gameObject.GetComponent<EnemyController>();
			if (component != null)
			{
				this.spawner.Value = component.ParentSpawnerLoc.Spawner.gameObject;
			}
		}
		base.Finish();
	}

	// Token: 0x04003BC7 RID: 15303
	public FsmOwnerDefault enemyGameObject;

	// Token: 0x04003BC8 RID: 15304
	public FsmGameObject spawner;
}
