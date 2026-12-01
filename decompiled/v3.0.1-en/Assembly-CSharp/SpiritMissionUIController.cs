using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A6F RID: 2671
public abstract class SpiritMissionUIController : FusionScreenUI
{
	// Token: 0x17000D18 RID: 3352
	// (get) Token: 0x060051FE RID: 20990 RVA: 0x001A61DC File Offset: 0x001A43DC
	public override bool IsFullscreenPopOver
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060051FF RID: 20991 RVA: 0x001A61E0 File Offset: 0x001A43E0
	public static void GoToMissionDetails(FusionMission mission)
	{
		GameObject gameObject = Assets.Load<GameObject>("UIPrefabs/Crew/UI_CrewRunDetail_Container");
		SpiritMissionDetailsUIController component = UIHierarchyHelper.Instance.LoadAndPlace(gameObject, UIHierarchyHelper.eUIType.None, new UIAnchor.Side?(UIAnchor.Side.Center)).GetComponent<SpiritMissionDetailsUIController>();
		component.SetMission(mission);
		Assets.Unload(gameObject);
	}

	// Token: 0x06005200 RID: 20992 RVA: 0x001A6220 File Offset: 0x001A4420
	public static SpiritMissionListUIController GoToMissions()
	{
		GameObject gameObject = Assets.Load<GameObject>("UIPrefabs/Crew/UI_CrewRunMenu_Container");
		SpiritMissionListUIController component = UIHierarchyHelper.Instance.LoadAndPlace(gameObject, UIHierarchyHelper.eUIType.None, new UIAnchor.Side?(UIAnchor.Side.Center)).GetComponent<SpiritMissionListUIController>();
		Assets.Unload(gameObject);
		return component;
	}

	// Token: 0x06005201 RID: 20993 RVA: 0x001A6258 File Offset: 0x001A4458
	public virtual void Awake()
	{
		this._manager = Hub.Instance.GetManager<FusionMissionsManager>();
		this._characterId = CharacterManager.Instance.CurrentCharacter.Id;
	}

	// Token: 0x06005202 RID: 20994 RVA: 0x001A628C File Offset: 0x001A448C
	public override bool TakeBackButtonAction()
	{
		if (this.backActions != null && this.backActions.Count > 0)
		{
			EventDelegate.Execute(this.backActions);
			return true;
		}
		return base.TakeBackButtonAction();
	}

	// Token: 0x04005680 RID: 22144
	public List<EventDelegate> backActions;

	// Token: 0x04005681 RID: 22145
	protected FusionMissionsManager _manager;

	// Token: 0x04005682 RID: 22146
	protected int _characterId;
}
