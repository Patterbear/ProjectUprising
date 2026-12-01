using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000505 RID: 1285
public class EffectProjectile : Effect
{
	// Token: 0x06002A4F RID: 10831 RVA: 0x000F9A4C File Offset: 0x000F7C4C
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
		EffectProjectileModel effectProjectileModel = (EffectProjectileModel)model;
		this._projectileCount = effectProjectileModel.projectileCount;
		this._degreesBetweenProjectiles = effectProjectileModel.degreesBetweenProjectiles;
		this._projectile = effectProjectileModel.Projectile;
		this._noRepeatTargets = effectProjectileModel.noRepeatTargets;
		this._collisionType = effectProjectileModel.collisionType;
		this._shotType = effectProjectileModel.shotType;
		this._piercing = effectProjectileModel.piercing;
		this._relativeOffset = effectProjectileModel.relativeOffset;
		this._useFacing = effectProjectileModel.useFacing;
		this._effectModifier = effectProjectileModel.effectModifier;
		string muzzleName = effectProjectileModel.muzzleName;
		this._muzzleTransform = ((muzzleName == null) ? null : GameUtils.SearchHierarchyForBone(owner.transform, muzzleName, true, false));
		this._maxRange = effectProjectileModel.maxRangeFormula.CreateValue(owner, context, this);
	}

	// Token: 0x06002A50 RID: 10832 RVA: 0x000F9B1C File Offset: 0x000F7D1C
	public bool AllowsMiss()
	{
		return this._shotType != ProjectileComponent.eShotType.Seeking;
	}

	// Token: 0x06002A51 RID: 10833 RVA: 0x000F9B2C File Offset: 0x000F7D2C
	protected override void Reset()
	{
		base.Reset();
		this._projectileCount = 0;
		this._degreesBetweenProjectiles = 0;
		this._muzzleTransform = null;
		this._noRepeatTargets = false;
		this._collisionType = ProjectileComponent.eCollisionType.All;
		this._piercing = false;
		this._shotType = ProjectileComponent.eShotType.Straight;
		this._projectile = null;
		this._effectModifier = null;
		this._maxRange = null;
		this._relativeOffset = Vector3.zero;
		this._useFacing = false;
	}

	// Token: 0x06002A52 RID: 10834 RVA: 0x000F9B98 File Offset: 0x000F7D98
	protected override void ApplyToTarget(GameObject target)
	{
		if (target == base.Owner)
		{
			Vector3 forward = base.Owner.transform.forward;
			forward.y = 0f;
			float num = 0f;
			Vector3 targetPosition = this.GetStartPosition(out num) + forward;
			this.LaunchProjectiles(targetPosition, null);
		}
		else
		{
			this.LaunchProjectiles(target.transform.position, target);
		}
	}

	// Token: 0x06002A53 RID: 10835 RVA: 0x000F9C08 File Offset: 0x000F7E08
	protected override void ApplyAtPosition(Vector3 targetPosition)
	{
		this.LaunchProjectiles(targetPosition, null);
	}

	// Token: 0x06002A54 RID: 10836 RVA: 0x000F9C14 File Offset: 0x000F7E14
	private Vector3 GetStartPosition(out float startYOffset)
	{
		Vector3 vector = (!(this._muzzleTransform != null)) ? base.Context.OriginPosition : this._muzzleTransform.position;
		startYOffset = (vector - base.Context.OriginPosition).y;
		startYOffset = Mathf.Max(startYOffset, 1f);
		vector = new Vector3(vector.x, base.Context.OriginPosition.y + startYOffset, vector.z);
		return vector;
	}

	// Token: 0x06002A55 RID: 10837 RVA: 0x000F9CA4 File Offset: 0x000F7EA4
	private void LaunchProjectiles(Vector3 targetPosition, GameObject target = null)
	{
		if (this._projectile == null)
		{
			return;
		}
		float num = 0f;
		Vector3 startPosition = this.GetStartPosition(out num);
		EffectProjectileModel effectProjectileModel = base.Model as EffectProjectileModel;
		bool flag = false;
		StatsComponent statsComponent = base.Context.Source.FusionGetComponent<StatsComponent>();
		float num2 = effectProjectileModel.missChance;
		float num3 = 0f;
		if (statsComponent != null)
		{
			num3 = statsComponent.Accuracy.Value + statsComponent.AccuracyRating.GetRatingValue(statsComponent.Level);
		}
		num2 -= num3;
		if (target != null)
		{
			if (num > target.FusionGetComponent<Collider>().bounds.size.y)
			{
				num = Mathf.Clamp(num, 1f, target.FusionGetComponent<Collider>().bounds.size.y);
			}
			BaseStatsComponent baseStatsComponent = target.FusionGetComponent<BaseStatsComponent>();
			if (baseStatsComponent != null)
			{
				if (baseStatsComponent.Team == eTeamId.Destructible)
				{
					num2 = 0f;
					flag = false;
					Bounds bounds = default(Bounds);
					GameUtils.CalculateRenderBounds(target, ref bounds);
					if (num > bounds.size.y)
					{
						num = bounds.size.y / 2f;
					}
				}
				else
				{
					StatsComponent statsComponent2 = target.FusionGetComponent<StatsComponent>();
					if (statsComponent2 != null)
					{
						float num4 = statsComponent2.Dodge.Value + statsComponent2.DodgeRating.GetRatingValue(statsComponent2.Level);
						num2 += num4;
					}
				}
			}
			if (num2 > 0f && this.AllowsMiss())
			{
				double randomValue;
				if (base.Context.Ability == null && base.Context.ChainType == eEffectChainType.AutoAttack)
				{
					randomValue = base.Context.Combat.RandomValue;
				}
				else
				{
					randomValue = base.Context.Ability.Owner.FusionGetComponent<AbilityComponent>().RandomValue;
				}
				flag = (randomValue < (double)num2);
			}
			targetPosition = target.transform.position + new Vector3(0f, num, 0f);
		}
		Vector3 vector = targetPosition - startPosition;
		float d = 1f;
		if (vector.sqrMagnitude < 1.5f && this._muzzleTransform != null)
		{
			vector = this._muzzleTransform.forward;
		}
		else if (this._useFacing)
		{
			float angle = Vector3.Angle(new Vector3(vector.x, 0f, vector.z), vector);
			vector = Quaternion.AngleAxis(angle, Vector3.Cross(new Vector3(0f, 1f, 0f), base.Context.Source.transform.forward)) * base.Context.Source.transform.forward;
		}
		else
		{
			d = vector.magnitude;
		}
		Vector3 point = vector / d;
		if (flag)
		{
			float y = UnityEngine.Random.Range(-effectProjectileModel.missMaxAngle, effectProjectileModel.missMaxAngle);
			float x = UnityEngine.Random.Range(-effectProjectileModel.missMaxAngle / 4f, effectProjectileModel.missMaxAngle);
			point = Quaternion.Euler(new Vector3(x, y, 0f)) * point;
		}
		HashSet<GameObject> targetsHit = new HashSet<GameObject>();
		for (int i = 1; i <= this._projectileCount; i++)
		{
			int num5 = (i % 2 != 0) ? -1 : 1;
			int num6 = num5 * (i / 2);
			Vector3 vector2 = Quaternion.Euler(0f, (float)(this._degreesBetweenProjectiles * num6), 0f) * point;
			GameObject gameObject = null;
			try
			{
				gameObject = (GameObject)ObjectManager.instance.GetNext(this._projectile, startPosition, Quaternion.Euler(vector2), string.Empty);
			}
			catch (NullReferenceException ex)
			{
				Debug.LogError("Oops! You probably forgot to put a Generic Pool Logic or FXPoolable on this projectile: " + this._projectile.name);
				throw ex;
			}
			if (gameObject != null)
			{
				if (base.Context.Source != null)
				{
					BaseStatsComponent baseStatsComponent2 = base.Context.Source.FusionGetComponent<BaseStatsComponent>();
					if (baseStatsComponent2 == null)
					{
						gameObject.layer = GameEngine.Instance.enemyProjectileLayer;
					}
					else
					{
						eTeamId team = baseStatsComponent2.Team;
						if (team != eTeamId.Player)
						{
							if (team == eTeamId.Enemy)
							{
								gameObject.layer = GameEngine.Instance.enemyProjectileLayer;
							}
						}
						else
						{
							gameObject.layer = GameEngine.Instance.projectileLayer;
						}
					}
				}
				EffectProjectileModel effectProjectileModel2 = base.Model as EffectProjectileModel;
				ProjectileComponent projectileComponent = gameObject.FusionGetComponent<ProjectileComponent>();
				if (null == projectileComponent)
				{
					Debug.LogError("Prefabs used as projectiles must contain a ProjectileComponent.");
					return;
				}
				projectileComponent.CollisionType = ((!flag) ? this._collisionType : ProjectileComponent.eCollisionType.IgnoreTargets);
				projectileComponent.ShotType = ((!flag) ? this._shotType : ProjectileComponent.eShotType.Straight);
				projectileComponent.Piercing = this._piercing;
				projectileComponent.CollisionLayerMask = this.GetCollisionTeamMask();
				projectileComponent.NoRepeatTargets = this._noRepeatTargets;
				if (this._noRepeatTargets)
				{
					projectileComponent.TargetsHit = targetsHit;
				}
				if (effectProjectileModel2.targetOverridesRange)
				{
					projectileComponent.MaxRange = Vector3.Distance(startPosition, targetPosition);
				}
				else
				{
					projectileComponent.MaxRange = this._maxRange.Value;
				}
				projectileComponent.DontHitOnCollision = effectProjectileModel2.dontHitOnCollision;
				projectileComponent.DontCastFromLifetime = effectProjectileModel2.dontCastFromLifetime;
				projectileComponent.Context = base.Context;
				targetPosition = vector2 * d + startPosition;
				if (gameObject != null)
				{
					FXPoolable fxpoolable = gameObject.FusionGetComponent<FXPoolable>();
					if (fxpoolable == null)
					{
						fxpoolable = gameObject.AddComponent<FXPoolable>();
					}
					fxpoolable.ToggleLowerQuality(!base.Context.IsCasterImportant());
					fxpoolable.ToggleAllSystems();
				}
				if (target != null && !flag)
				{
					projectileComponent.Launch(base.Owner, effectProjectileModel2.effectModel, effectProjectileModel2.projectileSpeed, effectProjectileModel2.lifeTime, target, vector2, startPosition, effectProjectileModel2.travelType, effectProjectileModel2.gravity, new Vector3?(targetPosition), this._relativeOffset);
				}
				else
				{
					projectileComponent.Launch(base.Owner, effectProjectileModel2.effectModel, effectProjectileModel2.projectileSpeed, effectProjectileModel2.lifeTime, vector2, startPosition, effectProjectileModel2.travelType, effectProjectileModel2.gravity, (!effectProjectileModel2.targetOverridesRange) ? null : new Vector3?(targetPosition), this._relativeOffset);
				}
				if (!base.Context.IsRefAlive)
				{
					DebugSystem.LogError("The context on this projectile has already been reset!");
				}
				if (base.Context.Source == null)
				{
					DebugSystem.LogError("Context source is null on this projectile!");
				}
				if (this._effectModifier != null)
				{
					EffectContext effectContext = EffectContext.Create();
					if (base.Context.Source == null)
					{
						DebugSystem.LogError("Context source is null on this projectile after creating a new context!");
					}
					else
					{
						effectContext.Initialize(base.Context.Source, gameObject, null);
						effectContext.LinkContextValues(base.Context);
						this._effectModifier.CreateAndCast(base.Owner, gameObject, effectContext);
					}
				}
			}
		}
	}

	// Token: 0x06002A56 RID: 10838 RVA: 0x000FA428 File Offset: 0x000F8628
	private int GetCollisionTeamMask()
	{
		int num = 1 << GameEngine.Instance.groundLayer | 1 << GameEngine.Instance.obstacleLayer;
		if (base.Model.targetType.teamGroup == EffectTargetType.eTeamGroup.Enemy)
		{
			if (base.Context.Source.layer == LayerMask.NameToLayer("Player"))
			{
				num |= 1 << GameEngine.Instance.enemyLayer;
			}
			else
			{
				num |= 1 << GameEngine.Instance.playerLayer;
			}
		}
		else if (base.Model.targetType.teamGroup == EffectTargetType.eTeamGroup.Ally)
		{
			if (base.Context.Source.layer == LayerMask.NameToLayer("Player"))
			{
				num |= 1 << GameEngine.Instance.playerLayer;
			}
			else
			{
				num |= 1 << GameEngine.Instance.enemyLayer;
			}
		}
		else if (base.Model.targetType.teamGroup == (EffectTargetType.eTeamGroup.Ally | EffectTargetType.eTeamGroup.Enemy))
		{
			num |= (1 << GameEngine.Instance.enemyLayer | 1 << GameEngine.Instance.playerLayer);
		}
		return num;
	}

	// Token: 0x040033A7 RID: 13223
	private int _projectileCount;

	// Token: 0x040033A8 RID: 13224
	private int _degreesBetweenProjectiles;

	// Token: 0x040033A9 RID: 13225
	private Transform _muzzleTransform;

	// Token: 0x040033AA RID: 13226
	private bool _noRepeatTargets;

	// Token: 0x040033AB RID: 13227
	private ProjectileComponent.eCollisionType _collisionType;

	// Token: 0x040033AC RID: 13228
	private bool _piercing;

	// Token: 0x040033AD RID: 13229
	private Vector3 _relativeOffset;

	// Token: 0x040033AE RID: 13230
	private ProjectileComponent.eShotType _shotType;

	// Token: 0x040033AF RID: 13231
	private GameObject _projectile;

	// Token: 0x040033B0 RID: 13232
	private EffectModel _effectModifier;

	// Token: 0x040033B1 RID: 13233
	private bool _useFacing;

	// Token: 0x040033B2 RID: 13234
	private IReferencedValue<float> _maxRange;
}
