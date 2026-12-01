using System;
using EB.Sparx;

// Token: 0x020007BF RID: 1983
[Tutorial("Travel To Location Modal", null, null, false, -1, null)]
public class SocialSpaceTravelModalWindow : UIModalWindow
{
	// Token: 0x06003980 RID: 14720 RVA: 0x001444F0 File Offset: 0x001426F0
	public override void SetModel(UIModalModel model)
	{
		base.SetModel(model);
		SocialSpaceTravelModalModel socialSpaceTravelModalModel = model as SocialSpaceTravelModalModel;
		OverworldPOI overworldPOIById = StoryDataInterface.GetOverworldPOIById(socialSpaceTravelModalModel.socialSpace.OverworldPOI);
		if (overworldPOIById != null)
		{
			this.imageDisplay.SetUpPOI(overworldPOIById);
		}
	}

	// Token: 0x040042A2 RID: 17058
	public StoryQuestLogImageDisplay imageDisplay;
}
