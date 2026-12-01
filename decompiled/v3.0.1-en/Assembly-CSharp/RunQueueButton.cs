using System;
using UnityEngine;

// Token: 0x02000750 RID: 1872
public class RunQueueButton : MonoBehaviour, IQueueButton
{
	// Token: 0x060036BE RID: 14014 RVA: 0x00134080 File Offset: 0x00132280
	private void Awake()
	{
		this._missionList = base.GetComponentInParent<SpiritMissionListUIController>();
	}

	// Token: 0x1700076B RID: 1899
	// (get) Token: 0x060036BF RID: 14015 RVA: 0x00134090 File Offset: 0x00132290
	// (set) Token: 0x060036C0 RID: 14016 RVA: 0x00134098 File Offset: 0x00132298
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

	// Token: 0x060036C1 RID: 14017 RVA: 0x001340A8 File Offset: 0x001322A8
	public void OnInteraction()
	{
		if (this._missionList != null)
		{
			this._missionList.SavePreviousAction();
			if (this.queue == RunQueueButton.eRunQueue.Normal)
			{
				this._missionList.CurrentQueue = this._missionList.CurrentSet.GetNormalQueue();
			}
			else
			{
				this._missionList.CurrentQueue = this._missionList.CurrentSet.GetOpportunityQueue();
			}
		}
	}

	// Token: 0x060036C2 RID: 14018 RVA: 0x00134118 File Offset: 0x00132318
	protected virtual void UpdateState()
	{
		if (this.selected != null && this.deselected != null)
		{
			this.selected.SetActive(this._selected);
			this.deselected.SetActive(!this._selected);
		}
		else
		{
			DebugSystem.LogError("Selected or deselected  is null, can not set state!");
		}
	}

	// Token: 0x04003F61 RID: 16225
	public RunQueueButton.eRunQueue queue;

	// Token: 0x04003F62 RID: 16226
	public GameObject selected;

	// Token: 0x04003F63 RID: 16227
	public GameObject deselected;

	// Token: 0x04003F64 RID: 16228
	private SpiritMissionListUIController _missionList;

	// Token: 0x04003F65 RID: 16229
	private bool _selected;

	// Token: 0x02000751 RID: 1873
	public enum eRunQueue
	{
		// Token: 0x04003F67 RID: 16231
		Normal,
		// Token: 0x04003F68 RID: 16232
		Opportunity
	}
}
