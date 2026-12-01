using System;

// Token: 0x0200020F RID: 527
public class BlueprintCatalog : ModelCatalog<BlueprintModel>
{
	// Token: 0x170002A0 RID: 672
	// (get) Token: 0x06001241 RID: 4673 RVA: 0x0008BF74 File Offset: 0x0008A174
	public static BlueprintCatalog Instance
	{
		get
		{
			if (BlueprintCatalog._instance == null)
			{
				BlueprintCatalog._instance = new BlueprintCatalog();
			}
			return BlueprintCatalog._instance;
		}
	}

	// Token: 0x06001242 RID: 4674 RVA: 0x0008BF90 File Offset: 0x0008A190
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "Blueprints/";
	}

	// Token: 0x04000E29 RID: 3625
	private static BlueprintCatalog _instance;
}
