using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x020007A2 RID: 1954
[Tutorial("Listed Social Space", "SelectSocialSpace", "EditDefault", true, -1, null)]
public class ListedSocialSpaceUIComponent : SectorMapBannerUIComponent<FusionSocialSpace>
{
	// Token: 0x060038DA RID: 14554 RVA: 0x00140D54 File Offset: 0x0013EF54
	public override void SetMapElement(FusionSocialSpace socialSpace)
	{
		base.SetMapElement(socialSpace);
		if (SectorMapHelper.GetCurrentSocialSpace() == socialSpace)
		{
			this.youAreHereContainer.SetActive(true);
			this.buttonText.text = "ID_UI_RETURN";
		}
		else
		{
			this.youAreHereContainer.SetActive(false);
			this.buttonText.text = "ID_UI_LAND";
		}
	}

	// Token: 0x060038DB RID: 14555 RVA: 0x00140DB0 File Offset: 0x0013EFB0
	public override void OnClick()
	{
		if (GameStateManager.Instance.State == eGameState.Overworld && SectorMapHelper.GetCurrentSocialSpace() == this._mapElement)
		{
			SectorMapHelper.GoToSocialSpace(this._mapElement);
		}
		else
		{
			SectorMapHelper.ShowGoToSocialSpaceModal(this._mapElement);
		}
	}

	// Token: 0x060038DC RID: 14556 RVA: 0x00140DF0 File Offset: 0x0013EFF0
	public void AnchorToScrollView(UIScrollView scrollView)
	{
		UIWidget component = base.GetComponent<UIWidget>();
		component.leftAnchor.target = scrollView.transform;
		component.leftAnchor.absolute = 5;
		component.rightAnchor.target = scrollView.transform;
		component.rightAnchor.absolute = -5;
	}

	// Token: 0x060038DD RID: 14557 RVA: 0x00140E40 File Offset: 0x0013F040
	public override void Reposition()
	{
		if (this.grid != null)
		{
			this.grid.repositionNow = true;
		}
	}

	// Token: 0x040041F8 RID: 16888
	protected const int kSideMargin = 5;

	// Token: 0x040041F9 RID: 16889
	public GameObject youAreHereContainer;

	// Token: 0x040041FA RID: 16890
	public UILabel buttonText;

	// Token: 0x040041FB RID: 16891
	public UIGrid grid;
}
