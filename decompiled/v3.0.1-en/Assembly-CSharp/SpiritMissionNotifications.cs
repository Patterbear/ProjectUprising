using System;
using System.Collections.Generic;
using EB.Sparx;

// Token: 0x020008D9 RID: 2265
public class SpiritMissionNotifications : NotificationBase
{
	// Token: 0x17000AD4 RID: 2772
	// (get) Token: 0x060043B1 RID: 17329 RVA: 0x001629D0 File Offset: 0x00160BD0
	protected override bool DisplayVFX
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060043B2 RID: 17330 RVA: 0x001629D4 File Offset: 0x00160BD4
	private void Start()
	{
		this.missionsManager = Hub.Instance.GetManager<FusionMissionsManager>();
	}

	// Token: 0x060043B3 RID: 17331 RVA: 0x001629E8 File Offset: 0x00160BE8
	private void Update()
	{
		int num = 0;
		foreach (eMissionQueue queue in this.queues)
		{
			num += this.missionsManager.GetCompletedMissionCountByQueue(queue);
		}
		base.SetNumber(num);
	}

	// Token: 0x040049D6 RID: 18902
	public List<eMissionQueue> queues;

	// Token: 0x040049D7 RID: 18903
	private FusionMissionsManager missionsManager;
}
