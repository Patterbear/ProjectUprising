using System;
using UnityEngine;

// Token: 0x0200050B RID: 1291
public class EffectScaleModifier : Effect
{
	// Token: 0x06002A82 RID: 10882 RVA: 0x000FB224 File Offset: 0x000F9424
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
		EffectScaleModifierModel effectScaleModifierModel = model as EffectScaleModifierModel;
		this._scale = effectScaleModifierModel.scale.CreateValue(owner, context, this);
		this._targetTransform = effectScaleModifierModel.targetTransform;
		this._updateEveryFrame = effectScaleModifierModel.updateEveryFrame;
	}

	// Token: 0x06002A83 RID: 10883 RVA: 0x000FB270 File Offset: 0x000F9470
	protected override void Reset()
	{
		base.Reset();
		this._transform = null;
		this._scale = null;
		this._targetTransform = null;
		this._originalScale = default(Vector3);
		this._updateEveryFrame = false;
	}

	// Token: 0x06002A84 RID: 10884 RVA: 0x000FB2B0 File Offset: 0x000F94B0
	public override void Start()
	{
		if (this._targetTransform == string.Empty)
		{
			this._transform = base.Context.Target.transform;
		}
		else
		{
			Transform transform = GameUtils.SearchHierarchyForBone(base.Target.transform, this._targetTransform, false, false);
			if (transform != null)
			{
				this._transform = transform;
			}
			else
			{
				string text = this.GetPossibleTargets(base.Target.transform, string.Empty);
				text = text.Substring(0, text.Length - 2);
				DebugSystem.Log(string.Format("Scale modifier could not find {0}! Did you mean: {1}?", this._targetTransform, text), "EffectScaleModifier", LogType.Error);
			}
		}
		this.Apply();
	}

	// Token: 0x06002A85 RID: 10885 RVA: 0x000FB368 File Offset: 0x000F9568
	protected override void Stop()
	{
		this.Revert();
	}

	// Token: 0x06002A86 RID: 10886 RVA: 0x000FB370 File Offset: 0x000F9570
	protected override void UpdateEffect()
	{
		if (this._updateEveryFrame)
		{
			this.Apply();
		}
	}

	// Token: 0x06002A87 RID: 10887 RVA: 0x000FB384 File Offset: 0x000F9584
	public void Revert()
	{
		if (this._transform != null)
		{
			this._transform.localScale = this._originalScale;
		}
	}

	// Token: 0x06002A88 RID: 10888 RVA: 0x000FB3B4 File Offset: 0x000F95B4
	private void Apply()
	{
		if (this._transform == null)
		{
			return;
		}
		this._originalScale = this._transform.localScale;
		float value = this._scale.Value;
		if (value > 0f)
		{
			this._transform.localScale = new Vector3(value, value, value);
		}
	}

	// Token: 0x06002A89 RID: 10889 RVA: 0x000FB410 File Offset: 0x000F9610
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

	// Token: 0x040033CC RID: 13260
	private Transform _transform;

	// Token: 0x040033CD RID: 13261
	private IReferencedValue<float> _scale;

	// Token: 0x040033CE RID: 13262
	private string _targetTransform;

	// Token: 0x040033CF RID: 13263
	private Vector3 _originalScale;

	// Token: 0x040033D0 RID: 13264
	private bool _updateEveryFrame;
}
