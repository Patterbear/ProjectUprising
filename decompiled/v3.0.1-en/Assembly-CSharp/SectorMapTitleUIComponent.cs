using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x020007BB RID: 1979
public class SectorMapTitleUIComponent : MonoBehaviour
{
	// Token: 0x06003971 RID: 14705 RVA: 0x00144110 File Offset: 0x00142310
	public void SetMapElement(MapElementBase mapElement)
	{
		if (mapElement is FusionStarSystem)
		{
			this.titleLabel.LiteralText = string.Format(GlobalStringData.GetLocalizedString("ID_UI_SYSTEMNAME", true), mapElement.DisplayName);
		}
		else if (mapElement is FusionSector)
		{
			this.titleLabel.LiteralText = string.Format(GlobalStringData.GetLocalizedString("ID_UI_SECTORNAME", true), mapElement.DisplayName);
		}
		else
		{
			this.titleLabel.LiteralText = mapElement.DisplayName;
		}
		FusionStarSystem fusionStarSystem = mapElement as FusionStarSystem;
		if (fusionStarSystem != null && !string.IsNullOrEmpty(fusionStarSystem.SystemControlGuildName))
		{
			this.controlContainer.SetActive(true);
			this.guildEmblem.SetEmblem(new GuildEmblem(fusionStarSystem.SystemControlGuildEmblem));
			this.cartelNameLabel.LiteralText = fusionStarSystem.SystemControlGuildName;
		}
		else
		{
			this.controlContainer.SetActive(false);
		}
	}

	// Token: 0x06003972 RID: 14706 RVA: 0x001441F4 File Offset: 0x001423F4
	public void Cancel()
	{
		UITweenActivator uitweenActivator = new UITweenActivator(base.gameObject, 0, true);
		uitweenActivator.ForceToEnd();
	}

	// Token: 0x04004298 RID: 17048
	public UILabel titleLabel;

	// Token: 0x04004299 RID: 17049
	public GameObject controlContainer;

	// Token: 0x0400429A RID: 17050
	public GuildEmblemUIController guildEmblem;

	// Token: 0x0400429B RID: 17051
	public UILabel cartelNameLabel;
}
