using System;
using UnityEngine;

// Token: 0x02000539 RID: 1337
[EffectModel(typeof(EffectProjectile), "Projectile Effect", "Creates one or more projectiles.", "4EF5D1")]
[Serializable]
public class EffectProjectileModel : EffectModel
{
	// Token: 0x170005F9 RID: 1529
	// (get) Token: 0x06002B07 RID: 11015 RVA: 0x000FCC54 File Offset: 0x000FAE54
	[Parameter("Projectile", "")]
	public GameObject Projectile
	{
		get
		{
			if (this._projectileRef == null)
			{
				return null;
			}
			return this._projectileRef.Value as GameObject;
		}
	}

	// Token: 0x06002B08 RID: 11016 RVA: 0x000FCC74 File Offset: 0x000FAE74
	public override void Preload()
	{
		if (this.Projectile != null)
		{
			ObjectManager.instance.Preload(this.Projectile);
		}
		base.Preload();
	}

	// Token: 0x06002B09 RID: 11017 RVA: 0x000FCCAC File Offset: 0x000FAEAC
	public override string[] GetIgnoredParameters()
	{
		return new string[]
		{
			"inheritDuration",
			"duration",
			"endEvents"
		};
	}

	// Token: 0x06002B0A RID: 11018 RVA: 0x000FCCCC File Offset: 0x000FAECC
	public override void SetRequiredParameterValues()
	{
		this.duration = 0f;
	}

	// Token: 0x0400348D RID: 13453
	[SerializeField]
	public ResourcesReference _projectileRef;

	// Token: 0x0400348E RID: 13454
	[Parameter("Speed", "")]
	public float projectileSpeed;

	// Token: 0x0400348F RID: 13455
	[Parameter("Life Time", "")]
	public float lifeTime;

	// Token: 0x04003490 RID: 13456
	[Parameter("Relative Offset", "")]
	public Vector3 relativeOffset;

	// Token: 0x04003491 RID: 13457
	[Parameter("Count", "")]
	public int projectileCount;

	// Token: 0x04003492 RID: 13458
	[Parameter("Degrees Between Projectiles", "")]
	public int degreesBetweenProjectiles;

	// Token: 0x04003493 RID: 13459
	[Parameter("Muzzle Name", "")]
	public string muzzleName;

	// Token: 0x04003494 RID: 13460
	[Parameter("Shot Type", "")]
	public ProjectileComponent.eShotType shotType;

	// Token: 0x04003495 RID: 13461
	[Parameter("Travel Type", "")]
	public ProjectileComponent.eTravelType travelType;

	// Token: 0x04003496 RID: 13462
	[Range(0f, 1f)]
	[Parameter("Miss Chance", "")]
	public float missChance;

	// Token: 0x04003497 RID: 13463
	[Parameter("Miss Max Angle From Center In Degrees", "")]
	public float missMaxAngle = 12.5f;

	// Token: 0x04003498 RID: 13464
	[Parameter("Gravity", "")]
	public float gravity = -50f;

	// Token: 0x04003499 RID: 13465
	[Parameter("Collision Type", "")]
	public ProjectileComponent.eCollisionType collisionType = ProjectileComponent.eCollisionType.All;

	// Token: 0x0400349A RID: 13466
	[Parameter("Max Range Formula", "")]
	public LinkedEffectValueModel maxRangeFormula;

	// Token: 0x0400349B RID: 13467
	[Parameter("Use target loc for range", "")]
	public bool targetOverridesRange;

	// Token: 0x0400349C RID: 13468
	[Parameter("Don't explode on collision", "")]
	public bool dontHitOnCollision;

	// Token: 0x0400349D RID: 13469
	[Parameter("Don't cast from lifetime", "")]
	public bool dontCastFromLifetime;

	// Token: 0x0400349E RID: 13470
	[Parameter("Piercing", "")]
	public bool piercing;

	// Token: 0x0400349F RID: 13471
	[Parameter("No Repeat Targets", "")]
	public bool noRepeatTargets;

	// Token: 0x040034A0 RID: 13472
	[Parameter("Use facing", "")]
	public bool useFacing;

	// Token: 0x040034A1 RID: 13473
	[Parameter("Effects (Applied when a projectile hits something)", "")]
	[AutoEditIgnore]
	public EffectModel effectModel;

	// Token: 0x040034A2 RID: 13474
	[AutoEditIgnore]
	[Parameter("Modifier (Applied to prefab)", "")]
	public EffectModel effectModifier;
}
