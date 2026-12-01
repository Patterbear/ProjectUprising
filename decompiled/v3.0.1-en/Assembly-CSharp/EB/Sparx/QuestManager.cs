using System;
using System.Collections;
using Newtonsoft.Json;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020008C2 RID: 2242
	public class QuestManager : AutoRefreshingManager
	{
		// Token: 0x06004306 RID: 17158 RVA: 0x0015FAFC File Offset: 0x0015DCFC
		public QuestManager() : base("quest", QuestAPI.QuestAPIVersion)
		{
			this.Catalog = new QuestCatalogData();
			LoginAPI.LoginDataDelegate.Add("rewardtable", new Request.ParseJSONDelegate(this.ParseRewardTable));
			LoginAPI.LoginDataDelegate.Add("quest", new Request.ParseJSONDelegate(this.ParseJSON));
		}

		// Token: 0x17000AAE RID: 2734
		// (get) Token: 0x06004307 RID: 17159 RVA: 0x0015FB5C File Offset: 0x0015DD5C
		// (set) Token: 0x06004308 RID: 17160 RVA: 0x0015FB64 File Offset: 0x0015DD64
		public QuestCatalogData Catalog { get; private set; }

		// Token: 0x17000AAF RID: 2735
		// (get) Token: 0x06004309 RID: 17161 RVA: 0x0015FB70 File Offset: 0x0015DD70
		// (set) Token: 0x0600430A RID: 17162 RVA: 0x0015FB78 File Offset: 0x0015DD78
		public SparxRewardTableData RewardTable { get; private set; }

		// Token: 0x0600430B RID: 17163 RVA: 0x0015FB84 File Offset: 0x0015DD84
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

		// Token: 0x0600430C RID: 17164 RVA: 0x0015FC9C File Offset: 0x0015DE9C
		public void CompleteTask(int characterId, string questLineId, string taskId, Action<eResponseCode, Hashtable> callback, string forced = "false")
		{
			this._api.CompleteTask(characterId, questLineId, taskId, forced, delegate(eResponseCode responseCode, Hashtable data)
			{
				if (responseCode == eResponseCode.Success && data != null)
				{
					if (CharacterManager.Instance.CurrentCharacter != null)
					{
						Hashtable data2 = Dot.Object("spiritRealms", data, new Hashtable());
						CharacterManager.Instance.CurrentCharacter.SparxCharacterData.FillSpiritRealm(data2);
					}
					if (callback != null)
					{
						callback(responseCode, data);
					}
					return;
				}
				callback(responseCode, null);
			});
		}

		// Token: 0x0600430D RID: 17165 RVA: 0x0015FCD4 File Offset: 0x0015DED4
		public void FailTask(int characterId, string questLineId, string taskId, Action<eResponseCode, Hashtable> callback)
		{
			this._api.FailTask(characterId, questLineId, taskId, callback);
		}

		// Token: 0x0600430E RID: 17166 RVA: 0x0015FCE8 File Offset: 0x0015DEE8
		public void AcceptTask(int characterId, string questLineId, string taskId, int difficulty, string forced, Action<eResponseCode, Hashtable> callback)
		{
			this._api.AcceptTask(characterId, questLineId, taskId, difficulty, forced, callback);
		}

		// Token: 0x0600430F RID: 17167 RVA: 0x0015FD00 File Offset: 0x0015DF00
		public void CancelQuestLine(int characterId, string questLineId, Action<eResponseCode, Hashtable> callback)
		{
			this._api.CancelQuestLine(characterId, questLineId, callback);
		}

		// Token: 0x06004310 RID: 17168 RVA: 0x0015FD10 File Offset: 0x0015DF10
		public void AddQuestLine(int characterId, string questLineId, string forced, Action<eResponseCode, Hashtable> callback)
		{
			this._api.AddQuestLine(characterId, questLineId, forced, callback);
		}

		// Token: 0x06004311 RID: 17169 RVA: 0x0015FD24 File Offset: 0x0015DF24
		public void CleanUpLineTasks(int characterId, string lineId, Action<eResponseCode, Hashtable> callback)
		{
			this._api.CleanUpLineTasks(characterId, lineId, callback);
		}

		// Token: 0x06004312 RID: 17170 RVA: 0x0015FD34 File Offset: 0x0015DF34
		public void CompleteTaskObjectives(int characterId, string lineId, string taskId, Action<eResponseCode, Hashtable> callback)
		{
			this._api.CompleateTaskObjectives(characterId, lineId, taskId, callback);
		}

		// Token: 0x06004313 RID: 17171 RVA: 0x0015FD48 File Offset: 0x0015DF48
		public void Refresh(int characterId, Action<eResponseCode, Hashtable> callback)
		{
			this._api.Refresh(characterId, callback);
		}

		// Token: 0x06004314 RID: 17172 RVA: 0x0015FD58 File Offset: 0x0015DF58
		public override void Initialize(Config config)
		{
			this._api = new QuestAPI(base.Hub.ApiEndPoint);
			base.Initialize(config);
		}

		// Token: 0x06004315 RID: 17173 RVA: 0x0015FD78 File Offset: 0x0015DF78
		public void JumpToQuestline(int characterId, QuestLine questLine, Action<eResponseCode, Hashtable> callback)
		{
		}

		// Token: 0x06004316 RID: 17174 RVA: 0x0015FD7C File Offset: 0x0015DF7C
		private void ParseRewardTable(JsonTextReader jsonTextReader)
		{
			this.RewardTable = new SparxRewardTableData(jsonTextReader);
		}

		// Token: 0x06004317 RID: 17175 RVA: 0x0015FD8C File Offset: 0x0015DF8C
		private void ParseJSON(JsonTextReader jsonTextReader)
		{
			this.Catalog = new QuestCatalogData(jsonTextReader);
		}

		// Token: 0x04004970 RID: 18800
		private QuestAPI _api;
	}
}
