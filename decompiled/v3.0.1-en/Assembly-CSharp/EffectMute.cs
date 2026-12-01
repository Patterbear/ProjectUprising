using System;
using UnityEngine;

// Token: 0x02000501 RID: 1281
public class EffectMute : Effect
{
	// Token: 0x06002A2D RID: 10797 RVA: 0x000F8128 File Offset: 0x000F6328
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
		this._muteAutoAttacks = (model as EffectMuteModel).muteAutoAttacks;
	}

	// Token: 0x06002A2E RID: 10798 RVA: 0x000F8144 File Offset: 0x000F6344
	protected override void Reset()
	{
		base.Reset();
		this._muteAutoAttacks = false;
	}

	// Token: 0x06002A2F RID: 10799 RVA: 0x000F8154 File Offset: 0x000F6354
	public override void Start()
	{
		base.Start();
		if (base.Context.Source != null)
		{
			CombatController component = base.Context.Source.GetComponent<CombatController>();
			if (component != null && this._muteAutoAttacks)
			{
				component.ShouldMuteAutoAttackSounds++;
			}
		}
	}

	// Token: 0x06002A30 RID: 10800 RVA: 0x000F81B4 File Offset: 0x000F63B4
	protected override void Stop()
	{
		base.Stop();
		if (base.Context.Source != null)
		{
			CombatController component = base.Context.Source.GetComponent<CombatController>();
			if (component != null && this._muteAutoAttacks)
			{
				component.ShouldMuteAutoAttackSounds--;
			}
		}
	}

	// Token: 0x04003385 RID: 13189
	private bool _muteAutoAttacks;
}
