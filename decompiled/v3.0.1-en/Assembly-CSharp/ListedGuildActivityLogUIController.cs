using System;
using EB.Sparx;

// Token: 0x020009B5 RID: 2485
public class ListedGuildActivityLogUIController : ListedGuildPaginatedElement
{
	// Token: 0x06004B6C RID: 19308 RVA: 0x00184CBC File Offset: 0x00182EBC
	public override void SetData(object genericData)
	{
		GuildActivityData guildActivityData = (GuildActivityData)genericData;
		this.logLabel.LiteralText = guildActivityData.ToLocalizedString();
		if (this.timestampLabel != null)
		{
			this.timestampLabel.LiteralText = GuildUIController.GetTimeAgoString(guildActivityData.Timestamp);
		}
	}

	// Token: 0x0400504C RID: 20556
	public UILabel logLabel;

	// Token: 0x0400504D RID: 20557
	public UILabel timestampLabel;
}
