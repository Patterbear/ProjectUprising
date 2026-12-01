using System;

// Token: 0x02000390 RID: 912
public class ConversationCatalog : ModelCatalog<ConversationModel>
{
	// Token: 0x1700048A RID: 1162
	// (get) Token: 0x06002032 RID: 8242 RVA: 0x000CE98C File Offset: 0x000CCB8C
	public static ConversationCatalog Instance
	{
		get
		{
			if (ConversationCatalog.sInstance == null)
			{
				ConversationCatalog.sInstance = new ConversationCatalog();
			}
			return ConversationCatalog.sInstance;
		}
	}

	// Token: 0x06002033 RID: 8243 RVA: 0x000CE9A8 File Offset: 0x000CCBA8
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "Conversations";
	}

	// Token: 0x04001888 RID: 6280
	private static ConversationCatalog sInstance;
}
