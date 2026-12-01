using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x020007AE RID: 1966
public class SectorMapBackButtonUIComponent : MonoBehaviour
{
	// Token: 0x06003919 RID: 14617 RVA: 0x00142744 File Offset: 0x00140944
	public void OnClick()
	{
		switch (this.goToScreen)
		{
		case eSectorMapScreen.SectorMap:
			SectorMapBaseUIController<FusionSector>.ShowSectorMap();
			break;
		case eSectorMapScreen.SystemMap:
			SectorMapBaseUIController<FusionSector>.ShowSystemMap(this._currentStarSystem, false);
			break;
		case eSectorMapScreen.WorldDetails:
			SectorMapBaseUIController<FusionSector>.ShowWorldDetails(this._currentWorld, WorldDetailsUIController.eTab.Missions, UIAnchor.Side.Left);
			break;
		}
	}

	// Token: 0x0600391A RID: 14618 RVA: 0x001427A0 File Offset: 0x001409A0
	public void SetMapElement(MapElementBase element)
	{
		if (element is FusionWorld)
		{
			this._currentWorld = (element as FusionWorld);
			this._currentStarSystem = this._currentWorld.Parent;
		}
		if (element is FusionStarSystem)
		{
			this._currentStarSystem = (element as FusionStarSystem);
			SectorMapContentDescriptor contentOutsideSystem = SectorMapHelper.GetContentOutsideSystem(this._currentStarSystem);
			this.contentDescriptor.SetContentDescriptor(contentOutsideSystem);
		}
		this.UpdateLabel();
	}

	// Token: 0x0600391B RID: 14619 RVA: 0x0014280C File Offset: 0x00140A0C
	private void UpdateLabel()
	{
		switch (this.goToScreen)
		{
		case eSectorMapScreen.SectorMap:
			this.label.text = "ID_UI_ALLSYSTEMS";
			break;
		case eSectorMapScreen.SystemMap:
			this.label.LiteralText = this._currentStarSystem.DisplayName;
			break;
		case eSectorMapScreen.WorldDetails:
			this.label.LiteralText = this._currentWorld.DisplayName;
			break;
		}
	}

	// Token: 0x0400424F RID: 16975
	public eSectorMapScreen goToScreen;

	// Token: 0x04004250 RID: 16976
	public UILabel label;

	// Token: 0x04004251 RID: 16977
	public ContentDescriptorUIComponent contentDescriptor;

	// Token: 0x04004252 RID: 16978
	private FusionStarSystem _currentStarSystem;

	// Token: 0x04004253 RID: 16979
	private FusionWorld _currentWorld;
}
