using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020004F2 RID: 1266
public class EffectDash : Effect
{
	// Token: 0x170005EC RID: 1516
	// (get) Token: 0x060029CD RID: 10701 RVA: 0x000F6210 File Offset: 0x000F4410
	public override bool IsFinished
	{
		get
		{
			return this._isFinished;
		}
	}

	// Token: 0x060029CE RID: 10702 RVA: 0x000F6218 File Offset: 0x000F4418
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
		EffectDashModel effectDashModel = model as EffectDashModel;
		if (null != effectDashModel)
		{
			this._radius = effectDashModel.collisionRadius;
			this._maxVictims = effectDashModel.maxVictims;
		}
	}

	// Token: 0x060029CF RID: 10703 RVA: 0x000F625C File Offset: 0x000F445C
	protected override void Reset()
	{
		base.Reset();
		this._radius = 0f;
		this._maxVictims = 0;
		this._previouslyDamaged = new HashSet<GameObject>();
		this._dashModel = null;
		this._characterComponent = null;
		this._previousPosition = default(Vector3);
	}

	// Token: 0x060029D0 RID: 10704 RVA: 0x000F62AC File Offset: 0x000F44AC
	public void DamageCharacters(Vector3 from, Vector3 to)
	{
		if (this._dashModel.effect == null || base.Context.Source == null)
		{
			return;
		}
		int layerMask = 1 << LayerMask.NameToLayer("Player") | 1 << LayerMask.NameToLayer("Enemy");
		Vector3 a = to - from;
		if (a.sqrMagnitude > 9.9999994E-11f && this._previouslyDamaged.Count < this._maxVictims)
		{
			RaycastHit[] array = Physics.SphereCastAll(from, this._radius, a / a.magnitude, a.magnitude + this._radius, layerMask);
			int num = 0;
			while (num < array.Length && this._previouslyDamaged.Count < this._maxVictims)
			{
				if (null != array[num].collider && null != array[num].collider.gameObject)
				{
					GameObject gameObject = array[num].collider.gameObject;
					if (!(gameObject == base.Context.Source) && this._dashModel.effect.targetType.IsValidTarget(base.Context.Source, gameObject))
					{
						if (!this._previouslyDamaged.Contains(gameObject))
						{
							EffectContext effectContext = EffectContext.Create();
							if (base.Context.Source != null)
							{
								effectContext.Initialize(base.Context.Source, gameObject, null);
								this._dashModel.effect.CreateAndCast(base.Context.Source, gameObject, effectContext);
								this._previouslyDamaged.Add(gameObject);
							}
							else
							{
								DebugSystem.LogError("Trying to damage characters from dash with a bad context source.");
								DebugSystem.LogError("Context.Target is " + base.Context.Target);
								DebugSystem.LogError("Context Reference is Alive? " + base.Context.IsRefAlive);
							}
						}
					}
				}
				num++;
			}
		}
	}

	// Token: 0x060029D1 RID: 10705 RVA: 0x000F64D4 File Offset: 0x000F46D4
	public override void Start()
	{
		this._dashModel = (base.Model as EffectDashModel);
		this._isFinished = false;
		this._previouslyDamaged.Clear();
		this._characterComponent = base.Context.Source.GetComponent<CharacterComponent>();
		this._locomotionComponent = base.Context.Source.GetComponent<LocomotionComponentAPP>();
		this._previousUpdateSpeedEachFrame = this._characterComponent.UpdateSpeedEachFrame;
		this._characterComponent.UpdateSpeedEachFrame = false;
		this._locomotionComponent.GetComponent<NetworkLocomotionComponent>().EnableNetworkSynchronization(false);
		this._locomotionComponent.OverrideHostControl(true);
		this._locomotionComponent.TurnOnAvoidance(false);
		this._previousMaxSpeed = this._locomotionComponent.MaxSpeed;
		this._locomotionComponent.MaxSpeed = this._dashModel.dashSpeed;
		if (this._dashModel.sourceEffect != null)
		{
			this._dashModel.sourceEffect.CreateAndCast(base.Context.Source, base.Context.Source, base.Context);
		}
		EventManager.instance.AddListener<PathTargetReachedEvent>(new EventManager.EventDelegate<PathTargetReachedEvent>(this.OnPathTargetReached), 0);
		base.Owner.GetComponent<CharacterTargetingComponent>().SetMovementTarget(new Vector3?(base.Context.TargetPosition), true, false);
		this._previousPosition = base.Context.Source.transform.position;
	}

	// Token: 0x060029D2 RID: 10706 RVA: 0x000F6634 File Offset: 0x000F4834
	protected override void Stop()
	{
		if (this._dashModel.arrivalEffect != null && base.Context.Source != null)
		{
			this._dashModel.arrivalEffect.CreateAndCast(base.Context.Source, base.Context.Source, base.Context);
		}
		this._characterComponent.UpdateSpeedEachFrame = this._previousUpdateSpeedEachFrame;
		this._locomotionComponent.GetComponent<NetworkLocomotionComponent>().Reset();
		this._locomotionComponent.OverrideHostControl(false);
		this._locomotionComponent.TurnOnAvoidance(true);
		this._locomotionComponent.MaxSpeed = this._previousMaxSpeed;
	}

	// Token: 0x060029D3 RID: 10707 RVA: 0x000F66E4 File Offset: 0x000F48E4
	protected override void UpdateEffect()
	{
		if (base.Context.Source == null)
		{
			return;
		}
		this.DamageCharacters(this._previousPosition, base.Context.Source.transform.position);
		this._previousPosition = base.Context.Source.transform.position;
	}

	// Token: 0x060029D4 RID: 10708 RVA: 0x000F6744 File Offset: 0x000F4944
	private void OnPathTargetReached(PathTargetReachedEvent evt)
	{
		EventManager.instance.RemoveListener<PathTargetReachedEvent>(new EventManager.EventDelegate<PathTargetReachedEvent>(this.OnPathTargetReached));
		this._isFinished = true;
	}

	// Token: 0x0400334F RID: 13135
	private float _radius;

	// Token: 0x04003350 RID: 13136
	private int _maxVictims;

	// Token: 0x04003351 RID: 13137
	private HashSet<GameObject> _previouslyDamaged = new HashSet<GameObject>();

	// Token: 0x04003352 RID: 13138
	private EffectDashModel _dashModel;

	// Token: 0x04003353 RID: 13139
	private CharacterComponent _characterComponent;

	// Token: 0x04003354 RID: 13140
	private Vector3 _previousPosition;

	// Token: 0x04003355 RID: 13141
	private LocomotionComponentAPP _locomotionComponent;

	// Token: 0x04003356 RID: 13142
	private float _previousMaxSpeed;

	// Token: 0x04003357 RID: 13143
	private bool _previousUpdateSpeedEachFrame;

	// Token: 0x04003358 RID: 13144
	private bool _isFinished;
}
