using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020001CE RID: 462
public class AOESensor : MonoBehaviour
{
	// Token: 0x17000238 RID: 568
	// (get) Token: 0x06000FF6 RID: 4086 RVA: 0x000830A4 File Offset: 0x000812A4
	public float RadiusMin
	{
		get
		{
			return this._targetRadiusMin * ((this._expansionTimeRadiusMin <= 0f) ? 1f : (this._currentExpansionTimeRadiusMin / this._expansionTimeRadiusMin));
		}
	}

	// Token: 0x06000FF7 RID: 4087 RVA: 0x000830E0 File Offset: 0x000812E0
	private void OnTriggerEnter(Collider other)
	{
		Vector3 to = other.transform.position - base.transform.position;
		if (this._coneAngle < 360f && this._coneAngle > 0f && Vector3.Angle(this._forward, to) > this._coneAngle / 2f)
		{
			return;
		}
		float radiusMin = this.RadiusMin;
		if (to.sqrMagnitude <= radiusMin * radiusMin)
		{
			return;
		}
		this.ApplyEffect(other.gameObject);
	}

	// Token: 0x06000FF8 RID: 4088 RVA: 0x0008316C File Offset: 0x0008136C
	private void ApplyEffect(GameObject target)
	{
		if (this.IsValidTarget(target) && !this._effectsCreated.ContainsKey(target))
		{
			this._context.OriginPosition = base.transform.position;
			this._context.Target = target;
			this._context.TargetPosition = target.transform.position;
			Effect effect = this._effectModel.CreateAndCast(this._source, target, this._context);
			if (effect != null && !effect.IsInstant)
			{
				this._effectsCreated.Add(target, effect);
			}
			this._victimCount++;
			if (this._victimCount >= this._maxVictims)
			{
				this.DeactivateCenterEffect();
			}
		}
	}

	// Token: 0x06000FF9 RID: 4089 RVA: 0x0008322C File Offset: 0x0008142C
	private bool IsValidTarget(GameObject target)
	{
		StatsComponent statsComponent = (!(target != null)) ? null : target.GetComponent<StatsComponent>();
		return this._targetType.IsValidTarget(this._source, target) && this._victimCount < this._maxVictims && this._targetClasses.IsSame(target) && (statsComponent == null || statsComponent.IsAlive);
	}

	// Token: 0x06000FFA RID: 4090 RVA: 0x000832A4 File Offset: 0x000814A4
	private void OnTriggerExit(Collider other)
	{
		if (!this._effectsCreated.ContainsKey(other.gameObject))
		{
			return;
		}
		Effect effect = this._effectsCreated[other.gameObject];
		if (effect != null)
		{
			effect.Remove();
		}
		this._effectsCreated.Remove(other.gameObject);
	}

	// Token: 0x06000FFB RID: 4091 RVA: 0x000832F8 File Offset: 0x000814F8
	private void Awake()
	{
		this._sphereCollider = (SphereCollider)base.GetComponent<Collider>();
	}

	// Token: 0x06000FFC RID: 4092 RVA: 0x0008330C File Offset: 0x0008150C
	private void Update()
	{
		EffectAOE.UpdateExpansion(ref this._currentExpansionTime, ref this._expansionTime, Time.deltaTime);
		EffectAOE.UpdateExpansion(ref this._currentExpansionTimeRadiusMin, ref this._expansionTimeRadiusMin, Time.deltaTime);
		if (this._currentExpansionTime >= this._expansionTime)
		{
			this._sphereCollider.radius = this._targetRadius;
		}
		else
		{
			this._sphereCollider.radius = this._targetRadius * (this._currentExpansionTime / this._expansionTime);
		}
		if (this._centerOnCaster)
		{
			Vector3 position;
			if (this._bone != null)
			{
				position = this._bone.position;
				this._forward = this._bone.forward;
			}
			else
			{
				position = this._source.transform.position;
				this._forward = this._source.transform.forward;
			}
			position.y = base.transform.position.y;
			base.transform.position = position + GameUtils.CalculateOffsetVectorWRTForward(this._forward, this._relativeOffset);
		}
	}

