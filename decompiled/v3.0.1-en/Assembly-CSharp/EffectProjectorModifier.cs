using System;
using UnityEngine;

// Token: 0x02000506 RID: 1286
public class EffectProjectorModifier : Effect
{
	// Token: 0x06002A58 RID: 10840 RVA: 0x000FA570 File Offset: 0x000F8770
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
		EffectProjectorModifierModel effectProjectorModifierModel = model as EffectProjectorModifierModel;
		this._targetTransform = effectProjectorModifierModel.targetTransform;
		this._updateEveryFrame = effectProjectorModifierModel.updateEveryFrame;
		this._orthographicSize = effectProjectorModifierModel.orthographicSize.CreateValue(owner, context, this);
		this._fill = effectProjectorModifierModel.fill.CreateValue(owner, context, this);
	}

	// Token: 0x06002A59 RID: 10841 RVA: 0x000FA5D0 File Offset: 0x000F87D0
	protected override void Reset()
	{
		base.Reset();
		this._targetTransform = null;
		this._updateEveryFrame = false;
		this._projector = null;
		this._orthographicSize = null;
		this._originalOrthographicSize = 0f;
		this._fill = null;
		this._projectorMaterialInstance = null;
	}

	// Token: 0x06002A5A RID: 10842 RVA: 0x000FA610 File Offset: 0x000F8810
	public override void Start()
	{
		Transform transform = GameUtils.SearchHierarchyForBone(base.Target.transform, this._targetTransform, false, false);
		if (transform != null)
		{
			this._projector = transform.GetComponent<Projector>();
			this._originalOrthographicSize = this._projector.orthographicSize;
			if (this._projector != null)
			{
				if (!this._projector.material.name.EndsWith("-Instance"))
				{
					this._projectorMaterialInstance = new Material(this._projector.material);
					Material projectorMaterialInstance = this._projectorMaterialInstance;
					projectorMaterialInstance.name += "-Instance";
					this._projector.material = this._projectorMaterialInstance;
				}
				else
				{
					this._projectorMaterialInstance = this._projector.material;
				}
			}
		}
		else
		{
			string text = this.GetPossibleTargets(base.Target.transform, string.Empty);
			text = text.Substring(0, text.Length - 2);
			DebugSystem.Log(string.Format("Projector modifier could not find {0}! Did you mean: {1}?", this._targetTransform, text), "EffectProjectorModifier", LogType.Error);
		}
		this.Apply();
	}

	// Token: 0x06002A5B RID: 10843 RVA: 0x000FA738 File Offset: 0x000F8938
	protected override void Stop()
	{
		this.Revert();
	}

	// Token: 0x06002A5C RID: 10844 RVA: 0x000FA740 File Offset: 0x000F8940
	protected override void UpdateEffect()
	{
		if (this._updateEveryFrame)
		{
			this.Apply();
		}
	}

	// Token: 0x06002A5D RID: 10845 RVA: 0x000FA754 File Offset: 0x000F8954
	public void Revert()
	{
		if (null != this._projector)
		{
			this._projector.orthographicSize = this._originalOrthographicSize;
			this._projectorMaterialInstance = null;
		}
	}

	// Token: 0x06002A5E RID: 10846 RVA: 0x000FA780 File Offset: 0x000F8980
	private void Apply()
	{
		if (this._projector == null)
		{
			return;
		}
		if (this._orthographicSize != null)
		{
			this._projector.orthographicSize = this._orthographicSize.Value;
		}
		if (this._fill != null && this._projectorMaterialInstance.HasProperty("_RedA"))
		{
			Color color = this._projectorMaterialInstance.GetColor("_RedA");
			color.a = this._fill.Value;
			this._projectorMaterialInstance.SetColor("_RedA", color);
		}
	}

	// Token: 0x06002A5F RID: 10847 RVA: 0x000FA814 File Offset: 0x000F8A14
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

	// Token: 0x040033B3 RID: 13235
	private string _targetTransform;

	// Token: 0x040033B4 RID: 13236
	private bool _updateEveryFrame;

	// Token: 0x040033B5 RID: 13237
	private Projector _projector;

	// Token: 0x040033B6 RID: 13238
	private IReferencedValue<float> _orthographicSize;

	// Token: 0x040033B7 RID: 13239
	private float _originalOrthographicSize;

	// Token: 0x040033B8 RID: 13240
	private IReferencedValue<float> _fill;

	// Token: 0x040033B9 RID: 13241
	private Material _projectorMaterialInstance;
}
