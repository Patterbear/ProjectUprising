using System;
using UnityEngine;

// Token: 0x0200050F RID: 1295
public class EffectShurikenModifier : Effect
{
	// Token: 0x06002A9F RID: 10911 RVA: 0x000FB848 File Offset: 0x000F9A48
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
		EffectShurikenModifierModel effectShurikenModifierModel = model as EffectShurikenModifierModel;
		this._startSize = effectShurikenModifierModel.startSize.CreateValue(owner, context, this);
		this._length = effectShurikenModifierModel.length.CreateValue(owner, context, this);
		this._scale = effectShurikenModifierModel.scale.CreateValue(owner, context, this);
		this._targetTransform = effectShurikenModifierModel.targetTransform;
		this._updateEveryFrame = effectShurikenModifierModel.updateEveryFrame;
	}

	// Token: 0x06002AA0 RID: 10912 RVA: 0x000FB8BC File Offset: 0x000F9ABC
	protected override void Reset()
	{
		base.Reset();
		this._particleSystem = null;
		this._particleRenderer = null;
		this._startSize = null;
		this._length = null;
		this._targetTransform = null;
		this._updateEveryFrame = false;
		this._originalStartSize = 0f;
		this._originalLengthScale = 0f;
		this._originalScale = Vector3.zero;
		this._modifiedScale = false;
	}

	// Token: 0x06002AA1 RID: 10913 RVA: 0x000FB924 File Offset: 0x000F9B24
	public override void Start()
	{
		Transform transform = GameUtils.SearchHierarchyForBone(base.Target.transform, this._targetTransform, false, false);
		if (transform != null)
		{
			this._particleSystem = transform.GetComponent<ParticleSystem>();
			this._particleRenderer = transform.GetComponent<ParticleSystemRenderer>();
		}
		else
		{
			string text = this.GetPossibleTargets(base.Target.transform, string.Empty);
			text = text.Substring(0, text.Length - 2);
			DebugSystem.Log(string.Format("Shuriken modifier could not find {0}! Did you mean: {1}?", this._targetTransform, text), "EffectShurikenModifier", LogType.Error);
		}
		this.Apply();
	}

	// Token: 0x06002AA2 RID: 10914 RVA: 0x000FB9BC File Offset: 0x000F9BBC
	protected override void Stop()
	{
		this.Revert();
	}

	// Token: 0x06002AA3 RID: 10915 RVA: 0x000FB9C4 File Offset: 0x000F9BC4
	protected override void UpdateEffect()
	{
		if (this._updateEveryFrame)
		{
			this.Apply();
		}
	}

	// Token: 0x06002AA4 RID: 10916 RVA: 0x000FB9D8 File Offset: 0x000F9BD8
	public void Revert()
	{
		if (this._startSize != null && this._particleSystem != null)
		{
			this._particleSystem.startSize = this._originalStartSize;
			this._particleRenderer.lengthScale = this._originalLengthScale;
			if (this._modifiedScale)
			{
				this._particleSystem.transform.localScale = this._originalScale;
			}
		}
	}

	// Token: 0x06002AA5 RID: 10917 RVA: 0x000FBA44 File Offset: 0x000F9C44
	private void Apply()
	{
		if (this._particleSystem == null)
		{
			return;
		}
		this._originalScale = this._particleSystem.transform.localScale;
		float value = this._scale.Value;
		if (value > 0f)
		{
			this._particleSystem.transform.localScale *= value;
			this._modifiedScale = true;
		}
		this._originalStartSize = this._particleSystem.startSize;
		float value2 = this._startSize.Value;
		if (value2 > 0f)
		{
			this._particleSystem.startSize = value2;
		}
		this._originalLengthScale = this._particleRenderer.lengthScale;
		if (this._length.Value > 0f)
		{
			this._particleRenderer.lengthScale = this._length.Value / this._particleSystem.startSize;
		}
	}

	// Token: 0x06002AA6 RID: 10918 RVA: 0x000FBB30 File Offset: 0x000F9D30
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

	// Token: 0x040033D7 RID: 13271
	private ParticleSystem _particleSystem;

	// Token: 0x040033D8 RID: 13272
	private ParticleSystemRenderer _particleRenderer;

	// Token: 0x040033D9 RID: 13273
	private IReferencedValue<float> _startSize;

	// Token: 0x040033DA RID: 13274
	private IReferencedValue<float> _length;

	// Token: 0x040033DB RID: 13275
	private IReferencedValue<float> _scale;

	// Token: 0x040033DC RID: 13276
	private string _targetTransform;

	// Token: 0x040033DD RID: 13277
	private bool _updateEveryFrame;

	// Token: 0x040033DE RID: 13278
	private float _originalStartSize;

	// Token: 0x040033DF RID: 13279
	private float _originalLengthScale;

	// Token: 0x040033E0 RID: 13280
	private Vector3 _originalScale = Vector3.zero;

	// Token: 0x040033E1 RID: 13281
	private bool _modifiedScale;
}
