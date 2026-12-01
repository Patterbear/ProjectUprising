using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x02000664 RID: 1636
[ActionCategory("Fusion")]
public class FUSION_CameraShake : FsmStateAction
{
	// Token: 0x06003378 RID: 13176 RVA: 0x00124B44 File Offset: 0x00122D44
	public override void OnEnter()
	{
		base.OnEnter();
		Camera main = Camera.main;
		if (main != null)
		{
			PlayerCameraComponent component = main.gameObject.GetComponent<PlayerCameraComponent>();
			if (component != null)
			{
				component.StartShake(this.intensity.Value, this.duration.Value);
			}
		}
		base.Finish();
	}

	// Token: 0x04003B6C RID: 15212
	public FsmVector3 intensity;

	// Token: 0x04003B6D RID: 15213
	public FsmFloat duration;
}
