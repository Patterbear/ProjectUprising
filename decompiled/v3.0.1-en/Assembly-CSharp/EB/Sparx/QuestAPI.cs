using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020007F4 RID: 2036
	public class QuestAPI : SparxAPI
	{
		// Token: 0x06003AAC RID: 15020 RVA: 0x001496D0 File Offset: 0x001478D0
		public QuestAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06003AAE RID: 15022 RVA: 0x001496E8 File Offset: 0x001478E8
		public void FetchCatalog(Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Get("/quest/catalog");
			SparxAPI.ShowLoadingSpinner();
			this._api.Service(request, delegate(Response result)
			{
				SparxAPI.HideLoadingSpinner();
				if (result.sucessful)
				{
					callback(eResponseCode.Success, result.hashtable);
				}
				else
				{
					callback(SparxAPI.CheckError(result.error.ToString()), null);
				}
			});
		}

		// Token: 0x06003AAF RID: 15023 RVA: 0x00149734 File Offset: 0x00147934
		public void AcceptTask(int characterId, string lineId, string taskId, int difficulty, string forced, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/quest/task/accept");
			request.AddData("characterId", characterId);
			request.AddData("lineId", lineId);
			request.AddData("taskId", taskId);
			request.AddData("difficulty", difficulty);
			request.AddData("forced", forced);
			SparxAPI.ShowLoadingSpinner();
			this._api.Service(request, delegate(Response result)
			{
				SparxAPI.HideLoadingSpinner();
				if (result.sucessful)
				{
					if (callback != null)
					{
						callback(eResponseCode.Success, result.hashtable);
					}
				}
				else if (callback != null)
				{
					callback(SparxAPI.CheckError(result.error.ToString()), null);
				}
			});
		}

		// Token: 0x06003AB0 RID: 15024 RVA: 0x001497C8 File Offset: 0x001479C8
		public void CompleteTask(int characterId, string lineId, string taskId, string forced, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/quest/task/complete");
			request.AddData("characterId", characterId);
			request.AddData("lineId", lineId);
			request.AddData("taskId", taskId);
			request.AddData("forced", forced);
			SparxAPI.ShowLoadingSpinner();
			this._api.Service(request, delegate(Response result)
			{
				SparxAPI.HideLoadingSpinner();
				if (result.sucessful)
				{
					callback(eResponseCode.Success, result.hashtable);
				}
				else
				{
					callback(SparxAPI.CheckError(result.error.ToString()), null);
				}
			});
		}

		// Token: 0x06003AB1 RID: 15025 RVA: 0x00149848 File Offset: 0x00147A48
		public void FailTask(int characterId, string lineId, string taskId, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/quest/task/fail");
			request.AddData("characterId", characterId);
			request.AddData("lineId", lineId);
			request.AddData("taskId", taskId);
			SparxAPI.ShowLoadingSpinner();
			this._api.Service(request, delegate(Response result)
			{
				SparxAPI.HideLoadingSpinner();
				if (result.sucessful)
				{
					if (callback != null)
					{
						callback(eResponseCode.Success, result.hashtable);
					}
				}
				else if (callback != null)
				{
					callback(SparxAPI.CheckError(result.error.ToString()), null);
				}
			});
		}

		// Token: 0x06003AB2 RID: 15026 RVA: 0x001498BC File Offset: 0x00147ABC
		public void CancelQuestLine(int characterId, string lineId, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/quest/line/cancel");
			request.AddData("characterId", characterId);
			request.AddData("lineId", lineId);
			SparxAPI.ShowLoadingSpinner();
			this._api.Service(request, delegate(Response result)
			{
				SparxAPI.HideLoadingSpinner();
				if (result.sucessful)
				{
					callback(eResponseCode.Success, result.hashtable);
				}
				else
				{
					callback(SparxAPI.CheckError(result.error.ToString()), null);
				}
			});
		}

		// Token: 0x06003AB3 RID: 15027 RVA: 0x00149924 File Offset: 0x00147B24
		public void AddQuestLine(int characterId, string lineId, string forced, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/quest/line/add");
			request.AddData("characterId", characterId);
			request.AddData("lineId", lineId);
			request.AddData("forced", forced);
			SparxAPI.ShowLoadingSpinner();
			this._api.Service(request, delegate(Response result)
			{
				SparxAPI.HideLoadingSpinner();
				if (result.sucessful)
				{
					if (callback != null)
					{
						callback(eResponseCode.Success, result.hashtable);
					}
				}
				else if (callback != null)
				{
					callback(SparxAPI.CheckError(result.error.ToString()), null);
				}
			});
		}

		// Token: 0x06003AB4 RID: 15028 RVA: 0x00149998 File Offset: 0x00147B98
		public void CleanUpLineTasks(int characterId, string lineId, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/quest/line/cleanup");
			request.AddData("characterId", characterId);
			request.AddData("lineId", lineId);
			SparxAPI.ShowLoadingSpinner();
			this._api.Service(request, delegate(Response result)
			{
				SparxAPI.HideLoadingSpinner();
				if (result.sucessful)
				{
					if (callback != null)
					{
						callback(eResponseCode.Success, result.hashtable);
					}
				}
				else if (callback != null)
				{
					callback(SparxAPI.CheckError(result.error.ToString()), null);
				}
			});
		}

		// Token: 0x06003AB5 RID: 15029 RVA: 0x00149A00 File Offset: 0x00147C00
		public void CompleateTaskObjectives(int characterId, string lineId, string taskId, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/quest/task/objectives/complete");
			request.AddData("characterId", characterId);
			request.AddData("lineId", lineId);
			request.AddData("taskId", taskId);
			SparxAPI.ShowLoadingSpinner();
			this._api.Service(request, delegate(Response result)
			{
				SparxAPI.HideLoadingSpinner();
				if (result.sucessful)
				{
					if (callback != null)
					{
						callback(eResponseCode.Success, result.hashtable);
					}
				}
				else if (callback != null)
				{
					callback(SparxAPI.CheckError(result.error.ToString()), null);
				}
			});
		}

		// Token: 0x06003AB6 RID: 15030 RVA: 0x00149A74 File Offset: 0x00147C74
		public void JumpToQuestLine(int characterId, QuestLine questLine, Action<eResponseCode, Hashtable> callback)
		{
		}

		// Token: 0x06003AB7 RID: 15031 RVA: 0x00149A78 File Offset: 0x00147C78
		public void Refresh(int characterId, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/quest/refresh");
			request.AddData("characterId", characterId);
			SparxAPI.ShowLoadingSpinner();
			this._api.Service(request, delegate(Response result)
			{
				SparxAPI.HideLoadingSpinner();
				if (result.sucessful)
				{
					callback(eResponseCode.Success, result.hashtable);
				}
				else
				{
					callback(SparxAPI.CheckError(result.error.ToString()), null);
				}
			});
		}

		// Token: 0x040043E5 RID: 17381
		private EndPoint _api;

		// Token: 0x040043E6 RID: 17382
		public static readonly int QuestAPIVersion = 2;
	}
}
