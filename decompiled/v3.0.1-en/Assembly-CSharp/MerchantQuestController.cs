using System;
using EB.Sparx;

// Token: 0x0200077E RID: 1918
public class MerchantQuestController : FusionScreenUI
{
	// Token: 0x17000788 RID: 1928
	// (get) Token: 0x06003824 RID: 14372 RVA: 0x0013CF94 File Offset: 0x0013B194
	// (set) Token: 0x06003825 RID: 14373 RVA: 0x0013CF9C File Offset: 0x0013B19C
	public QuestLine Quest { get; private set; }

	// Token: 0x06003826 RID: 14374 RVA: 0x0013CFA8 File Offset: 0x0013B1A8
	public void Setup(QuestLine quest)
	{
		this.Quest = quest;
		this.title.LiteralText = quest.DisplayName;
		this.body.LiteralText = StoryPrereqs.GetNextDisplayableTaskFromQuestLine(quest).Briefing;
		string textureIconForQuest = UIConstants.GetTextureIconForQuest(quest);
		if (!string.IsNullOrEmpty(textureIconForQuest))
		{
			this.icon.gameObject.SetActive(true);
			this.icon.LoadMainTexture(textureIconForQuest);
		}
		else
		{
			this.icon.gameObject.SetActive(false);
		}
	}

	// Token: 0x0400411D RID: 16669
	public UILabel title;

	// Token: 0x0400411E RID: 16670
	public UILabel body;

	// Token: 0x0400411F RID: 16671
	public UITextureAsync icon;
}
