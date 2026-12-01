using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000745 RID: 1861
public class ActiveRunsButton : NotificationBase, IQueueButton
{
	// Token: 0x1700075D RID: 1885
	// (get) Token: 0x06003670 RID: 13936 RVA: 0x001326E4 File Offset: 0x001308E4
	// (set) Token: 0x06003671 RID: 13937 RVA: 0x001326EC File Offset: 0x001308EC
	public eMissionSet MissionSet
	{
		get
		{
			return this._missionSet;
		}
		set
		{
			this._missionSet = value;
			this.UpdateState();
		}
	}

	// Token: 0x1700075E RID: 1886
	// (get) Token: 0x06003672 RID: 13938 RVA: 0x001326FC File Offset: 0x001308FC
	// (set) Token: 0x06003673 RID: 13939 RVA: 0x00132704 File Offset: 0x00130904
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

	// Token: 0x1700075F RID: 1887
	// (get) Token: 0x06003674 RID: 13940 RVA: 0x00132714 File Offset: 0x00130914
	protected override bool DisplayVFX
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003675 RID: 13941 RVA: 0x00132718 File Offset: 0x00130918
	public void OnInteraction()
	{
		if (this._missionList != null)
		{
			this._missionList.SavePreviousAction();
			this._missionList.ShowActiveMissions();
		}
	}

	// Token: 0x06003676 RID: 13942 RVA: 0x00132744 File Offset: 0x00130944
	private void Awake()
	{
		this._missionList = base.GetComponentInParent<SpiritMissionListUIController>();
		this._missionsManager = Hub.Instance.GetManager<FusionMissionsManager>();
		this._missionsManager.OnMissionsChanged += this.OnMissionsChanged;
	}

	// Token: 0x06003677 RID: 13943 RVA: 0x00132784 File Offset: 0x00130984
	private void OnDestroy()
	{
		this._missionsManager.OnMissionsChanged -= this.OnMissionsChanged;
	}

	// Token: 0x06003678 RID: 13944 RVA: 0x001327A0 File Offset: 0x001309A0
	private void Start()
	{
		this.UpdateState();
	}

	// Token: 0x06003679 RID: 13945 RVA: 0x001327A8 File Offset: 0x001309A8
	private void Update()
	{
		this.UpdateState();
	}

	// Token: 0x0600367A RID: 13946 RVA: 0x001327B0 File Offset: 0x001309B0
	private void OnMissionsChanged(List<FusionMission> missions)
	{
		this.UpdateState();
	}

	// Token: 0x0600367B RID: 13947 RVA: 0x001327B8 File Offset: 0x001309B8
	private void UpdateState()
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
			base.SetNumber(this._missionsManager.GetTotalCompleteBySet(this._missionSet));
		}
		else
		{
			Debug.LogError("Attempting to update notifications but _missionsManager, notification or notificationAmount is null!");
		}
	}

	// Token: 0x04003EFE RID: 16126
	public GameObject selected;

	// Token: 0x04003EFF RID: 16127
	public GameObject deselected;

	// Token: 0x04003F00 RID: 16128
	private FusionMissionsManager _missionsManager;

	// Token: 0x04003F01 RID: 16129
	private SpiritMissionListUIController _missionList;

	// Token: 0x04003F02 RID: 16130
	private eMissionSet _missionSet;

	// Token: 0x04003F03 RID: 16131
	private bool _selected;
}
