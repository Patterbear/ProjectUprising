using System;
using UnityEngine;

// Token: 0x02000502 RID: 1282
public class EffectPlayerDropTarget : Effect
{
	// Token: 0x06002A32 RID: 10802 RVA: 0x000F821C File Offset: 0x000F641C
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
	}

	// Token: 0x06002A33 RID: 10803 RVA: 0x000F8228 File Offset: 0x000F6428
	protected override void Reset()
	{
		base.Reset();
	}

	// Token: 0x06002A34 RID: 10804 RVA: 0x000F8230 File Offset: 0x000F6430
	public override void Start()
	{
		this.Apply();
	}

	// Token: 0x06002A35 RID: 10805 RVA: 0x000F8238 File Offset: 0x000F6438
	protected override void ApplyToTarget(GameObject target)
	{
		this.Apply();
	}

	// Token: 0x06002A36 RID: 10806 RVA: 0x000F8240 File Offset: 0x000F6440
	protected override void ApplyAtPosition(Vector3 targetPosition)
	{
		this.Apply();
	}

	// Token: 0x06002A37 RID: 10807 RVA: 0x000F8248 File Offset: 0x000F6448
	private void Apply()
	{
		PlayerController component = base.Owner.GetComponent<PlayerController>();
		if (component != null)
		{
			component.DropTarget();
		}
		else
		{
			PlayerController playerController = PlayerManager.LocalPlayerController();
			CharacterTargetingComponent targeting = playerController.Targeting;
			if (targeting.AttackTarget == base.Owner)
			{
				playerController.DropTarget();
			}
		}
	}
}
