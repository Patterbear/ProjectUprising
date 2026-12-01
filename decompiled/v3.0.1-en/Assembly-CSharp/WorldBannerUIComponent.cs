using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020007C4 RID: 1988
[Tutorial("Sector Map World Banner By ID", "SelectBanner", "EditDefault", true, -1, null)]
[Tutorial("Sector Map World Banner By Type", "SelectWorldBanner", "EditWorldType", true, -1, null)]
public class WorldBannerUIComponent : SectorMapBannerUIComponent<FusionWorld>
{
	// Token: 0x060039A6 RID: 14758 RVA: 0x001451C4 File Offset: 0x001433C4
	public override void OnClick()
	{
		SectorMapBaseUIController<FusionSector>.ShowWorldDetails(this._mapElement, WorldDetailsUIController.eTab.Missions, (!base.IsOnLeft()) ? UIAnchor.Side.Left : UIAnchor.Side.Right);
	}

	// Token: 0x060039A7 RID: 14759 RVA: 0x001451E8 File Offset: 0x001433E8
	public override void Reposition()
	{
		if (this.grid != null)
		{
			this.grid.repositionNow = true;
		}
	}

	// Token: 0x060039A8 RID: 14760 RVA: 0x00145208 File Offset: 0x00143408
	public override void SetMapElement(FusionWorld mapElementBase)
	{
		base.SetMapElement(mapElementBase);
		if (this.isSectorBattle && this.tutorialInstance == null)
		{
			FlagsModel sectorBattleShipTutorialFlag = GlobalUIData.Instance.sectorBattleShipTutorialFlag;
			CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
			if (sectorBattleShipTutorialFlag != null && currentCharacter != null)
			{
				if (this.tutorialPrefab == null)
				{
					this.tutorialPrefab = Assets.Load<GameObject>("UIPrefabs/SectorMap/StarDestroyerTutorial");
				}
				this.tutorialInstance = NGUITools.AddChild(base.gameObject, this.tutorialPrefab);
			}
		}
		if (mapElementBase.SocialSpaces.Count == 1 && SectorMapHelper.GetCurrentSocialSpace() == mapElementBase.SocialSpaces[0])
		{
			this.youAreHereMarker.SetActive(true);
		}
		else
		{
			this.youAreHereMarker.SetActive(false);
		}
		this.displayNameLabel.overflowMethod = UILabel.Overflow.ShrinkContent;
	}

	// Token: 0x060039A9 RID: 14761 RVA: 0x001452E8 File Offset: 0x001434E8
	private void OnDestroy()
	{
		if (this.tutorialPrefab != null)
		{
			Assets.Unload(this.tutorialPrefab);
		}
	}

	// Token: 0x040042CF RID: 17103
	private GameObject tutorialPrefab;

	// Token: 0x040042D0 RID: 17104
	public GameObject tutorialInstance;

	// Token: 0x040042D1 RID: 17105
	public UIGrid grid;

	// Token: 0x040042D2 RID: 17106
	public GameObject youAreHereMarker;
}
