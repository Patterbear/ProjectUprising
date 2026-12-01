using System;
using System.Collections.Generic;

// Token: 0x02000559 RID: 1369
[Serializable]
public class TutorialModel : BaseDataModel
{
	// Token: 0x06002B89 RID: 11145 RVA: 0x000FEB00 File Offset: 0x000FCD00
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x06002B8A RID: 11146 RVA: 0x000FEB08 File Offset: 0x000FCD08
	public override void SetId(int id)
	{
		if (this.id != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = id;
	}

	// Token: 0x06002B8B RID: 11147 RVA: 0x000FEB24 File Offset: 0x000FCD24
	public override string GetName()
	{
		return this.internalName;
	}

	// Token: 0x06002B8C RID: 11148 RVA: 0x000FEB2C File Offset: 0x000FCD2C
	public override void SetName(string newName)
	{
		if (this.internalName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.internalName = newName;
	}

	// Token: 0x04003502 RID: 13570
	public string internalName = "Tutorial";

	// Token: 0x04003503 RID: 13571
	public int id;

	// Token: 0x04003504 RID: 13572
	[Parameter("Tutorial Entry", "")]
	public List<TutorialEntry> tutorialEntry;

	// Token: 0x04003505 RID: 13573
	[Parameter("Tutorial Ref", "")]
	public ResourcesReference TutorialRef;
}
