using System;

// Token: 0x020009A3 RID: 2467
public class GuildEmblemElementCatalog : ModelCatalog<GuildEmblemElementModel>
{
	// Token: 0x17000C4B RID: 3147
	// (get) Token: 0x06004AC2 RID: 19138 RVA: 0x00181848 File Offset: 0x0017FA48
	public static GuildEmblemElementCatalog Instance
	{
		get
		{
			if (GuildEmblemElementCatalog.sInstance == null)
			{
				GuildEmblemElementCatalog.sInstance = new GuildEmblemElementCatalog();
			}
			return GuildEmblemElementCatalog.sInstance;
		}
	}

	// Token: 0x06004AC3 RID: 19139 RVA: 0x00181864 File Offset: 0x0017FA64
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "GuildEmblems";
	}

	// Token: 0x04004FBD RID: 20413
	private static GuildEmblemElementCatalog sInstance;
}