	// Token: 0x06000FFD RID: 4093 RVA: 0x0008342C File Offset: 0x0008162C
	public void Activate(GameObject source, float radius, float timeToReach, float radiusMin, float timeToReachRadiusMin, int maxVictims, EffectTargetType targetType, EffectModel effectModel, EffectModel centerEffectModel, EffectContext context, bool ignoreOwner, Vector3 forward, float coneAngle, eMonsterClass targetClasses, bool centerOnCaster, Transform bone, Vector3 relativeOffset)
	{
		this._effectsCreated = new Dictionary<GameObject, Effect>();
		this._sphereCollider.radius = ((timeToReach <= 0f) ? radius : 0f);
		this._bone = bone;
		this._centerOnCaster = centerOnCaster;
		this._targetClasses = targetClasses;
		this._relativeOffset = relativeOffset;
		this._expansionTime = timeToReach;
		this._targetRadius = radius;
		this._currentExpansionTime = 0f;
		this._expansionTimeRadiusMin = timeToReachRadiusMin;
		this._targetRadiusMin = radiusMin;
		this._currentExpansionTimeRadiusMin = 0f;
		this._effectsCreated.Clear();
		this._source = source;
		this._targetType = targetType;
		this._effectModel = effectModel;
		this._context = context;
		this._context.RetainReference();
		this._centerEffectContext = EffectContext.Create();
		this._centerEffectContext.Initialize(context);
		this._centerEffectContext.Target = null;
		this._centerEffectContext.TargetPosition = base.transform.position;
		this._maxVictims = maxVictims;
		this._victimCount = 0;
		this._coneAngle = coneAngle;
		this._forward = forward;
		this._centerEffectsCreated = new List<Effect>();
		this._centerEffectModel = centerEffectModel;
		if (this._centerEffectModel != null)
		{
			Effect effect = this._centerEffectModel.CreateAndCast(this._source, base.transform.position, this._centerEffectContext);
			if (effect.Model == null)
			{
				Debug.LogError("Center Effect Model is null!");
			}
			else
			{
				this._centerEffectsCreated.Add(effect);
			}
		}
		List<Controller> allTeamMembers = TeamManager.Instance.GetAllTeamMembers();
		for (int i = 0; i < allTeamMembers.Count; i++)
		{
			Controller controller = allTeamMembers[i];
			if (coneAngle >= 360f || coneAngle <= 0f || Vector3.Angle(forward, controller.transform.position - base.transform.position) <= coneAngle / 2f)
			{
				float sqrMagnitude = (controller.transform.position - base.transform.position).sqrMagnitude;
				if (sqrMagnitude <= radius * radius)
				{
					float radiusMin2 = this.RadiusMin;
					if (sqrMagnitude >= radiusMin2 * radiusMin2)
					{
						this.ApplyEffect(controller.gameObject);
					}
				}
			}
		}
	}

	// Token: 0x06000FFE RID: 4094 RVA: 0x00083680 File Offset: 0x00081880
	public void OnDisable()
	{
		this.Deactivate();
	}

	// Token: 0x06000FFF RID: 4095 RVA: 0x00083688 File Offset: 0x00081888
	public void Deactivate()
	{
		if (this._effectsCreated != null)
		{
			foreach (GameObject gameObject in this._effectsCreated.Keys)
			{
				if (gameObject != null)
				{
					Effect effect = this._effectsCreated[gameObject];
					if (effect != null)
					{
						effect.RemoveQueued();
					}
				}
			}
			this._context.ReleaseReference();
			this.DeactivateCenterEffect();
			this._targetType = null;
			this._effectModel = null;
			this._context = null;
			this._centerEffectContext = null;
			this._maxVictims = 0;
			this._effectsCreated.Clear();
			this._centerEffectModel = null;
		}
	}

	// Token: 0x06001000 RID: 4096 RVA: 0x00083764 File Offset: 0x00081964
	public void DeactivateCenterEffect()
	{
		if (this._centerEffectsCreated != null)
		{
			foreach (Effect effect in this._centerEffectsCreated)
			{
				if (effect != null)
				{
					effect.Remove();
				}
			}
			this._centerEffectsCreated.Clear();
		}
	}

	// Token: 0x04000C9E RID: 3230
	private GameObject _source;

	// Token: 0x04000C9F RID: 3231
	private Transform _bone;

	// Token: 0x04000CA0 RID: 3232
	private EffectTargetType _targetType;

	// Token: 0x04000CA1 RID: 3233
	private EffectModel _effectModel;

	// Token: 0x04000CA2 RID: 3234
	private EffectModel _centerEffectModel;

	// Token: 0x04000CA3 RID: 3235
	private Dictionary<GameObject, Effect> _effectsCreated;

	// Token: 0x04000CA4 RID: 3236
	private List<Effect> _centerEffectsCreated;

	// Token: 0x04000CA5 RID: 3237
	private EffectContext _context;

	// Token: 0x04000CA6 RID: 3238
	private EffectContext _centerEffectContext;

	// Token: 0x04000CA7 RID: 3239
	private int _maxVictims;

	// Token: 0x04000CA8 RID: 3240
	private int _victimCount;

	// Token: 0x04000CA9 RID: 3241
	private eMonsterClass _targetClasses;

	// Token: 0x04000CAA RID: 3242
	private bool _centerOnCaster;

	// Token: 0x04000CAB RID: 3243
	private Vector3 _relativeOffset;

	// Token: 0x04000CAC RID: 3244
	private SphereCollider _sphereCollider;

	// Token: 0x04000CAD RID: 3245
	private float _expansionTime;

	// Token: 0x04000CAE RID: 3246
	private float _currentExpansionTime;

	// Token: 0x04000CAF RID: 3247
	private float _targetRadius;

	// Token: 0x04000CB0 RID: 3248
	private float _expansionTimeRadiusMin;

	// Token: 0x04000CB1 RID: 3249
	private float _currentExpansionTimeRadiusMin;

	// Token: 0x04000CB2 RID: 3250
	private float _targetRadiusMin;

	// Token: 0x04000CB3 RID: 3251
	private float _coneAngle;

	// Token: 0x04000CB4 RID: 3252
	private Vector3 _forward;
}
