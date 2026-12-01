using System;
using UnityEngine;

// Token: 0x02000755 RID: 1877
public class SWAT_CrewRevealIcons : MonoBehaviour
{
	// Token: 0x060036E3 RID: 14051 RVA: 0x00134F8C File Offset: 0x0013318C
	public void SetIcons(SpiritInstance crewMember)
	{
		this.backgroundIcon.spriteName = crewMember.Model.GetBackgroundIcon();
		this.preferenceIcon.spriteName = crewMember.Model.GetTypeIcon();
		this.preferenceIcon.color = crewMember.Model.GetAlternativeTypeColor();
	}

	// Token: 0x04003F97 RID: 16279
	public UISprite backgroundIcon;

	// Token: 0x04003F98 RID: 16280
	public UISprite preferenceIcon;
}
