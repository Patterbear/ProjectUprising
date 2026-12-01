using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x02000684 RID: 1668
[ActionCategory("Fusion AI")]
public class FUSION_GetSpawnerLocation : FsmStateAction
{
	// Token: 0x060033CC RID: 13260 RVA: 0x00125E4C File Offset: 0x0012404C
	public override void OnEnter()
	{
		GameObject gameObject = (this.enemyGameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.enemyGameObject.GameObject.Value : base.Owner;
		if (gameObject != null)
		{
			EnemyController component = gameObject.GetComponent<EnemyController>();
			if (component != null)
			{
				this.spawner.Value = component.ParentSpawnerLoc.gameObject;
			}
		}
		base.Finish();
	}

	// Token: 0x04003BC9 RID: 15305
	public FsmOwnerDefault enemyGameObject;

	// Token: 0x04003BCA RID: 15306
	public FsmGameObject spawner;
}
