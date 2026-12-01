using System;
using System.Collections;
using EB.Sparx;
using UnityEngine;

// Token: 0x020007BD RID: 1981
public class SocialSpaceBannerUIComponent : SectorMapBannerUIComponent<FusionSocialSpace>
{
	// Token: 0x0600397A RID: 14714 RVA: 0x00144438 File Offset: 0x00142638
	public IEnumerator Start()
	{
		yield return null;
		base.transform.localPosition -= this.placementMarker.localPosition;
		yield break;
	}

	// Token: 0x0600397B RID: 14715 RVA: 0x00144454 File Offset: 0x00142654
	public override void SetMapElement(FusionSocialSpace mapElementBase)
	{
		base.SetMapElement(mapElementBase);
		if (SectorMapHelper.GetCurrentSocialSpace() == mapElementBase)
		{
			this.youAreHereSprite.enabled = true;
		}
		else
		{
			this.youAreHereSprite.enabled = false;
		}
	}

	// Token: 0x0600397C RID: 14716 RVA: 0x00144488 File Offset: 0x00142688
	public override void OnClick()
	{
		SectorMapBaseUIController<FusionStarSystem>.ShowSocialSpaces(this._mapElement.Parent, (!base.IsOnLeft()) ? UIAnchor.Side.Left : UIAnchor.Side.Right);
	}

	// Token: 0x0600397D RID: 14717 RVA: 0x001444B0 File Offset: 0x001426B0
	public override void Reposition()
	{
		if (this.grid != null)
		{
			this.grid.repositionNow = true;
		}
	}

	// Token: 0x0400429E RID: 17054
	public UISprite youAreHereSprite;

	// Token: 0x0400429F RID: 17055
	public Transform placementMarker;

	// Token: 0x040042A0 RID: 17056
	public UIGrid grid;
}
