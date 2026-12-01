using System;
using UnityEngine;

// Token: 0x02000508 RID: 1288
public class EffectRaycastRangeLimiter : Effect
{
	// Token: 0x06002A66 RID: 10854 RVA: 0x000FA998 File Offset: 0x000F8B98
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
		EffectRaycastRangeLimiterModel effectRaycastRangeLimiterModel = model as EffectRaycastRangeLimiterModel;
		this._effect = effectRaycastRangeLimiterModel.effect;
		this._range = effectRaycastRangeLimiterModel.range.CreateValue(owner, context, this);
		this._endOffset = effectRaycastRangeLimiterModel.endOffset;
		this._isDirectional = effectRaycastRangeLimiterModel.isDirectional;
		this._sourceBone = effectRaycastRangeLimiterModel.sourceBone;
	}

	// Token: 0x06002A67 RID: 10855 RVA: 0x000FA9FC File Offset: 0x000F8BFC
	protected override void Reset()
	{
		base.Reset();
		this._effect = null;
		this._range = null;
		this._endOffset = 0f;
		this._sourceBone = null;
		this._isDirectional = false;
		this._boneTransform = null;
		this._beamLength = -1f;
		this._maxRange = -1f;
	}

	// Token: 0x06002A68 RID: 10856 RVA: 0x000FAA54 File Offset: 0x000F8C54
	public override void Start()
	{
		GameObject target = base.Target;
		if (target != null)
		{
			this.ApplyToTarget(target);
		}
		else
		{
			this.ApplyAtPosition(base.Context.TargetPosition);
		}
	}

	// Token: 0x06002A69 RID: 10857 RVA: 0x000FAA94 File Offset: 0x000F8C94
	protected override void ApplyToTarget(GameObject target)
	{
		base.Context["Range"] = new float?(this.GetRaycastRange());
		this._effect.CreateAndCast(base.Owner, target, base.Context);
	}

	// Token: 0x06002A6A RID: 10858 RVA: 0x000FAAD8 File Offset: 0x000F8CD8
	protected override void ApplyAtPosition(Vector3 targetPosition)
	{
		base.Context["Range"] = new float?(this.GetRaycastRange());
		this._effect.CreateAndCast(base.Owner, targetPosition, base.Context);
	}

	// Token: 0x06002A6B RID: 10859 RVA: 0x000FAB1C File Offset: 0x000F8D1C
	protected override void UpdateEffect()
	{
		base.Context["Range"] = new float?(this.GetRaycastRange());
	}

	// Token: 0x06002A6C RID: 10860 RVA: 0x000FAB3C File Offset: 0x000F8D3C
	private float GetRaycastRange()
	{
		if (this._maxRange < 0f)
		{
			this._maxRange = this._range.Value;
		}
		int layerMask = 1 << LayerMask.NameToLayer("Obstacle") | 1 << LayerMask.NameToLayer("Ground");
		Vector3 vector = base.Context.SourcePosition;
		if (!string.IsNullOrEmpty(this._sourceBone))
		{
			if (this._boneTransform == null)
			{
				this._boneTransform = GameUtils.SearchHierarchyForBone(base.Context.Source.transform, this._sourceBone, false, false);
			}
			vector = this._boneTransform.position;
		}
		Vector3 a = base.Context.TargetPosition;
		if (this._isDirectional && base.Context.Source != null)
		{
			if (this._beamLength < 0f)
			{
				this._beamLength = (a - vector).magnitude;
			}
			Vector3 forward = base.Context.Source.transform.forward;
			Vector3 normalized = (a - vector).normalized;
			a = vector + new Vector3(forward.x, normalized.y, forward.z) * this._beamLength;
		}
		Vector3 normalized2 = (a - vector).normalized;
		RaycastHit raycastHit;
		if (Physics.Linecast(vector, vector + normalized2 * this._maxRange, out raycastHit, layerMask))
		{
			float num = Vector3.Distance(vector, raycastHit.point);
			return num - this._endOffset;
		}
		return this._range.Value;
	}

	// Token: 0x040033BA RID: 13242
	private EffectModel _effect;

	// Token: 0x040033BB RID: 13243
	private IReferencedValue<float> _range;

	// Token: 0x040033BC RID: 13244
	private float _endOffset;

	// Token: 0x040033BD RID: 13245
	private string _sourceBone;

	// Token: 0x040033BE RID: 13246
	private bool _isDirectional;

	// Token: 0x040033BF RID: 13247
	private Transform _boneTransform;

	// Token: 0x040033C0 RID: 13248
	private float _beamLength = -1f;

	// Token: 0x040033C1 RID: 13249
	private float _maxRange = -1f;
}
