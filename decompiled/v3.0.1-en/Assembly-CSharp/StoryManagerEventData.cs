using System;
using System.Collections;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x020004BF RID: 1215
public class StoryManagerEventData
{
	// Token: 0x060027AC RID: 10156 RVA: 0x000EC0C8 File Offset: 0x000EA2C8
	public StoryManagerEventData(int startTime, int endTime)
	{
		this.StartTime = startTime;
		this.EndTime = endTime;
		this.PreviewTime = this.StartTime - Mathf.Clamp(this.Duration, 3600, 86400);
	}

	// Token: 0x17000589 RID: 1417
	// (get) Token: 0x060027AD RID: 10157 RVA: 0x000EC10C File Offset: 0x000EA30C
	// (set) Token: 0x060027AE RID: 10158 RVA: 0x000EC114 File Offset: 0x000EA314
	public int PreviewTime { get; set; }

	// Token: 0x1700058A RID: 1418
	// (get) Token: 0x060027AF RID: 10159 RVA: 0x000EC120 File Offset: 0x000EA320
	// (set) Token: 0x060027B0 RID: 10160 RVA: 0x000EC128 File Offset: 0x000EA328
	public int StartTime { get; set; }

	// Token: 0x1700058B RID: 1419
	// (get) Token: 0x060027B1 RID: 10161 RVA: 0x000EC134 File Offset: 0x000EA334
	// (set) Token: 0x060027B2 RID: 10162 RVA: 0x000EC13C File Offset: 0x000EA33C
	public int EndTime { get; set; }

	// Token: 0x1700058C RID: 1420
	// (get) Token: 0x060027B3 RID: 10163 RVA: 0x000EC148 File Offset: 0x000EA348
	public int Duration
	{
		get
		{
			return this.EndTime - this.StartTime;
		}
	}

	// Token: 0x1700058D RID: 1421
	// (get) Token: 0x060027B4 RID: 10164 RVA: 0x000EC158 File Offset: 0x000EA358
	// (set) Token: 0x060027B5 RID: 10165 RVA: 0x000EC160 File Offset: 0x000EA360
	public Hashtable Data { get; set; }

	// Token: 0x060027B6 RID: 10166 RVA: 0x000EC16C File Offset: 0x000EA36C
	public static StoryManagerEventData Create(List<EB.Sparx.Condition> dateConditions)
	{
		int startTime;
		int endTime;
		if (ConditionTests.GetStartAndEndTime(dateConditions, out startTime, out endTime))
		{
			return new StoryManagerEventData(startTime, endTime);
		}
		return null;
	}

	// Token: 0x04003194 RID: 12692
	public const string KeyOverworldPOI = "overworldPoi";

	// Token: 0x04003195 RID: 12693
	public const string KeyDungeonGroup = "dungeonGroup";

	// Token: 0x04003196 RID: 12694
	public const string KeyEntryPointPOI = "poi";

	// Token: 0x04003197 RID: 12695
	public const string KeyEntryPointRegion = "region";

	// Token: 0x04003198 RID: 12696
	public const int LastForever = -1;
}
