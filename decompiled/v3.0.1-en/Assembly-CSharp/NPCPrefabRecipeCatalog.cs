using System;

// Token: 0x0200025E RID: 606
public class NPCPrefabRecipeCatalog : ModelCatalog<NPCPrefabRecipeModel>
{
	// Token: 0x170002E2 RID: 738
	// (get) Token: 0x060013EB RID: 5099 RVA: 0x00093D8C File Offset: 0x00091F8C
	public static NPCPrefabRecipeCatalog Instance
	{
		get
		{
			if (NPCPrefabRecipeCatalog.sInstance == null)
			{
				NPCPrefabRecipeCatalog.sInstance = new NPCPrefabRecipeCatalog();
			}
			return NPCPrefabRecipeCatalog.sInstance;
		}
	}

	// Token: 0x060013EC RID: 5100 RVA: 0x00093DA8 File Offset: 0x00091FA8
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "NPCPrefabRecipes";
	}

	// Token: 0x0400107D RID: 4221
	private static NPCPrefabRecipeCatalog sInstance;
}
