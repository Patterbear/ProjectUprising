using System;
using UnityEngine;

// Token: 0x020004EC RID: 1260
public class EffectBeam : Effect
{
	// Token: 0x0600299B RID: 10651 RVA: 0x000F4994 File Offset: 0x000F2B94
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
		this._beamModel = (model as EffectBeamModel);
	}

	// Token: 0x0600299C RID: 10652 RVA: 0x000F49AC File Offset: 0x000F2BAC
	protected override void Reset()
	{
		base.Reset();
		this._beamInstance = null;
		this._startInstance = null;
		this._beamModel = null;
		this._targetTransform = null;
		this._parentTransform = null;
		this._targetPosition = default(Vector3);
		this._particleSystemRenderer = null;
	}

	// Token: 0x0600299D RID: 10653 RVA: 0x000F49F8 File Offset: 0x000F2BF8
	public override void Start()
	{
		GameObject startPrefab = this._beamModel.StartPrefab;
		GameObject beamPrefab = this._beamModel.BeamPrefab;
		Vector3 vector = default(Vector3);
		Transform transform = null;
		if (this._beamModel.startLocation == EffectBeamModel.eLocation.Bone && base.Context.Source != null && this._beamModel.startBoneName != null)
		{
			Transform inRoot = base.Context.Source.GetComponent<Controller>().SkinnedRigPrefab.transform ?? base.Context.Source.transform;
			transform = GameUtils.SearchHierarchyForBone(inRoot, this._beamModel.startBoneName, false, false);
		}
		else
		{
			EffectBeamModel.eLocation startLocation = this._beamModel.startLocation;
			if (startLocation != EffectBeamModel.eLocation.Feet)
			{
				if (startLocation == EffectBeamModel.eLocation.Center)
				{
					vector = ((!(base.Context.Source != null)) ? base.Context.SourcePosition : base.Context.SourceCollider.bounds.center);
				}
			}
			else
			{
				vector = base.Context.OriginPosition;
			}
		}
		if (transform != null)
		{
			vector = transform.position;
		}
		if (this._beamModel.startOffsetType == EffectBeamModel.eOffsetType.Relative)
		{
			if (base.Context.Source != null)
			{
				vector += Vector3.Scale(this._beamModel.startOffset, base.Context.SourceCollider.bounds.extents);
			}
		}
		else
		{
			vector += this._beamModel.startOffset;
		}
		try
		{
			this._beamInstance = (GameObject)ObjectManager.instance.GetNext(beamPrefab, vector, default(Quaternion), string.Empty);
		}
		catch (NullReferenceException ex)
		{
			if (beamPrefab == null)
			{
				Debug.LogError("Beam Effect has no prefab: " + ((this._beamModel._beamPrefabRef == null) ? string.Empty : this._beamModel._beamPrefabRef.fileName));
			}
			else
			{
				Debug.LogError("Oops! You probably forgot to put a Generic Pool Logic or FXPoolable on this prefab: " + beamPrefab.name);
			}
			throw ex;
		}
		this.FindParticleSystem();
		if (null != startPrefab)
		{
			try
			{
				this._startInstance = (GameObject)ObjectManager.instance.GetNext(startPrefab, vector, default(Quaternion), string.Empty);
			}
			catch (NullReferenceException ex2)
			{
				Debug.LogError("Oops! You probably forgot to put a Generic Pool Logic or FXPoolable on this prefab: " + startPrefab.name);
				throw ex2;
			}
		}
		if (this._startInstance != null)
		{
			FXPoolable component = this._startInstance.GetComponent<FXPoolable>();
			if (component != null)
			{
				component.ToggleLowerQuality(!base.Context.IsCasterImportant());
			}
			component = this._beamInstance.GetComponent<FXPoolable>();
			if (component != null)
			{
				component.ToggleLowerQuality(!base.Context.IsCasterImportant());
			}
		}
		if (this._beamModel.endLocation == EffectBeamModel.eLocation.Feet)
		{
			this._targetPosition = base.Context.TargetPosition;
		}
		else if (this._beamModel.endLocation == EffectBeamModel.eLocation.Center)
		{
			this._targetPosition = ((!(null != base.Context.Target)) ? base.Context.TargetPosition : base.Context.TargetCollider.bounds.center);
		}
		else if (this._beamModel.endLocation == EffectBeamModel.eLocation.Bone && base.Context.Target != null)
		{
			Controller component2 = base.Context.Target.GetComponent<Controller>();
			if (component2 != null)
			{
				Transform transform2 = (!(component2.SkinnedRigPrefab != null)) ? base.Context.Target.transform : component2.SkinnedRigPrefab.transform;
				this._targetTransform = GameUtils.SearchHierarchyForBone(transform2, this._beamModel.startBoneName, false, false);
				this._targetPosition = ((!(this._targetTransform != null)) ? transform2.position : this._targetTransform.position);
				this._targetTransform = ((this._beamModel.endAttachment != EffectBeamModel.eAttachment.Attached) ? null : this._targetTransform);
			}
			else
			{
				this._targetPosition = base.Context.TargetPosition;
			}
		}
		if (null == this._targetTransform && this._beamModel.endAttachment == EffectBeamModel.eAttachment.Attached)
		{
			this._targetTransform = ((!(null != base.Context.Target)) ? null : base.Context.Target.transform);
		}
		this._targetPosition = this.ApplyEndOffset(this._targetPosition);
		this._beamInstance.transform.LookAt(this._targetPosition);
		if (this._startInstance != null)
		{
			this._startInstance.transform.LookAt(this._targetPosition);
		}
		this.ScaleBeamToReachTarget();
		if (this._beamModel == null)
		{
			return;
		}
		if (this._beamModel.startAttachment == EffectBeamModel.eAttachment.Attached)
		{
			if (this._beamModel.startLocation == EffectBeamModel.eLocation.Bone && null != transform)
			{
				this._parentTransform = transform;
				if (this._startInstance != null)
				{
					this._startInstance.transform.parent = transform;
				}
			}
			else if (base.Context.Source != null)
			{
				Transform transform3 = base.Context.Source.transform;
				if (base.Context.OriginTransform)
				{
					transform3 = base.Context.OriginTransform;
				}
				this._parentTransform = transform3;
				if (this._startInstance != null)
				{
					this._startInstance.transform.parent = transform3;
				}
			}
		}
		if (this._beamModel.effectModifier != null)
		{
			EffectContext effectContext = EffectContext.Create();
			effectContext.Initialize(base.Context.Source, this._beamInstance, null);
			effectContext.LinkContextValues(base.Context);
			this._beamModel.effectModifier.CreateAndCast(base.Owner, this._beamInstance, effectContext);
		}
	}

	// Token: 0x0600299E RID: 10654 RVA: 0x000F50A4 File Offset: 0x000F32A4
	protected override void UpdateEffect()
	{
		base.UpdateEffect();
		if (this._parentTransform != null)
		{
			this._beamInstance.transform.position = this._parentTransform.transform.position;
		}
		if (null != this._targetTransform)
		{
			this._targetPosition = this.ApplyEndOffset(this._targetTransform.position);
		}
		if (null != this._beamInstance)
		{
			this._beamInstance.transform.LookAt(this._targetPosition);
			if (this._startInstance != null)
			{
				this._startInstance.transform.LookAt(this._targetPosition);
			}
			this.ScaleBeamToReachTarget();
		}
	}

	// Token: 0x0600299F RID: 10655 RVA: 0x000F5164 File Offset: 0x000F3364
	protected override void Stop()
	{
		if (this._beamInstance != null)
		{
			ObjectManager.instance.DestroyManagedObject(this._beamInstance, 0f, false);
		}
		if (this._startInstance != null)
		{
			ObjectManager.instance.DestroyManagedObject(this._startInstance, 0f, false);
		}
		base.Stop();
	}

	// Token: 0x060029A0 RID: 10656 RVA: 0x000F51C8 File Offset: 0x000F33C8
	private void FindParticleSystem()
	{
		if (this._beamModel.particleName.Length == 0)
		{
			return;
		}
		Transform transform = GameUtils.SearchHierarchyForBone(this._beamInstance.transform, this._beamModel.particleName, false, false);
		if (transform != null)
		{
			this._particleSystemRenderer = transform.GetComponent<ParticleSystemRenderer>();
		}
		else
		{
			string text = this.GetPossibleTargets(this._beamInstance.transform, string.Empty);
			text = text.Substring(0, text.Length - 2);
			DebugSystem.Log(string.Format("Could not find {0}! Did you mean: {1}?", this._beamModel.particleName, text), "EffectBeam", LogType.Error);
		}
	}

	// Token: 0x060029A1 RID: 10657 RVA: 0x000F5270 File Offset: 0x000F3470
	private Vector3 ApplyEndOffset(Vector3 position)
	{
		if (this._beamModel.endOffsetType == EffectBeamModel.eOffsetType.Relative && null != base.Context.Target)
		{
			return position + Vector3.Scale(this._beamModel.endOffset, base.Context.TargetCollider.bounds.extents);
		}
		return position + this._beamModel.endOffset;
	}

	// Token: 0x060029A2 RID: 10658 RVA: 0x000F52E4 File Offset: 0x000F34E4
	private void ScaleBeamToReachTarget()
	{
		float num = Vector3.Distance(this._beamInstance.transform.position, this._targetPosition);
		if (this._beamModel.minLength > 0f && num < this._beamModel.minLength)
		{
			this.Remove();
			return;
		}
		if (null != this._particleSystemRenderer)
		{
			this._particleSystemRenderer.lengthScale = num / this._particleSystemRenderer.GetComponent<ParticleSystem>().startSize;
		}
	}

	// Token: 0x060029A3 RID: 10659 RVA: 0x000F5368 File Offset: 0x000F3568
	private string GetPossibleTargets(Transform target, string str = "")
	{
		foreach (object obj in target)
		{
			Transform transform = (Transform)obj;
			str = str + transform.name + ", ";
			str = this.GetPossibleTargets(transform, str);
		}
		return str;
	}

	// Token: 0x0400332B RID: 13099
	private GameObject _beamInstance;

	// Token: 0x0400332C RID: 13100
	private GameObject _startInstance;

	// Token: 0x0400332D RID: 13101
	private EffectBeamModel _beamModel;

	// Token: 0x0400332E RID: 13102
	private Transform _targetTransform;

	// Token: 0x0400332F RID: 13103
	private Transform _parentTransform;

	// Token: 0x04003330 RID: 13104
	private Vector3 _targetPosition;

	// Token: 0x04003331 RID: 13105
	private ParticleSystemRenderer _particleSystemRenderer;
}
