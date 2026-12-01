using System;

// Token: 0x0200038D RID: 909
public class ConditionalConversationCatalog : ModelCatalog<ConditionalConversationModel>
{
	// Token: 0x17000487 RID: 1159
	// (get) Token: 0x06002015 RID: 8213 RVA: 0x000CE45C File Offset: 0x000CC65C
	public static ConditionalConversationCatalog Instance
	{
		get
		{
			if (ConditionalConversationCatalog.sInstance == null)
			{
				ConditionalConversationCatalog.sInstance = new ConditionalConversationCatalog();
			}
			return ConditionalConversationCatalog.sInstance;
		}
	}

	// Token: 0x06002016 RID: 8214 RVA: 0x000CE478 File Offset: 0x000CC678
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "ConditionalConversations";
	}

	// Token: 0x04001880 RID: 6272
	private static ConditionalConversationCatalog sInstance;
}
