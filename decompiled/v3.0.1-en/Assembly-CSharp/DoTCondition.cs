using System;
using UnityEngine;

// Token: 0x020008F1 RID: 2289
public class DoTCondition
{
	// Token: 0x060044CC RID: 17612 RVA: 0x00166648 File Offset: 0x00164848
	public DoTCondition(Transform parent, EffectDoT.eType type, CharacterComponent characterComponent)
	{
		this._characterComponent = characterComponent;
		this._parent = parent;
		this._type = type;
		this._currentStacks = 0;
	}

	// Token: 0x060044CD RID: 17613 RVA: 0x00166678 File Offset: 0x00164878
	public void SuppressDoT()
	{
		if (this._isSuppresssed)
		{
			return;
		}
		this._suppressedStacks = this._currentStacks;
		this._isSuppresssed = true;
		this.SetStacks(0);
	}

	// Token: 0x060044CE RID: 17614 RVA: 0x001666AC File Offset: 0x001648AC
	public void StopSuppression()
	{
		this._isSuppresssed = false;
		this.SetStacks(this._suppressedStacks);
	}

	// Token: 0x060044CF RID: 17615 RVA: 0x001666C4 File Offset: 0x001648C4
	public void SetStacks(int stacks)
	{
		if (this._isSuppresssed)
		{
			this._suppressedStacks = stacks;
			return;
		}
		if (this._currentStacks != stacks)
		{
			if (this._vfxEffect != null)
			{
				this._vfxEffect.Remove();
				this._vfxEffect = null;
			}
			EffectModel vfxmodelForDoT = GlobalBuffData.Instance.GetVFXModelForDoT(this._type, stacks);
			if (vfxmodelForDoT != null)
			{
				GameObject gameObject = this._parent.gameObject;
				EffectContext effectContext = EffectContext.Create();
				effectContext.Initialize(gameObject, gameObject, null);
				effectContext["CharacterRadius"] = new float?(this._characterComponent.Model.CharacterRadiusNormalized);
				this._vfxEffect = vfxmodelForDoT.CreateAndCast(gameObject, gameObject, effectContext);
			}
			this._currentStacks = stacks;
		}
	}

	// Token: 0x04004A69 RID: 19049
	private Transform _parent;

	// Token: 0x04004A6A RID: 19050
	private EffectDoT.eType _type;

	// Token: 0x04004A6B RID: 19051
	private int _currentStacks;

	// Token: 0x04004A6C RID: 19052
	private Effect _vfxEffect;

	// Token: 0x04004A6D RID: 19053
	private bool _isSuppresssed;

	// Token: 0x04004A6E RID: 19054
	private int _suppressedStacks;

	// Token: 0x04004A6F RID: 19055
	private CharacterComponent _characterComponent;
}
