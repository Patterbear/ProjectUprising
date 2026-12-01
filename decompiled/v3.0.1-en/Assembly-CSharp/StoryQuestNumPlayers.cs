using System;
using UnityEngine;

// Token: 0x02000AA0 RID: 2720
public class StoryQuestNumPlayers : MonoBehaviour
{
	// Token: 0x060053A3 RID: 21411 RVA: 0x001AF958 File Offset: 0x001ADB58
	public void SetNumPlayers(int numPlayers)
	{
		if (numPlayers == 1)
		{
			this.singleplayerIcon.gameObject.SetActive(true);
			this.multiplayerIcon.gameObject.SetActive(false);
			if (this.longVersion)
			{
				this.playersLabel.text = "ID_UI_SingleplayerMission";
			}
			else
			{
				this.playersLabel.SetLiteralText("1");
			}
		}
		else if (numPlayers > 1)
		{
			this.multiplayerIcon.gameObject.SetActive(true);
			this.singleplayerIcon.gameObject.SetActive(false);
			if (this.longVersion)
			{
				this.playersLabel.SetFormattedText("ID_UI_MultiplayerMission", new object[]
				{
					"1-" + numPlayers
				});
			}
			else
			{
				this.playersLabel.SetLiteralText("1-" + numPlayers);
			}
		}
		else
		{
			this.singleplayerIcon.gameObject.SetActive(false);
			this.multiplayerIcon.gameObject.SetActive(false);
			this.playersLabel.SetLiteralText(string.Empty);
		}
		UIFusionWidgetContainer component = base.GetComponent<UIFusionWidgetContainer>();
		if (component != null)
		{
			component.Center();
		}
	}

	// Token: 0x04005837 RID: 22583
	public GameObject singleplayerIcon;

	// Token: 0x04005838 RID: 22584
	public GameObject multiplayerIcon;

	// Token: 0x04005839 RID: 22585
	public UILabel playersLabel;

	// Token: 0x0400583A RID: 22586
	public bool longVersion;
}
