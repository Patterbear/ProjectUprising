using System;
using System.Collections.Generic;

// Token: 0x0200091C RID: 2332
[Serializable]
public class FTETutorialModel : BaseDataModel
{
	// Token: 0x17000BB6 RID: 2998
	// (get) Token: 0x06004643 RID: 17987 RVA: 0x00169BB0 File Offset: 0x00167DB0
	public bool CanShow
	{
		get
		{
			CharacterRecord currentRecord = GameUtils.GetCurrentRecord();
			return currentRecord != null && (FlagsCatalog.Instance.GetModel(this.flagSetOnCompletion) == null || !currentRecord.FlagsRecord.FlagCheck(this.flagSetOnCompletion)) && (this.showConditions.conditionSets.Count == 0 || this.showConditions.EvaluateConditions());
		}
	}

	// Token: 0x17000BB7 RID: 2999
	// (get) Token: 0x06004644 RID: 17988 RVA: 0x00169C20 File Offset: 0x00167E20
	public bool CanBypass
	{
		get
		{
			return this.bypassConditions.EvaluateConditions();
		}
	}

	// Token: 0x06004645 RID: 17989 RVA: 0x00169C30 File Offset: 0x00167E30
	public override string GetName()
	{
		return base.name;
	}

	// Token: 0x06004646 RID: 17990 RVA: 0x00169C38 File Offset: 0x00167E38
	public override void SetName(string newName)
	{
		base.name = newName;
	}

	// Token: 0x06004647 RID: 17991 RVA: 0x00169C44 File Offset: 0x00167E44
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x06004648 RID: 17992 RVA: 0x00169C4C File Offset: 0x00167E4C
	public override void SetId(int id)
	{
		this.id = id;
	}

	// Token: 0x04004BB4 RID: 19380
	public int id;

	// Token: 0x04004BB5 RID: 19381
	public ConditionMultiSets showConditions = new ConditionMultiSets();

	// Token: 0x04004BB6 RID: 19382
	public ConditionMultiSets bypassConditions = new ConditionMultiSets();

	// Token: 0x04004BB7 RID: 19383
	public List<FTETutorialStep> steps = new List<FTETutorialStep>();

	// Token: 0x04004BB8 RID: 19384
	public int flagSetOnCompletion;
}
