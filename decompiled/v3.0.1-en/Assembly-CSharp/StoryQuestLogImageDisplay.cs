using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A9F RID: 2719
public class StoryQuestLogImageDisplay : MonoBehaviour
{
	// Token: 0x060053A1 RID: 21409 RVA: 0x001AF894 File Offset: 0x001ADA94
	public void SetUpPOI(OverworldPOI poi)
	{
		if (poi == null)
		{
			DebugSystem.LogError("Story manager task is missing data for 'overworldPOIDisplay'");
			return;
		}
		this.locationName.LiteralText = poi.DisplayName;
		this.locationDescription.LiteralText = poi.Description;
		if (!string.IsNullOrEmpty(poi.DungeonImage))
		{
			this.dungeonImage.enabled = true;
			this.dungeonImage.LoadMainTexture(poi.DungeonImage);
		}
		else
		{
			this.dungeonImage.enabled = false;
		}
		if (!string.IsNullOrEmpty(poi.DungeonImage2))
		{
			this.dungeonImage2.enabled = true;
			this.dungeonImage2.LoadMainTexture(poi.DungeonImage2);
		}
		else
		{
			this.dungeonImage2.enabled = false;
		}
	}

	// Token: 0x04005833 RID: 22579
	public UITextureAsync dungeonImage;

	// Token: 0x04005834 RID: 22580
	public UITextureAsync dungeonImage2;

	// Token: 0x04005835 RID: 22581
	public UILabel locationName;

	// Token: 0x04005836 RID: 22582
	public UILabel locationDescription;
}
