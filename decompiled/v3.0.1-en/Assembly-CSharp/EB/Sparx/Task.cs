using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200087E RID: 2174
	public class Task : TaskBase
	{
		// Token: 0x0600400D RID: 16397 RVA: 0x001556D0 File Offset: 0x001538D0
		public Task(Hashtable data, QuestLine line = null) : base(data, line)
		{
			Hashtable source = Dot.Object("prereqs", data, null);
			DataPopulater.PopulateDataWithHashTableList<Condition, Task>(source, "userConditions", this, delegate(List<Condition> output, object rawdata, Task task)
			{
				output.Add(new Condition(rawdata as Hashtable));
				task.UserConditions = output;
			});
			DataPopulater.PopulateDataWithHashTableList<Condition, Task>(source, "characterConditions", this, delegate(List<Condition> output, object rawdata, Task task)
			{
				output.Add(new Condition(rawdata as Hashtable));
				task.CharacterConditions = output;
			});
			DataPopulater.PopulateDataWithHashTableList<Condition, Task>(source, "dateConditions", this, delegate(List<Condition> output, object rawdata, Task task)
			{
				output.Add(new Condition(rawdata as Hashtable));
				task.DateConditions = output;
			});
			this.Weight = Dot.Integer("weight", data, 0);
		}

		// Token: 0x170009FC RID: 2556
		// (get) Token: 0x0600400E RID: 16398 RVA: 0x00155780 File Offset: 0x00153980
		// (set) Token: 0x0600400F RID: 16399 RVA: 0x00155788 File Offset: 0x00153988
		public int Weight { get; private set; }

		// Token: 0x170009FD RID: 2557
		// (get) Token: 0x06004010 RID: 16400 RVA: 0x00155794 File Offset: 0x00153994
		// (set) Token: 0x06004011 RID: 16401 RVA: 0x0015579C File Offset: 0x0015399C
		public List<Condition> UserConditions { get; set; }

		// Token: 0x170009FE RID: 2558
		// (get) Token: 0x06004012 RID: 16402 RVA: 0x001557A8 File Offset: 0x001539A8
		// (set) Token: 0x06004013 RID: 16403 RVA: 0x001557B0 File Offset: 0x001539B0
		public List<Condition> CharacterConditions { get; set; }

		// Token: 0x170009FF RID: 2559
		// (get) Token: 0x06004014 RID: 16404 RVA: 0x001557BC File Offset: 0x001539BC
		// (set) Token: 0x06004015 RID: 16405 RVA: 0x001557C4 File Offset: 0x001539C4
		public List<Condition> DateConditions { get; set; }
	}
}
