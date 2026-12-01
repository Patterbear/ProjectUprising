using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020008F5 RID: 2293
[Serializable]
public class GlobalBuffDataElement
{
	// Token: 0x17000B40 RID: 2880
	// (get) Token: 0x060044E5 RID: 17637 RVA: 0x001669D8 File Offset: 0x00164BD8
	[Parameter("Prefab", "")]
	public GameObject Prefab
	{
		get
		{
			if (this._buffIcon == null)
			{
				return null;
			}
			return this._buffIcon.Value as GameObject;
		}
	}

	// Token: 0x17000B41 RID: 2881
	// (get) Token: 0x060044E6 RID: 17638 RVA: 0x001669F8 File Offset: 0x00164BF8
	public List<BuffStatInfo> BuffStatInfos
	{
		get
		{
			return this._buffStatInfos;
		}
	}

	// Token: 0x060044E7 RID: 17639 RVA: 0x00166A00 File Offset: 0x00164C00
	public void InitializeBuffStatInfos()
	{
		if (this._buffStatInfos == null)
		{
			this._buffStatInfos = new List<BuffStatInfo>();
		}
	}

	// Token: 0x17000B42 RID: 2882
	// (get) Token: 0x060044E8 RID: 17640 RVA: 0x00166A18 File Offset: 0x00164C18
	public List<EffectModel> BuffStackEffects
	{
		get
		{
			return this._buffStackEffects;
		}
	}

	// Token: 0x060044E9 RID: 17641 RVA: 0x00166A20 File Offset: 0x00164C20
	public void BuildStackEffects()
	{
		if (this.vfxModel == null)
		{
			return;
		}
		this._buffStackEffects = new List<EffectModel>();
		this._buffStackEffects.Add(this.vfxModel);
	}

	// Token: 0x04004A75 RID: 19061
	public EffectBuff.eEditorBuffType type;

	// Token: 0x04004A76 RID: 19062
	public EffectModel vfxModel;

	// Token: 0x04004A77 RID: 19063
	[SerializeField]
	public ResourcesReference _buffIcon;

	// Token: 0x04004A78 RID: 19064
	[SerializeField]
	private List<BuffStatInfo> _buffStatInfos = new List<BuffStatInfo>();

	// Token: 0x04004A79 RID: 19065
	public bool isExpanded = true;

	// Token: 0x04004A7A RID: 19066
	private List<EffectModel> _buffStackEffects;
}
