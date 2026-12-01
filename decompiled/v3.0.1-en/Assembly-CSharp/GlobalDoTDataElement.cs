using System;
using System.Collections.Generic;

// Token: 0x020008F8 RID: 2296
[Serializable]
public class GlobalDoTDataElement
{
	// Token: 0x17000B43 RID: 2883
	// (get) Token: 0x060044ED RID: 17645 RVA: 0x00166A94 File Offset: 0x00164C94
	public List<EffectModel> StackEffects
	{
		get
		{
			return this._stackEffects;
		}
	}

	// Token: 0x060044EE RID: 17646 RVA: 0x00166A9C File Offset: 0x00164C9C
	public void BuildStackEffects()
	{
		if (this.vfxModel == null)
		{
			return;
		}
		this._stackEffects = new List<EffectModel>();
		this._stackEffects.Add(this.vfxModel);
	}

	// Token: 0x04004A81 RID: 19073
	public EffectDoT.eType type;

	// Token: 0x04004A82 RID: 19074
	public EffectModel vfxModel;

	// Token: 0x04004A83 RID: 19075
	public float interval;

	// Token: 0x04004A84 RID: 19076
	public LinkedEffectValueModel hpAmount;

	// Token: 0x04004A85 RID: 19077
	public eDamageType elementalType;

	// Token: 0x04004A86 RID: 19078
	public bool isExpanded = true;

	// Token: 0x04004A87 RID: 19079
	private List<EffectModel> _stackEffects;
}
