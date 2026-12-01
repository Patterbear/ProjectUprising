using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200074F RID: 1871
public class NormalRunSetButton : NotificationBase, IQueueButton
{
	// Token: 0x17000768 RID: 1896
	// (get) Token: 0x060036B3 RID: 14003 RVA: 0x00133F08 File Offset: 0x00132108
	public eMissionSet MissionSet
	{
		get
		{
			return this._missionSet;
		}
	}

	// Token: 0x17000769 RID: 1897
	// (get) Token: 0x060036B4 RID: 14004 RVA: 0x00133F10 File Offset: 0x00132110
	// (set) Token: 0x060036B5 RID: 14005 RVA: 0x00133F18 File Offset: 0x00132118
	public bool Selected
	{
		get
		{
			return this._selected;
		}
		set
		{
			this._selected = value;
			this.UpdateState();
		}
	}

	// Token: 0x1700076A RID: 1898
	// (get) Token: 0x060036B6 RID: 14006 RVA: 0x00133F28 File Offset: 0x00132128
	protected override bool DisplayVFX
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060036B7 RID: 14007 RVA: 0x00133F2C File Offset: 0x0013212C
	public void OnInteraction()
	{
		if (this._missionList != null)
		{
			this._missionList.SavePreviousAction();
			this._missionList.CurrentSet = this.MissionSet;
		}
	}

	// Token: 0x060036B8 RID: 14008 RVA: 0x00133F5C File Offset: 0x0013215C
	protected virtual void Awake()
	{
		this._missionList = base.GetComponentInParent<SpiritMissionListUIController>();
		this._missionsManager = Hub.Instance.GetManager<FusionMissionsManager>();
		this._missionsManager.OnMissionsChanged += this.OnMissionsChanged;
	}

	// Token: 0x060036B9 RID: 14009 RVA: 0x00133F9C File Offset: 0x0013219C
	protected virtual void UpdateState()
	{
		this._numberFrame.gameObject.SetActive(!this._selected);
		if (this.selected != null && this.deselected != null)
		{
			this.selected.SetActive(this._selected);
			this.deselected.SetActive(!this._selected);
		}
		else
		{
			DebugSystem.LogError("Selected or deselected is null, can not set state!");
		}
		if (this._missionsManager != null)
		{
			base.SetNumber(this._missionsManager.GetTotalCompleteBySet(this.MissionSet));
		}
		else
		{
			Debug.LogError("Attempting to update notifications but _missionsManager, notification or notificationAmount is null!");
		}
	}

	// Token: 0x060036BA RID: 14010 RVA: 0x0013404C File Offset: 0x0013224C
	private void OnDestroy()
	{
		this._missionsManager.OnMissionsChanged -= this.OnMissionsChanged;
	}

	// Token: 0x060036BB RID: 14011 RVA: 0x00134068 File Offset: 0x00132268
	private void Start()
	{
		this.UpdateState();
	}

	// Token: 0x060036BC RID: 14012 RVA: 0x00134070 File Offset: 0x00132270
	private void OnMissionsChanged(List<FusionMission> missions)
	{
		this.UpdateState();
	}

	// Token: 0x04003F5B RID: 16219
	public GameObject selected;

	// Token: 0x04003F5C RID: 16220
	public GameObject deselected;

	// Token: 0x04003F5D RID: 16221
	protected eMissionSet _missionSet = eMissionSet.Normal;

	// Token: 0x04003F5E RID: 16222
	private FusionMissionsManager _missionsManager;

	// Token: 0x04003F5F RID: 16223
	private SpiritMissionListUIController _missionList;

	// Token: 0x04003F60 RID: 16224
	private bool _selected;
}
