using System;
using EB.Replication;
using UnityEngine;

// Token: 0x02000503 RID: 1283
public class EffectPrefab : Effect
{
	// Token: 0x06002A39 RID: 10809 RVA: 0x000F82AC File Offset: 0x000F64AC
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
		EffectPrefabModel effectPrefabModel = (EffectPrefabModel)model;
		this._replicated = effectPrefabModel.replicated;
		this._casterOnly = effectPrefabModel.casterOnly;
		this._prefab = effectPrefabModel.Prefab;
		this._location = effectPrefabModel.location;
		this._orientation = effectPrefabModel.orientation;
		this._attachment = effectPrefabModel.attachment;
		this._offsetType = effectPrefabModel.offsetType;
		this._invertOrientation = effectPrefabModel.invertOrientation;
		this._forceFixedOrientation = effectPrefabModel.forceFixedOrientation;
		this._clearTransformAfterAttaching = effectPrefabModel.clearTransformAfterAttach;
		this._updateEveryFrame = effectPrefabModel.updateEveryFrame;
		this._boneName = effectPrefabModel.boneName;
		this._boneRequired = effectPrefabModel.boneRequired;
		this._offset = effectPrefabModel.offset;
		this._effectModifier = effectPrefabModel.effectModifier;
		this._emissionGracePeriod = effectPrefabModel.emissionGracePeriodFloat;
		if (this._emissionGracePeriod < 0f)
		{
			this._emissionGracePeriod = 0f;
		}
		if (base.Duration > 0f)
		{
			base.Duration += this._emissionGracePeriod;
		}
	}

	// Token: 0x06002A3A RID: 10810 RVA: 0x000F83C8 File Offset: 0x000F65C8
	protected override void Reset()
	{
		base.Reset();
		this._prefab = null;
		this._replicated = false;
		this._casterOnly = false;
		this._instance = null;
		this._location = EffectPrefabModel.eLocation.SourceFeet;
		this._attachment = EffectPrefabModel.eAttachment.None;
		this._orientation = EffectPrefabModel.eOrientation.Default;
		this._offsetType = EffectPrefabModel.eOffsetType.Absolute;
		this._offset = default(Vector3);
		this._invertOrientation = false;
		this._forceFixedOrientation = false;
		this._updateEveryFrame = false;
		this._boneName = null;
		this._clearTransformAfterAttaching = false;
		this._effectModifier = null;
		this._sourceBone = null;
		this._parentTransform = null;
		this._emissionGracePeriod = 0f;
		this._hasDisabledEmission = false;
	}

	// Token: 0x06002A3B RID: 10811 RVA: 0x000F846C File Offset: 0x000F666C
	public override void Start()
	{
		if (this._prefab == null)
		{
			return;
		}
		if (this._replicated && !NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.Owner, null))
		{
			return;
		}
		if (this._casterOnly && base.Context.Source != PlayerManager.LocalPlayerGameObject())
		{
			return;
		}
		BaseStatsComponent baseStatsComponent = (!(base.Context.Source == null)) ? base.Context.Source.GetComponent<BaseStatsComponent>() : null;
		BaseStatsComponent baseStatsComponent2 = (!(base.Context.Target == null)) ? base.Context.Target.GetComponent<BaseStatsComponent>() : null;
		if (this._attachment == EffectPrefabModel.eAttachment.Source && baseStatsComponent != null && !baseStatsComponent.CanReceivePrefabEffects)
		{
			return;
		}
		if (this._attachment == EffectPrefabModel.eAttachment.Target && baseStatsComponent2 != null && !baseStatsComponent2.CanReceivePrefabEffects)
		{
			return;
		}
		Vector3 vector = default(Vector3);
		Quaternion quaternion = default(Quaternion);
		Transform bone;
		this.FindLocationAndBones(out bone);
		this.GetSourcePosition(out vector, out quaternion);
		switch (this._orientation)
		{
		case EffectPrefabModel.eOrientation.Casting:
			quaternion = Quaternion.LookRotation(base.Context.TargetPosition - base.Context.SourcePosition);
			break;
		case EffectPrefabModel.eOrientation.Source:
			if (base.Context.Source != null)
			{
				quaternion = base.Context.Source.transform.rotation;
			}
			break;
		case EffectPrefabModel.eOrientation.Target:
			if (base.Context.Target != null)
			{
				quaternion = base.Context.Target.transform.rotation;
			}
			break;
		case EffectPrefabModel.eOrientation.BeamCasting:
		{
			Vector3 euler = (!(base.Context.Source != null)) ? Vector3.zero : base.Context.Source.transform.rotation.eulerAngles;
			euler.x = Quaternion.LookRotation(base.Context.TargetPosition - vector).eulerAngles.x;
			quaternion = Quaternion.Euler(euler);
			break;
		}
		case EffectPrefabModel.eOrientation.AimDirection:
		{
			Vector3 vector2 = (base.Context.Ability != null) ? base.Context.Ability.AimDirection : (base.Context.TargetPosition - base.Context.SourcePosition);
			if (vector2 == Vector3.zero)
			{
				quaternion = Quaternion.identity;
			}
			else
			{
				quaternion = Quaternion.LookRotation(vector2);
			}
			break;
		}
		}
		if (this._invertOrientation)
		{
			quaternion = Quaternion.Inverse(quaternion);
		}
		this.CreatePrefab(vector, quaternion, bone);
		if (this._instance == null)
		{
			return;
		}
		this.ApplyAttachment();
		this.ApplyOffset();
		this.ApplyModifier();
	}

	// Token: 0x06002A3C RID: 10812 RVA: 0x000F8774 File Offset: 0x000F6974
	private void FindLocationAndBones(out Transform bone)
	{
		bone = null;
		if (this._location == EffectPrefabModel.eLocation.SourceBone && base.Context.Source != null && this._boneName != null)
		{
			Controller component = base.Context.Source.GetComponent<Controller>();
			if (component != null && component.SkinnedRigPrefab != null)
			{
				Transform inRoot = component.SkinnedRigPrefab.transform ?? base.Context.Source.transform;
				bone = GameUtils.SearchHierarchyForBone(inRoot, this._boneName, true, false);
			}
		}
		else if (this._location == EffectPrefabModel.eLocation.TargetBone && base.Context.Target != null && this._boneName != null)
		{
			Controller component2 = base.Context.Target.GetComponent<Controller>();
			if (component2 != null && component2.SkinnedRigPrefab != null)
			{
				Transform inRoot2 = component2.SkinnedRigPrefab.transform ?? base.Context.Target.transform;
				bone = GameUtils.SearchHierarchyForBone(inRoot2, this._boneName, true, false);
			}
		}
		this._sourceBone = bone;
	}

	// Token: 0x06002A3D RID: 10813 RVA: 0x000F88B0 File Offset: 0x000F6AB0
	private void CreatePrefab(Vector3 pos, Quaternion rot, Transform bone)
	{
		try
		{
			if (!this._boneRequired || string.IsNullOrEmpty(this._boneName) || !(bone == null))
			{
				if (this._replicated)
				{
					this._instance = (GameObject)Manager.Instantiate(this._prefab, pos, rot, string.Empty);
				}
				else
				{
					this._instance = (GameObject)ObjectManager.instance.GetNext(this._prefab, pos, rot, string.Empty);
				}
				if (this._instance != null)
				{
					FXPoolable fxpoolable = this._instance.GetComponent<FXPoolable>();
					if (fxpoolable == null)
					{
						fxpoolable = this._instance.AddComponent<FXPoolable>();
					}
					fxpoolable.ToggleLowerQuality(!base.Context.IsCasterImportant());
					fxpoolable.ToggleAllSystems();
				}
				else
				{
					Debug.LogError("CREATE PREFAB CREATED NULL OBJECT FROM PREFAB: " + this._prefab);
				}
			}
		}
		catch (NullReferenceException ex)
		{
			Debug.LogError("Oops! You probably forgot to put a Generic Pool Logic or FXPoolable on this prefab: " + this._prefab.name);
			throw ex;
		}
	}

	// Token: 0x06002A3E RID: 10814 RVA: 0x000F89E4 File Offset: 0x000F6BE4
	private void ApplyAttachment()
	{
		if (this._attachment == EffectPrefabModel.eAttachment.Source && base.Context.Source != null)
		{
			if (this._location == EffectPrefabModel.eLocation.SourceBone || this._location == EffectPrefabModel.eLocation.TargetBone)
			{
				Transform transform = base.Context.Source.transform;
				if (base.Context.Source.GetComponent<Controller>() != null && base.Context.Source.GetComponent<Controller>().SkinnedRigPrefab != null && base.Context.Source.GetComponent<Controller>().SkinnedRigPrefab.transform != null)
				{
					transform = base.Context.Source.GetComponent<Controller>().SkinnedRigPrefab.transform;
				}
				Transform transform2 = GameUtils.SearchHierarchyForBone(transform, this._boneName, true, false);
				if (transform2 != null)
				{
					this._parentTransform = transform2;
				}
			}
			else if (base.Context.Source != null)
			{
				this._parentTransform = base.Context.Source.transform;
			}
			else
			{
				Debug.LogError("Cannot attach prefab to null source");
			}
		}
		if (this._attachment == EffectPrefabModel.eAttachment.Target)
		{
			if (base.Context.Target != null)
			{
				if (this._location == EffectPrefabModel.eLocation.SourceBone || this._location == EffectPrefabModel.eLocation.TargetBone)
				{
					Transform transform3 = base.Context.Target.transform;
					if (base.Context.Target.GetComponent<Controller>() != null && base.Context.Target.GetComponent<Controller>().SkinnedRigPrefab != null && base.Context.Target.GetComponent<Controller>().SkinnedRigPrefab.transform != null)
					{
						transform3 = base.Context.Target.GetComponent<Controller>().SkinnedRigPrefab.transform;
					}
					Transform transform4 = GameUtils.SearchHierarchyForBone(transform3, this._boneName, true, false);
					if (transform4 != null)
					{
						this._parentTransform = transform4;
					}
				}
				else if (base.Context.Target != null)
				{
					this._parentTransform = base.Context.Target.transform;
				}
			}
			else
			{
				Debug.LogError("Cannot attach prefab to null target");
			}
		}
		if (this._parentTransform != null && !this._updateEveryFrame)
		{
			this._instance.transform.parent = this._parentTransform;
			if (this._clearTransformAfterAttaching)
			{
				this._instance.transform.localPosition = Vector3.zero;
				this._instance.transform.localRotation = Quaternion.identity;
				this._instance.transform.localScale = Vector3.one;
			}
		}
	}

	// Token: 0x06002A3F RID: 10815 RVA: 0x000F8CC0 File Offset: 0x000F6EC0
	private void ApplyOffset()
	{
		Vector3 b = this._offset;
		if (this._offsetType == EffectPrefabModel.eOffsetType.Relative)
		{
			b = this._instance.transform.TransformDirection(this._offset);
		}
		if (!base.Context.IsRefAlive)
		{
			DebugSystem.LogError("The context on this prefab has already been reset!");
		}
		if (base.Context.Source == null)
		{
			DebugSystem.LogError("Context source is null on this prefab!");
		}
		this._instance.transform.position += b;
	}

	// Token: 0x06002A40 RID: 10816 RVA: 0x000F8D50 File Offset: 0x000F6F50
	private void ApplyModifier()
	{
		if (this._effectModifier != null)
		{
			EffectContext effectContext = EffectContext.Create();
			if (base.Context.Source == null)
			{
				DebugSystem.LogError("Context source is null on this prefab after creating a new context!");
			}
			else
			{
				effectContext.Initialize(base.Context.Source, this._instance, base.Context.Ability);
				effectContext.LinkContextValues(base.Context);
				this._effectModifier.CreateAndCast(base.Owner, this._instance, effectContext);
			}
		}
	}

	// Token: 0x06002A41 RID: 10817 RVA: 0x000F8DE0 File Offset: 0x000F6FE0
	protected override void UpdateEffect()
	{
		if (this._instance == null)
		{
			return;
		}
		if (this._updateEveryFrame)
		{
			Vector3 b = default(Vector3);
			Quaternion quaternion = default(Quaternion);
			this.GetSourcePosition(out b, out quaternion);
			switch (this._orientation)
			{
			case EffectPrefabModel.eOrientation.Casting:
				this._instance.transform.rotation = Quaternion.LookRotation(base.Context.TargetPosition - base.Context.SourcePosition);
				break;
			case EffectPrefabModel.eOrientation.Source:
				if (base.Context.Source != null)
				{
					this._instance.transform.rotation = base.Context.Source.transform.rotation;
				}
				else
				{
					DebugSystem.LogWarning("Context Source is null for an effect prefab that is oriented towards source.");
					DebugSystem.LogWarning("Context ref is alive: " + base.Context.IsRefAlive);
				}
				break;
			case EffectPrefabModel.eOrientation.Target:
				if (base.Context.Target != null)
				{
					this._instance.transform.rotation = base.Context.Target.transform.rotation;
				}
				break;
			case EffectPrefabModel.eOrientation.BeamCasting:
				if (base.Context.Source == null)
				{
					DebugSystem.LogWarning("Context Source is null for an effect prefab that is using beam orientation.");
					DebugSystem.LogWarning("Context ref is alive: " + base.Context.IsRefAlive);
				}
				else
				{
					Vector3 eulerAngles = base.Context.Source.transform.rotation.eulerAngles;
					eulerAngles.x = Quaternion.LookRotation(base.Context.TargetPosition - b).eulerAngles.x;
					this._instance.transform.rotation = Quaternion.Euler(eulerAngles);
				}
				break;
			case EffectPrefabModel.eOrientation.AimDirection:
			{
				Vector3 forward = (base.Context.Ability != null) ? base.Context.Ability.AimDirection : (base.Context.TargetPosition - base.Context.SourcePosition);
				this._instance.transform.rotation = Quaternion.LookRotation(forward);
				break;
			}
			}
			if (this._parentTransform != null)
			{
				this._instance.transform.position = this._parentTransform.position;
				this.ApplyOffset();
			}
		}
		if (!this._hasDisabledEmission && this._emissionGracePeriod > 0f && base.Duration > 0f && base.RunningTime > base.Duration - this._emissionGracePeriod)
		{
			this.DisableEmission();
		}
	}

	// Token: 0x06002A42 RID: 10818 RVA: 0x000F90BC File Offset: 0x000F72BC
	protected override void Stop()
	{
		if (this._instance != null)
		{
			ObjectManager.instance.DestroyManagedObject(this._instance, 0f, false);
		}
		base.Stop();
	}

	// Token: 0x06002A43 RID: 10819 RVA: 0x000F90EC File Offset: 0x000F72EC
	public override void Remove()
	{
		if (this._emissionGracePeriod == 0f || this._instance == null)
		{
			base.Remove();
		}
		else
		{
			this.DisableEmission();
			base.Duration = base.RunningTime + this._emissionGracePeriod;
		}
	}

	// Token: 0x06002A44 RID: 10820 RVA: 0x000F9140 File Offset: 0x000F7340
	private void DisableEmission()
	{
		if (this._instance != null)
		{
			FXPoolable component = this._instance.GetComponent<FXPoolable>();
			if (component != null)
			{
				component.WrapUpEffect(this._emissionGracePeriod * 0.8f);
			}
			ParticleSystem[] componentsInChildren = this._instance.GetComponentsInChildren<ParticleSystem>();
			int num = componentsInChildren.Length;
			for (int i = 0; i < num; i++)
			{
				componentsInChildren[i].Stop();
			}
		}
		this._hasDisabledEmission = true;
	}

	// Token: 0x06002A45 RID: 10821 RVA: 0x000F91BC File Offset: 0x000F73BC
	private void GetSourcePosition(out Vector3 pos, out Quaternion rot)
	{
		pos = default(Vector3);
		rot = default(Quaternion);
		if (this._sourceBone == null)
		{
			switch (this._location)
			{
			case EffectPrefabModel.eLocation.SourceFeet:
				if (base.Context.Source != null)
				{
					pos = base.Context.Source.transform.position;
				}
				else
				{
					pos = base.Context.SourcePosition;
				}
				break;
			case EffectPrefabModel.eLocation.SourceCenter:
				if (base.Context.Source != null)
				{
					pos = base.Context.SourceCollider.bounds.center;
				}
				else
				{
					pos = base.Context.SourcePosition;
				}
				break;
			case EffectPrefabModel.eLocation.TargetFeet:
				if (base.Context.Target != null)
				{
					pos = base.Context.Target.transform.position;
				}
				else
				{
					pos = base.Context.TargetPosition;
				}
				break;
			case EffectPrefabModel.eLocation.TargetCenter:
				if (base.Context.Target != null)
				{
					pos = base.Context.TargetCollider.bounds.center;
				}
				else
				{
					pos = base.Context.TargetPosition;
				}
				break;
			case EffectPrefabModel.eLocation.SourceHead:
				if (base.Context.Source != null)
				{
					pos = base.Context.SourceCollider.bounds.center;
					float y = base.Context.SourceCollider.bounds.extents.y;
					pos += y * Vector3.up;
				}
				else
				{
					pos = base.Context.SourcePosition;
				}
				break;
			case EffectPrefabModel.eLocation.TargetHead:
				if (base.Context.Target != null)
				{
					pos = base.Context.TargetCollider.bounds.center;
					float y2 = base.Context.TargetCollider.bounds.extents.y;
					pos += y2 * Vector3.up;
				}
				else
				{
					pos = base.Context.TargetPosition;
				}
				break;
			}
		}
		else
		{
			pos = this._sourceBone.position;
			rot = this._sourceBone.rotation;
		}
		if (this._forceFixedOrientation)
		{
			rot = default(Quaternion);
		}
	}

	// Token: 0x04003386 RID: 13190
	private GameObject _prefab;

	// Token: 0x04003387 RID: 13191
	private bool _replicated;

	// Token: 0x04003388 RID: 13192
	private bool _casterOnly;

	// Token: 0x04003389 RID: 13193
	private GameObject _instance;

	// Token: 0x0400338A RID: 13194
	private EffectPrefabModel.eLocation _location;

	// Token: 0x0400338B RID: 13195
	private EffectPrefabModel.eAttachment _attachment;

	// Token: 0x0400338C RID: 13196
	private EffectPrefabModel.eOrientation _orientation;

	// Token: 0x0400338D RID: 13197
	private EffectPrefabModel.eOffsetType _offsetType;

	// Token: 0x0400338E RID: 13198
	private Vector3 _offset;

	// Token: 0x0400338F RID: 13199
	private bool _invertOrientation;

	// Token: 0x04003390 RID: 13200
	private bool _forceFixedOrientation;

	// Token: 0x04003391 RID: 13201
	private bool _updateEveryFrame;

	// Token: 0x04003392 RID: 13202
	private bool _clearTransformAfterAttaching;

	// Token: 0x04003393 RID: 13203
	private string _boneName;

	// Token: 0x04003394 RID: 13204
	private bool _boneRequired;

	// Token: 0x04003395 RID: 13205
	private EffectModel _effectModifier;

	// Token: 0x04003396 RID: 13206
	private Transform _sourceBone;

	// Token: 0x04003397 RID: 13207
	private Transform _parentTransform;

	// Token: 0x04003398 RID: 13208
	private float _emissionGracePeriod;

	// Token: 0x04003399 RID: 13209
	private bool _hasDisabledEmission;
}
