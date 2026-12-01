using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020007BC RID: 1980
[Tutorial("Sector Map", null, null, false, -1, null)]
public class SectorMapUIController : SectorMapBaseUIController<FusionSector>
{
	// Token: 0x170007B1 RID: 1969
	// (get) Token: 0x06003974 RID: 14708 RVA: 0x0014422C File Offset: 0x0014242C
	public override bool AutoCloseWindow
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003975 RID: 14709 RVA: 0x00144230 File Offset: 0x00142430
	public override void Awake()
	{
		base.Awake();
		base.DestroyOnClose = false;
		this.DisableOnClose = true;
		base.SetMapElement(base.SectorRoot.Sectors[0]);
		GameObject gameObject = Assets.Load<GameObject>("UIPrefabs/SectorMap/UI_SystemBattleMeter_Container");
		Dictionary<string, SectorMapLocator> locatorsInChildren = SectorMapLocator.GetLocatorsInChildren(base.gameObject, SectorMapLocator.eLocatorType.Any);
		foreach (string key in locatorsInChildren.Keys)
		{
			FusionStarSystem fusionStarSystem = base.SectorRoot.StarSystemsById[key];
			if (fusionStarSystem != null && fusionStarSystem.Enabled)
			{
				GameObject gameObject2 = NGUITools.AddChild(locatorsInChildren[key].gameObject, gameObject);
				SystemIconUIController component = gameObject2.GetComponent<SystemIconUIController>();
				component.Initialize(fusionStarSystem, this.scrollView, (fusionStarSystem != this._battleSystem) ? eBattleStatusType.None : this._battleStatus, base.CurrentBattle);
				this._systems.Add(fusionStarSystem, component);
			}
		}
		Assets.Unload(gameObject);
	}

	// Token: 0x06003976 RID: 14710 RVA: 0x0014435C File Offset: 0x0014255C
	protected override void ChangeMapElement(FusionSector sector)
	{
		base.ChangeMapElement(sector);
		foreach (SystemIconUIController systemIconUIController in this._systems.Values)
		{
			systemIconUIController.Initialize(systemIconUIController.MapElement, this.scrollView, (systemIconUIController.MapElement != this._battleSystem) ? eBattleStatusType.None : this._battleStatus, base.CurrentBattle);
		}
	}

	// Token: 0x06003977 RID: 14711 RVA: 0x001443FC File Offset: 0x001425FC
	protected override IEnumerator PlayIntroAnimation()
	{
		foreach (SystemIconUIController systemIcon in this._systems.Values)
		{
			systemIcon.ClearBarsForAnimation();
		}
		yield return base.StartCoroutine(base.PlayIntroAnimation());
		foreach (SystemIconUIController systemIcon2 in this._systems.Values)
		{
			yield return base.StartCoroutine(systemIcon2.AnimateBars());
		}
		EventManager.instance.Raise(new TutorialEvent(eTutorialEventType.MapBannersAppeared));
		yield break;
	}

	// Token: 0x06003978 RID: 14712 RVA: 0x00144418 File Offset: 0x00142618
	public override bool TakeBackButtonAction()
	{
		if (base.TakeBackButtonAction())
		{
			return true;
		}
		base.CloseAllScreens();
		return true;
	}

	// Token: 0x0400429C RID: 17052
	public UIScrollView scrollView;

	// Token: 0x0400429D RID: 17053
	private Dictionary<FusionStarSystem, SystemIconUIController> _systems = new Dictionary<FusionStarSystem, SystemIconUIController>();
}
