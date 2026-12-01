using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020006A4 RID: 1700
[ActionCategory("Fusion AI")]
public class FUSION_SetNavMeshCutActive : FsmStateAction
{
	// Token: 0x0600341F RID: 13343 RVA: 0x00127318 File Offset: 0x00125518
	public override void OnEnter()
	{
		if (this.navMeshCutGameObject != null && null != this.navMeshCutGameObject.Value)
		{
			NavmeshCut component = this.navMeshCutGameObject.Value.GetComponent<NavmeshCut>();
			if (null != component)
			{
				component.isActive = this.active;
			}
			else
			{
				Debug.LogWarning("FUSION_SetNavMeshcutActive.OnEnter() : navMeshCutGameObject does not have a NavmeshCut component");
			}
		}
		else
		{
			Debug.LogWarning("FUSION_SetNavMeshcutActive.OnEnter() : navMeshCutGameObject has not been set");
		}
		base.Finish();
	}

	// Token: 0x04003C33 RID: 15411
	public bool active;

	// Token: 0x04003C34 RID: 15412
	public FsmGameObject navMeshCutGameObject;
}
