using System;

// Token: 0x02000710 RID: 1808
[Serializable]
public class LODProfileModel : BaseDataModel
{
	// Token: 0x06003580 RID: 13696 RVA: 0x0012D5DC File Offset: 0x0012B7DC
	public override string GetName()
	{
		return this.internalName;
	}

	// Token: 0x06003581 RID: 13697 RVA: 0x0012D5E4 File Offset: 0x0012B7E4
	public override void SetName(string newName)
	{
		if (this.internalName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.internalName = newName;
	}

	// Token: 0x06003582 RID: 13698 RVA: 0x0012D604 File Offset: 0x0012B804
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x06003583 RID: 13699 RVA: 0x0012D60C File Offset: 0x0012B80C
	public override void SetId(int id)
	{
		if (this.id != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = id;
	}

	// Token: 0x04003D91 RID: 15761
	public int id;

	// Token: 0x04003D92 RID: 15762
	[Parameter("Internal Name", "")]
	public string internalName = "New LOD Profile";

	// Token: 0x04003D93 RID: 15763
	[Parameter("Server LOD Level", "")]
	public int serverLod;

	// Token: 0x04003D94 RID: 15764
	[Parameter("Shader LOD", "")]
	public int shaderLOD;

	// Token: 0x04003D95 RID: 15765
	[Parameter("Real Time Shadows", "")]
	public bool enableRealtimeShadows;
}
