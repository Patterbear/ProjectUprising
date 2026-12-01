using System;
using System.Collections;
using Newtonsoft.Json;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020008C1 RID: 2241
	public class QuestLocalizationManager : AutoRefreshingManager
	{
		// Token: 0x06004300 RID: 17152 RVA: 0x0015F970 File Offset: 0x0015DB70
		public QuestLocalizationManager() : base("quest_translation", QuestLocalizationAPI.QuestLocalizationAPIVersion)
		{
			this.Localization = new QuestLocalizationData();
			LoginAPI.LoginDataDelegate.Add("quest_translation", new Request.ParseJSONDelegate(this.ParseJSON));
		}

		// Token: 0x17000AAD RID: 2733
		// (get) Token: 0x06004301 RID: 17153 RVA: 0x0015F9B4 File Offset: 0x0015DBB4
		// (set) Token: 0x06004302 RID: 17154 RVA: 0x0015F9BC File Offset: 0x0015DBBC
		public QuestLocalizationData Localization { get; private set; }

		// Token: 0x06004303 RID: 17155 RVA: 0x0015F9C8 File Offset: 0x0015DBC8
		public override void OnData(Hashtable data, Action<bool> callback)
		{
			Debug.Log(string.Concat(new object[]
			{
				"Before initializing quest data. MonoHeapSize = ",
				Profiler.GetMonoHeapSize(),
				". MonoUsedSize = ",
				Profiler.GetMonoUsedSize(),
				". TotalAllocatedMemory = ",
				Profiler.GetTotalAllocatedMemory(),
				". TotalReservedMemory = ",
				Profiler.GetTotalReservedMemory(),
				". TotalUnusedReservedMemory = ",
				Profiler.GetTotalUnusedReservedMemory()
			}), new object[0]);
			Debug.Log(string.Concat(new object[]
			{
				"After initializing quest data. MonoHeapSize = ",
				Profiler.GetMonoHeapSize(),
				". MonoUsedSize = ",
				Profiler.GetMonoUsedSize(),
				". TotalAllocatedMemory = ",
				Profiler.GetTotalAllocatedMemory(),
				". TotalReservedMemory = ",
				Profiler.GetTotalReservedMemory(),
				". TotalUnusedReservedMemory = ",
				Profiler.GetTotalUnusedReservedMemory()
			}), new object[0]);
			callback(true);
		}

		// Token: 0x06004304 RID: 17156 RVA: 0x0015FAE0 File Offset: 0x0015DCE0
		public override void Initialize(Config config)
		{
			base.Initialize(config);
		}

		// Token: 0x06004305 RID: 17157 RVA: 0x0015FAEC File Offset: 0x0015DCEC
		private void ParseJSON(JsonTextReader jsonTextReader)
		{
			this.Localization = new QuestLocalizationData(jsonTextReader);
		}
	}
}
