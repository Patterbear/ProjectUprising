using System;
using System.Collections.Generic;
using EB.Replication;
using UnityEngine;

// Token: 0x020004F9 RID: 1273
public class EffectEnemyTransform : Effect
{
	// Token: 0x170005F1 RID: 1521
	// (get) Token: 0x060029FE RID: 10750 RVA: 0x000F71E8 File Offset: 0x000F53E8
	public override bool IsFinished
	{
		get
		{
			if (this._controller == null || this._controller.CharacterComponent == null)
			{
				this.RemoveImmuneEffect();
				return true;
			}
			TransformStateHandler stateHandler = this._controller.CharacterComponent.GetStateHandler<TransformStateHandler>();
			if (stateHandler == null)
			{
				this.RemoveImmuneEffect();
				return true;
			}
			if (stateHandler.IsAnimationCompleted)
			{
				this.RemoveImmuneEffect();
				return true;
			}
			return false;
		}
	}

	// Token: 0x060029FF RID: 10751 RVA: 0x000F7258 File Offset: 0x000F5458
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
	}

	// Token: 0x06002A00 RID: 10752 RVA: 0x000F7264 File Offset: 0x000F5464
	protected override void Reset()
	{
		base.Reset();
		this._controller = null;
		this._locomotionComponent = null;
		this._immuneEffect = null;
	}

	// Token: 0x06002A01 RID: 10753 RVA: 0x000F7284 File Offset: 0x000F5484
	public override void Start()
	{
		base.Start();
		GameObject target = base.Context.Target;
		this._controller = target.GetComponent<EnemyController>();
		this._controller.CharacterComponent.State = eCharacterState.Transform;
		this._locomotionComponent = target.GetComponent<LocomotionComponentAPP>();
		if (this._locomotionComponent != null)
		{
			this._locomotionComponent.enabled = false;
		}
		if (Manager.IsHost)
		{
			EffectEnemyTransformModel effectEnemyTransformModel = base.Model as EffectEnemyTransformModel;
			if (effectEnemyTransformModel.characterModels != null && effectEnemyTransformModel.characterModels.Count > 0)
			{
				List<CharacterModel> characterModels = effectEnemyTransformModel.characterModels;
				List<Vector3> list;
				if (effectEnemyTransformModel.count > 1 && effectEnemyTransformModel.radius > 0f)
				{
					list = AStarPathfindingUtils.GetRandomPointsOnNavmesh(target.transform.position, effectEnemyTransformModel.count, effectEnemyTransformModel.radius, 0f, 0f);
				}
				else
				{
					list = new List<Vector3>(1);
					list.Add(target.transform.position);
				}
				List<TransformData> list2 = new List<TransformData>(effectEnemyTransformModel.count);
				for (int i = 0; i < effectEnemyTransformModel.count; i++)
				{
					int index = UnityEngine.Random.Range(0, characterModels.Count);
					CharacterModel cm = characterModels[index];
					Vector3 pos = (i >= list.Count) ? target.transform.position : list[i];
					list2.Add(new TransformData(cm, pos, target.transform.rotation));
				}
				this._controller.ParentSpawnerLoc.Transform(this._controller.gameObject, (int)effectEnemyTransformModel.animationIndex, list2);
			}
			else
			{
				DebugSystem.Log("There is not a character model to transform to in effect", LogType.Error);
			}
		}
		if (EffectEnemyTransform._immuneEffectModel == null)
		{
			EffectEnemyTransform._immuneEffectModel = ScriptableObject.CreateInstance<EffectConditionModel>();
			EffectEnemyTransform._immuneEffectModel.durationFormula = new LinkedEffectValueModel("-1");
			EffectEnemyTransform._immuneEffectModel.condition = ConditionComponent.eCondition.Immune;
		}
		this._immuneEffect = EffectEnemyTransform._immuneEffectModel.CreateAndCast(base.Owner, target, base.Context);
	}

	// Token: 0x06002A02 RID: 10754 RVA: 0x000F7490 File Offset: 0x000F5690
	protected override void Stop()
	{
		base.Stop();
		if (this._locomotionComponent != null)
		{
			this._locomotionComponent.enabled = true;
		}
		this.RemoveImmuneEffect();
	}

	// Token: 0x06002A03 RID: 10755 RVA: 0x000F74BC File Offset: 0x000F56BC
	private void RemoveImmuneEffect()
	{
		if (this._immuneEffect != null)
		{
			this._immuneEffect.Remove();
			this._immuneEffect = null;
		}
	}

	// Token: 0x04003372 RID: 13170
	private EnemyController _controller;

	// Token: 0x04003373 RID: 13171
	private LocomotionComponentAPP _locomotionComponent;

	// Token: 0x04003374 RID: 13172
	private static EffectConditionModel _immuneEffectModel;

	// Token: 0x04003375 RID: 13173
	private Effect _immuneEffect;
}
