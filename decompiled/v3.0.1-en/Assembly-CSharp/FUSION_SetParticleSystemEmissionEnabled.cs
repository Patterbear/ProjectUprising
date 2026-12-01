using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020006F8 RID: 1784
[ActionCategory("Fusion Utils")]
public class FUSION_SetParticleSystemEmissionEnabled : FsmStateAction
{
	// Token: 0x060034F8 RID: 13560 RVA: 0x00129D94 File Offset: 0x00127F94
	public override void OnEnter()
	{
		base.OnEnter();
		if (this.target != null && !this.target.IsNone)
		{
			if (this.target.Value != null)
			{
				ParticleSystem component = this.target.Value.GetComponent<ParticleSystem>();
				if (component != null)
				{
					component.emission.enabled = this.enabled.Value;
				}
			}
			else
			{
				Debug.LogWarning(string.Concat(new string[]
				{
					"No Target set for FUSION_ParticleSystemEmissionEnabled in state ",
					base.State.Name,
					" of fsm ",
					base.Fsm.Name,
					" of GameObject ",
					base.Fsm.OwnerName
				}));
			}
		}
		base.Finish();
	}

	// Token: 0x04003CEE RID: 15598
	public FsmGameObject target;

	// Token: 0x04003CEF RID: 15599
	public FsmBool enabled;
}
