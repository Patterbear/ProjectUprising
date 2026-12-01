using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020004EA RID: 1258
public class EffectAOE : Effect
{
	// Token: 0x170005E5 RID: 1509
	// (get) Token: 0x06002982 RID: 10626 RVA: 0x000F384C File Offset: 0x000F1A4C
	private float Radius
	{
		get
		{
			return this._radius.Value * ((this._totalExpansionTime <= 0f) ? 1f : (this._currentExpansionTime / this._totalExpansionTime));
		}
	}

	// Token: 0x170005E6 RID: 1510
	// (get) Token: 0x06002983 RID: 10627 RVA: 0x000F3884 File Offset: 0x000F1A84
	private float RadiusMin
	{
		get
		{
			return this._radiusMin.Value * ((this._totalExpansionTimeRadiusMin <= 0f) ? 1f : (this._currentExpansionTimeRadiusMin / this._totalExpansionTimeRadiusMin));
		}
	}

	// Token: 0x06002984 RID: 10628 RVA: 0x000F38BC File Offset: 0x000F1ABC
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
		EffectAOEModel effectAOEModel = model as EffectAOEModel;
		this._radius = effectAOEModel.radiusFormula.CreateValue(owner, context, this);
		this._radiusMin = effectAOEModel.radiusMinFormula.CreateValue(owner, context, this);
		this._castLength = effectAOEModel.sphereCastLength.CreateValue(owner, context, this);
		this._coneAngle = effectAOEModel.coneAngle.CreateValue(owner, context, this);
		this._totalExpansionTime = effectAOEModel.expansionTime;
		this._currentExpansionTime = 0f;
		this._totalExpansionTimeRadiusMin = effectAOEModel.expansionTimeRadiusMin;
		this._currentExpansionTimeRadiusMin = 0f;
		this._relativeOffset = effectAOEModel.relativeOffset;
		this._maxVictims = effectAOEModel.maxVictims;
		this._repeatTick = effectAOEModel.repeatTick;
		this._nextTick = 0f;
		this._ignoreOwner = effectAOEModel.ignoreOwner;
		this._ignoreTarget = effectAOEModel.ignoreTarget;
		this._ignoreCenterEffectWithTargets = effectAOEModel.ignoreCenterEffectWithTargets;
		this._ignoreRepeatedTargets = effectAOEModel.ignoreRepeatedTargets;
		this._shouldCountDestructibles = effectAOEModel.shouldCountDestructibles;
		this._ignoreDestructibles = effectAOEModel.ignoreDestructibles;
		this._targetClasses = effectAOEModel.targetClasses;
		this._effect = effectAOEModel.effect;
		this._centerEffect = effectAOEModel.centerEffect;
		this._cycleTargets = effectAOEModel.cycleTargets;
		this._bone = this.GetBoneFromSource();
	}

	// Token: 0x06002985 RID: 10629 RVA: 0x000F3A0C File Offset: 0x000F1C0C
	protected override void Reset()
	{
		base.Reset();
		this._radius = null;
		this._radiusMin = null;
		this._castLength = null;
		this._coneAngle = null;
		this._maxVictims = 0;
		this._aoeSensor = null;
		this._totalExpansionTime = 0f;
		this._currentExpansionTime = 0f;
		this._totalExpansionTimeRadiusMin = 0f;
		this._currentExpansionTimeRadiusMin = 0f;
		this._repeatTick = 0f;
		this._nextTick = 0f;
		this._prevPosition = Vector3.zero;
		this._relativeOffset = Vector3.zero;
		this._ignoreOwner = false;
		this._ignoreTarget = false;
		this._ignoreCenterEffectWithTargets = false;
		this._ignoreRepeatedTargets = false;
		this._shouldCountDestructibles = false;
		this._ignoreDestructibles = false;
		this._targetClasses = (eMonsterClass)0;
		this._cycleTargets = false;
		this._targetCycleIndex = 0;
		this._bone = null;
		this._effect = null;
		this._centerEffect = null;
	}

	// Token: 0x06002986 RID: 10630 RVA: 0x000F3AF8 File Offset: 0x000F1CF8
	public override void Start()
	{
		Vector3 vector = (!(base.Context.Target == null)) ? base.Context.Target.transform.position : base.Context.TargetPosition;
		if (this._repeatTick > 0f)
		{
			this.CastEffectAtPosition(vector, (!(base.Context.Source != null)) ? null : base.Context.Source.transform);
			this._nextTick = Time.time + this._repeatTick;
		}
		else if (base.Duration > 0f || base.Duration == -1f)
		{
			Vector3 position = (!(base.Model as EffectAOEModel).centerOnCaster) ? vector : base.Context.OriginPosition;
			Vector3 forwardVector = this.GetForwardVector(position, null);
			this.CreateAOESensor(position, forwardVector);
		}
	}

	// Token: 0x06002987 RID: 10631 RVA: 0x000F3BF4 File Offset: 0x000F1DF4
	protected override void Stop()
	{
		if (this._aoeSensor != null)
		{
			ObjectManager.instance.DestroyManagedObject(this._aoeSensor, 0f, false);
			this._aoeSensor = null;
		}
	}

	// Token: 0x06002988 RID: 10632 RVA: 0x000F3C30 File Offset: 0x000F1E30
	protected override void UpdateEffect()
	{
		EffectAOE.UpdateExpansion(ref this._currentExpansionTimeRadiusMin, ref this._totalExpansionTimeRadiusMin, Time.deltaTime);
		EffectAOE.UpdateExpansion(ref this._currentExpansionTime, ref this._totalExpansionTime, Time.deltaTime);
		if (this._nextTick > 0f && Time.time >= this._nextTick)
		{
			Vector3 position = (!(base.Context.Target == null)) ? base.Context.Target.transform.position : base.Context.TargetPosition;
			this.CastEffectAtPosition(position, null);
			this._nextTick += this._repeatTick;
		}
	}

	// Token: 0x06002989 RID: 10633 RVA: 0x000F3CE0 File Offset: 0x000F1EE0
	protected override void ApplyToTarget(GameObject target)
	{
		this.CastEffectAtPosition(target.transform.position, target.transform);
	}

	// Token: 0x0600298A RID: 10634 RVA: 0x000F3D04 File Offset: 0x000F1F04
	protected override void ApplyAtPosition(Vector3 targetPosition)
	{
		if (base.IsInstant)
		{
			this.CastEffectAtPosition(targetPosition, null);
		}
	}

	// Token: 0x0600298B RID: 10635 RVA: 0x000F3D1C File Offset: 0x000F1F1C
	private void CreateAOESensor(Vector3 position, Vector3 forward)
	{
		this._aoeSensor = (GameObject)ObjectManager.instance.GetNext(EffectAOEModel.AOESensorName, default(Vector3), default(Quaternion), string.Empty);
		position += GameUtils.CalculateOffsetVectorWRTForward(forward, this._relativeOffset);
		this._aoeSensor.transform.position = position;
		AOESensor component = this._aoeSensor.GetComponent<AOESensor>();
		EffectContext effectContext = EffectContext.Create();
		effectContext.Initialize(base.Context);
		EffectAOEModel effectAOEModel = base.Model as EffectAOEModel;
		component.Activate(base.Owner, this._radius.Value, this._totalExpansionTime, this._radiusMin.Value, this._totalExpansionTimeRadiusMin, this._maxVictims, base.Model.targetType, effectAOEModel.effect, effectAOEModel.centerEffect, effectContext, this._ignoreOwner, forward, this._coneAngle.Value, this._targetClasses, effectAOEModel.centerOnCaster, this._bone, this._relativeOffset);
	}

	// Token: 0x0600298C RID: 10636 RVA: 0x000F3E20 File Offset: 0x000F2020
	private void CastEffectAtPosition(Vector3 position, Transform sourceTransform = null)
	{
		EffectAOEModel effectAOEModel = base.Model as EffectAOEModel;
		if (base.Context.Source == null || !base.Context.IsRefAlive)
		{
			DebugSystem.LogError("Trying to cast AOE with a bad Context");
			DebugSystem.LogError("Context Reference is Alive? " + base.Context.IsRefAlive);
		}
		float value = this._coneAngle.Value;
		Vector3 centerPos = position;
		if (effectAOEModel.centerOnCaster)
		{
			if (this._bone != null)
			{
				centerPos = this._bone.position;
			}
			else
			{
				centerPos = base.Context.Source.transform.position;
			}
			centerPos.y = base.Context.OriginPosition.y;
		}
		Vector3 forwardVector = this.GetForwardVector(position, sourceTransform);
		centerPos += GameUtils.CalculateOffsetVectorWRTForward(forwardVector, this._relativeOffset);
		bool flag = false;
		if (effectAOEModel.targetingType == EffectAOEModel.eTargetingType.Characters)
		{
			int num = 0;
			int layerMask = 1 << LayerMask.NameToLayer("Player") | 1 << LayerMask.NameToLayer("Enemy");
			float value2 = this._castLength.Value;
			Collider[] array;
			if (value2 == 0f)
			{
				array = Physics.OverlapSphere(centerPos, this.Radius, layerMask);
			}
			else
			{
				RaycastHit[] array2 = Physics.SphereCastAll(centerPos, this.Radius, forwardVector, value2, layerMask);
				array = new Collider[array2.Length];
				for (int i = 0; i < array2.Length; i++)
				{
					array[i] = array2[i].collider;
				}
			}
			EffectAOEModel.eSortingType sortingType = effectAOEModel.sortingType;
			if (sortingType != EffectAOEModel.eSortingType.DeterministicRandom)
			{
				if (sortingType == EffectAOEModel.eSortingType.Distance)
				{
					Array.Sort<Collider>(array, delegate(Collider a, Collider b)
					{
						float sqrMagnitude = (a.bounds.center - centerPos).sqrMagnitude;
						float sqrMagnitude2 = (b.bounds.center - centerPos).sqrMagnitude;
						return sqrMagnitude.CompareTo(sqrMagnitude2);
					});
					goto IL_212;
				}
			}
			Array.Sort<Collider>(array, new Comparison<Collider>(Effect.SortTargetCollider));
			IL_212:
			int num2 = 0;
			int num3 = 0;
			while (num3 < array.Length && num < this._maxVictims)
			{
				int num4 = (!this._cycleTargets) ? num3 : ((this._targetCycleIndex + num3) % array.Length);
				GameObject gameObject = array[num4].gameObject;
				if (!this._ignoreOwner || !(gameObject == base.Owner))
				{
					if (!this._ignoreTarget || !(gameObject == base.Context.Target))
					{
						if (!this._ignoreRepeatedTargets || !base.Context.HasAlreadyAOEHitTarget(gameObject))
						{
							if (!this._ignoreDestructibles || !(gameObject.GetComponent<DestructibleComponent>() != null))
							{
								Vector3 to = gameObject.transform.position - centerPos;
								Vector3 from = forwardVector;
								from.y = 0f;
								to.y = 0f;
								if (value >= 360f || value <= 0f || Vector3.Angle(from, to) <= value / 2f)
								{
									if (!this._targetClasses.IsDifferent(gameObject))
									{
										float radiusMin = this.RadiusMin;
										if (to.sqrMagnitude >= radiusMin * radiusMin)
										{
											StatsComponent statsComponent = (!(gameObject != null)) ? null : gameObject.GetComponent<StatsComponent>();
											if (base.Owner != null && gameObject != null && effectAOEModel.effect.targetType.IsValidTarget(base.Context.Source, gameObject) && (statsComponent == null || statsComponent.IsAlive))
											{
												EffectContext effectContext = EffectContext.Create();
												effectContext.Initialize(base.Owner, gameObject, base.Context.Ability);
												effectContext.LinkContextValues(base.Context);
												effectContext.OriginPosition = centerPos;
												effectContext.OriginTransform = sourceTransform;
												effectContext.AddAOETarget(gameObject);
												this._effect.CreateAndCast(base.Owner, gameObject, effectContext);
												if (gameObject.GetComponent<BaseStatsComponent>().IsCountedAsTarget || this._shouldCountDestructibles)
												{
													num++;
												}
												num2 = num4;
												flag = true;
											}
										}
									}
								}
							}
						}
					}
				}
				num3++;
			}
			if (this._cycleTargets)
			{
				this._targetCycleIndex = num2 + 1;
			}
		}
		else if (effectAOEModel.targetingType == EffectAOEModel.eTargetingType.Positions)
		{
			flag = true;
			int count = (effectAOEModel.minPositions != effectAOEModel.maxPositions) ? UnityEngine.Random.Range(effectAOEModel.minPositions, effectAOEModel.maxPositions) : effectAOEModel.maxPositions;
			if (effectAOEModel.rememberPreviousPositions)
			{
				float num5 = Vector3.Distance(this._prevPosition, centerPos);
				if (num5 < this._radius.Value * 2f)
				{
					Vector3 b2 = (centerPos - this._prevPosition).normalized * (this._radius.Value * 2f - num5);
					centerPos += b2;
				}
			}
			List<Vector3> randomPointsOnNavmesh = AStarPathfindingUtils.GetRandomPointsOnNavmesh(centerPos, count, this.Radius, this.RadiusMin, effectAOEModel.minDistanceBetweenPositions);
			for (int j = 0; j < randomPointsOnNavmesh.Count; j++)
			{
				EffectContext effectContext2 = EffectContext.Create();
				effectContext2.Initialize(base.Owner, randomPointsOnNavmesh[j], base.Context.Ability);
				effectContext2.LinkContextValues(base.Context);
				effectContext2.OriginPosition = centerPos;
				effectContext2.OriginTransform = sourceTransform;
				this._effect.CreateAndCast(base.Owner, randomPointsOnNavmesh[j], effectContext2);
			}
			this._prevPosition = centerPos;
		}
		if (this._centerEffect != null && (!this._ignoreCenterEffectWithTargets || !flag))
		{
			this._centerEffect.CreateAndCast(base.Owner, centerPos, base.Context);
		}
	}

	// Token: 0x0600298D RID: 10637 RVA: 0x000F448C File Offset: 0x000F268C
	private Vector3 GetForwardVector(Vector3 position, Transform sourceTransform = null)
	{
		EffectAOEModel effectAOEModel = base.Model as EffectAOEModel;
		Vector3 vector = position - base.Context.OriginPosition;
		if (vector.sqrMagnitude == 0f)
		{
			vector = position - base.Context.SourcePosition;
		}
		vector.Normalize();
		if (this._bone != null)
		{
			vector = this._bone.forward;
		}
		else if ((effectAOEModel.centerOnCaster || effectAOEModel.useFacing) && (vector == Vector3.zero || effectAOEModel.useFacing))
		{
			if (sourceTransform == null)
			{
				if (base.Context.Source == null)
				{
					vector = base.Context.Direction.Value;
				}
				else
				{
					vector = base.Context.Source.transform.forward.normalized;
				}
			}
			else
			{
				vector = sourceTransform.forward.normalized;
			}
		}
		return vector;
	}

	// Token: 0x0600298E RID: 10638 RVA: 0x000F45A4 File Offset: 0x000F27A4
	private Transform GetBoneFromSource()
	{
		Transform result = null;
		EffectAOEModel effectAOEModel = base.Model as EffectAOEModel;
		if (effectAOEModel.boneName != null && effectAOEModel.boneName != string.Empty)
		{
			Controller component = base.Context.Source.GetComponent<Controller>();
			if (component != null && component.SkinnedRigPrefab != null)
			{
				Transform inRoot = component.SkinnedRigPrefab.transform ?? base.Context.Source.transform;
				result = GameUtils.SearchHierarchyForBone(inRoot, effectAOEModel.boneName, true, false);
			}
		}
		return result;
	}

	// Token: 0x0600298F RID: 10639 RVA: 0x000F4640 File Offset: 0x000F2840
	public static void UpdateExpansion(ref float currentExpansionTime, ref float totalExpansionTime, float dt)
	{
		if (totalExpansionTime > 0f && currentExpansionTime < totalExpansionTime)
		{
			currentExpansionTime += dt;
			if (currentExpansionTime > totalExpansionTime)
			{
				currentExpansionTime = totalExpansionTime;
			}
		}
	}

	// Token: 0x0400330E RID: 13070
	private IReferencedValue<float> _radius;

	// Token: 0x0400330F RID: 13071
	private IReferencedValue<float> _radiusMin;

	// Token: 0x04003310 RID: 13072
	private IReferencedValue<float> _castLength;

	// Token: 0x04003311 RID: 13073
	private IReferencedValue<float> _coneAngle;

	// Token: 0x04003312 RID: 13074
	private int _maxVictims;

	// Token: 0x04003313 RID: 13075
	private GameObject _aoeSensor;

	// Token: 0x04003314 RID: 13076
	private float _totalExpansionTime;

	// Token: 0x04003315 RID: 13077
	private float _currentExpansionTime;

	// Token: 0x04003316 RID: 13078
	private float _totalExpansionTimeRadiusMin;

	// Token: 0x04003317 RID: 13079
	private float _currentExpansionTimeRadiusMin;

	// Token: 0x04003318 RID: 13080
	private float _repeatTick;

	// Token: 0x04003319 RID: 13081
	private float _nextTick;

	// Token: 0x0400331A RID: 13082
	private Vector3 _prevPosition;

	// Token: 0x0400331B RID: 13083
	private Vector3 _relativeOffset;

	// Token: 0x0400331C RID: 13084
	private eMonsterClass _targetClasses;

	// Token: 0x0400331D RID: 13085
	private bool _ignoreOwner;

	// Token: 0x0400331E RID: 13086
	private bool _ignoreTarget;

	// Token: 0x0400331F RID: 13087
	private bool _ignoreCenterEffectWithTargets;

	// Token: 0x04003320 RID: 13088
	private bool _ignoreRepeatedTargets;

	// Token: 0x04003321 RID: 13089
	private bool _shouldCountDestructibles;

	// Token: 0x04003322 RID: 13090
	private bool _ignoreDestructibles;

	// Token: 0x04003323 RID: 13091
	private bool _cycleTargets;

	// Token: 0x04003324 RID: 13092
	private int _targetCycleIndex;

	// Token: 0x04003325 RID: 13093
	private Transform _bone;

	// Token: 0x04003326 RID: 13094
	private EffectModel _effect;

	// Token: 0x04003327 RID: 13095
	private EffectModel _centerEffect;
}
