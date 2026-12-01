using System;
using EB.Sparx;

// Token: 0x020007BE RID: 1982
public class SocialSpaceTravelModalModel : UIModalModel
{
	// Token: 0x0600397E RID: 14718 RVA: 0x001444D0 File Offset: 0x001426D0
	public SocialSpaceTravelModalModel(FusionSocialSpace socialSpace)
	{
		this.visualStyle = eModalVisualStyle.SocialSpaceTravel;
		this.socialSpace = socialSpace;
	}

	// Token: 0x040042A1 RID: 17057
	public FusionSocialSpace socialSpace;
}
