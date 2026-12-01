using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020008E4 RID: 2276
[Serializable]
public class SpiritXPCurveModel : BaseDataModel
{
	// Token: 0x06004400 RID: 17408 RVA: 0x00163EA4 File Offset: 0x001620A4
	public int LevelForXP(long xp)
	{
		for (int i = this.values.Count - 1; i >= 0; i--)
		{
			if (this.values[i] <= xp)
			{
				return i + 1;
			}
		}
		return 1;
	}

	// Token: 0x06004401 RID: 17409 RVA: 0x00163EE8 File Offset: 0x001620E8
	public long XPForLevel(int level)
	{
		level = Mathf.Clamp(level, 1, this.values.Count);
		return this.values[level - 1];
	}

	// Token: 0x06004402 RID: 17410 RVA: 0x00163F18 File Offset: 0x00162118
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x06004403 RID: 17411 RVA: 0x00163F20 File Offset: 0x00162120
	public override void SetId(int id)
	{
		if (this.id != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = id;
	}

	// Token: 0x06004404 RID: 17412 RVA: 0x00163F3C File Offset: 0x0016213C
	public override string GetName()
	{
		return this.internalName;
	}

	// Token: 0x06004405 RID: 17413 RVA: 0x00163F44 File Offset: 0x00162144
	public override void SetName(string newName)
	{
		if (this.internalName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.internalName = newName;
	}

	// Token: 0x04004A22 RID: 18978
	[ServerData]
	public List<long> values;

	// Token: 0x04004A23 RID: 18979
	public string internalName = "New XP Curve";

	// Token: 0x04004A24 RID: 18980
	public int id;
}
