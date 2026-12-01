using System;
using UnityEngine;

// Token: 0x02000513 RID: 1299
public class EffectTeleport : Effect
{
	// Token: 0x06002ABA RID: 10938 RVA: 0x000FC2AC File Offset: 0x000FA4AC
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
	}

	// Token: 0x06002ABB RID: 10939 RVA: 0x000FC2B8 File Offset: 0x000FA4B8
	protected override void Reset()
	{
		base.Reset();
	}

	// Token: 0x06002ABC RID: 10940 RVA: 0x000FC2C0 File Offset: 0x000FA4C0
	public override void Start()
	{
		this.ApplyAtPosition(base.Context.TargetPosition);
	}

	// Token: 0x06002ABD RID: 10941 RVA: 0x000FC2D4 File Offset: 0x000FA4D4
	protected override void ApplyToTarget(GameObject target)
	{
		this.ApplyAtPosition(base.Context.TargetPosition);
	}

	// Token: 0x06002ABE RID: 10942 RVA: 0x000FC2E8 File Offset: 0x000FA4E8
	protected override void ApplyAtPosition(Vector3 targetPosition)
	{
		RVOController component = base.Owner.GetComponent<RVOController>();
		if (null != component)
		{
			base.Owner.transform.position = component.PlacePositionOnTheGround(targetPosition);
			CharacterTargetingComponent component2 = base.Owner.GetComponent<CharacterTargetingComponent>();
			CharacterComponent component3 = base.Owner.GetComponent<CharacterComponent>();
			if (component2 != null && component3 != null && component2.AttackTarget != null)
			{
				component3.FaceToward(component2.AttackTarget.transform.position, true);
			}
			this.ShoveCharactersAtPosition(targetPosition);
		}
		NetworkLocomotionComponent component4 = base.Owner.GetComponent<NetworkLocomotionComponent>();
		if (null != component4)
		{
			component4.Reset();
		}
	}

	// Token: 0x06002ABF RID: 10943 RVA: 0x000FC3A4 File Offset: 0x000FA5A4
	private void ShoveCharactersAtPosition(Vector3 pos)
	{
		int num = 0;
		num |= 1 << LayerMask.NameToLayer("Enemy");
		num |= 1 << LayerMask.NameToLayer("Player");
		EffectModel effect = (base.Model as EffectTeleportModel).effect;
		if (effect != null)
		{
			if (effect.owner == EffectModel.eOwner.Target)
			{
				Collider[] array = Physics.OverlapSphere(pos, 0.7f, num);
				for (int i = 0; i < array.Length; i++)
				{
					if (null != array[i] && null != array[i].gameObject && base.Owner != array[i].gameObject)
					{
						GameObject gameObject = array[i].gameObject;
						EffectContext effectContext = EffectContext.Create();
						if (base.Context.Source != null)
						{
							effectContext.Initialize(base.Context.Source, gameObject, base.Context.Ability);
							(base.Model as EffectTeleportModel).effect.CreateAndCast(base.Owner, gameObject, effectContext);
						}
						else
						{
							DebugSystem.LogError("Trying to shove characters from teleport with a bad context source.");
							DebugSystem.LogError("Context Reference is Alive? " + base.Context.IsRefAlive);
						}
					}
				}
			}
			else
			{
				EffectContext effectContext2 = EffectContext.Create();
				effectContext2.Initialize(base.Context.Source, pos, base.Context.Ability);
				effect.CreateAndCast(base.Owner, pos, effectContext2);
			}
		}
	}
}
