using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000885 RID: 2181
	public class ConditionSet
	{
		// Token: 0x0600404E RID: 16462 RVA: 0x00155FD8 File Offset: 0x001541D8
		public ConditionSet(Hashtable data)
		{
			DataPopulater.PopulateDataWithHashTableList<Condition, ConditionSet>(data, "userConditions", this, delegate(List<Condition> output, object rawdata, ConditionSet condSet)
			{
				output.Add(new Condition(rawdata as Hashtable));
				condSet.UserConditions = output;
			});
			DataPopulater.PopulateDataWithHashTableList<Condition, ConditionSet>(data, "characterConditions", this, delegate(List<Condition> output, object rawdata, ConditionSet condSet)
			{
				output.Add(new Condition(rawdata as Hashtable));
				condSet.CharacterConditions = output;
			});
			DataPopulater.PopulateDataWithHashTableList<Condition, ConditionSet>(data, "dateConditions", this, delegate(List<Condition> output, object rawdata, ConditionSet condSet)
			{
				output.Add(new Condition(rawdata as Hashtable));
				condSet.DateConditions = output;
			});
			DataPopulater.PopulateDataWithHashTableList<Condition, ConditionSet>(data, "sectorbattleConditions", this, delegate(List<Condition> output, object rawdata, ConditionSet condSet)
			{
				output.Add(new Condition(rawdata as Hashtable));
				condSet.SectorBattleConditions = output;
			});
			DataPopulater.PopulateDataWithHashTableList<Condition, ConditionSet>(data, "starsystemConditions", this, delegate(List<Condition> output, object rawdata, ConditionSet condSet)
			{
				output.Add(new Condition(rawdata as Hashtable));
				condSet.StarSystemConditions = output;
			});
		}

		// Token: 0x17000A19 RID: 2585
		// (get) Token: 0x0600404F RID: 16463 RVA: 0x001560B8 File Offset: 0x001542B8
		// (set) Token: 0x06004050 RID: 16464 RVA: 0x001560C0 File Offset: 0x001542C0
		public List<Condition> UserConditions { get; set; }

		// Token: 0x17000A1A RID: 2586
		// (get) Token: 0x06004051 RID: 16465 RVA: 0x001560CC File Offset: 0x001542CC
		// (set) Token: 0x06004052 RID: 16466 RVA: 0x001560D4 File Offset: 0x001542D4
		public List<Condition> CharacterConditions { get; set; }

		// Token: 0x17000A1B RID: 2587
		// (get) Token: 0x06004053 RID: 16467 RVA: 0x001560E0 File Offset: 0x001542E0
		// (set) Token: 0x06004054 RID: 16468 RVA: 0x001560E8 File Offset: 0x001542E8
		public List<Condition> DateConditions { get; set; }

		// Token: 0x17000A1C RID: 2588
		// (get) Token: 0x06004055 RID: 16469 RVA: 0x001560F4 File Offset: 0x001542F4
		// (set) Token: 0x06004056 RID: 16470 RVA: 0x001560FC File Offset: 0x001542FC
		public List<Condition> SectorBattleConditions { get; set; }

		// Token: 0x17000A1D RID: 2589
		// (get) Token: 0x06004057 RID: 16471 RVA: 0x00156108 File Offset: 0x00154308
		// (set) Token: 0x06004058 RID: 16472 RVA: 0x00156110 File Offset: 0x00154310
		public List<Condition> StarSystemConditions { get; set; }
	}
}
