using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020007F0 RID: 2032
	public class LevelAPI : SparxAPI
	{
		// Token: 0x06003A93 RID: 14995 RVA: 0x00148E98 File Offset: 0x00147098
		public LevelAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06003A94 RID: 14996 RVA: 0x00148EA8 File Offset: 0x001470A8
		public void Get(int characterId, int dungeonId, ArrayList characters, Hashtable biData, bool fromTask, Action<eResponseCode, string, int, Hashtable, ArrayList, Hashtable> callback)
		{
			Request request = this._api.Post("/level/get");
			request.AddData("characterId", characterId);
			request.AddData("dungeonId", dungeonId);
			request.AddData("characters", characters);
			request.AddData("biData", biData);
			request.AddData("fromTask", fromTask);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					Hashtable hashtable = (Hashtable)result.hashtable["levelManifest"];
					if (hashtable.ContainsKey("lootLog"))
					{
						Hashtable obj = Dot.Object("lootLog", hashtable, new Hashtable());
						foreach (object obj2 in Dot.Array(Hub.Instance.LoginManager.LocalUserId.ToString(), obj, new ArrayList()))
						{
							string message = (string)obj2;
							DebugSystem.Log(message, LogType.Log);
						}
					}
					if (hashtable.ContainsKey("warnings"))
					{
						ArrayList arrayList = Dot.Array("warnings", hashtable, new ArrayList());
						foreach (object obj3 in arrayList)
						{
							string message2 = (string)obj3;
							Debug.LogWarning(message2, new object[0]);
						}
					}
					callback(eResponseCode.Success, (string)hashtable["levelToLoad"], Convert.ToInt32(hashtable["dungeonLevel"]), (Hashtable)result.hashtable["character"], (ArrayList)hashtable["sockets"], hashtable);
					return;
				}
				callback(SparxAPI.CheckError(result.error.ToString()), string.Empty, 0, null, null, null);
			});
		}

		// Token: 0x06003A95 RID: 14997 RVA: 0x00148F3C File Offset: 0x0014713C
		public void Fail(int characterId, int dungeonId, ArrayList newSpirits, ArrayList newItems, int gold, Action<eResponseCode> callback)
		{
			Request request = this._api.Post("/level/fail");
			request.AddData("characterId", characterId);
			request.AddData("acquiredGold", gold);
			request.AddData("acquiredItems", newItems);
			request.AddData("acquiredSpirits", newSpirits);
			SparxAPI.ShowLoadingSpinner();
			this._api.Service(request, delegate(Response result)
			{
				SparxAPI.HideLoadingSpinner();
				if (result.sucessful)
				{
					callback(eResponseCode.Success);
					return;
				}
				callback(SparxAPI.CheckError(result.error.ToString()));
			});
		}

		// Token: 0x06003A96 RID: 14998 RVA: 0x00148FC4 File Offset: 0x001471C4
		public void Complete(int characterId, int dungeonId, Hashtable properties, Hashtable equipment, Hashtable spirits, ArrayList newSpirits, ArrayList newItems, int xp, int gold, Hashtable biData, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/level/complete");
			request.AddData("characterId", characterId);
			request.AddData("gold", gold);
			request.AddData("xp", xp);
			request.AddData("equipment", equipment);
			request.AddData("spirits", spirits);
			request.AddData("dungeonId", dungeonId);
			request.AddData("acquiredItems", newItems);
			request.AddData("acquiredSpirits", newSpirits);
			request.AddData("properties", properties);
			request.AddData("biData", biData);
			SparxAPI.ShowLoadingSpinner();
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(eResponseCode.Success, result.hashtable);
				}
				else
				{
					callback(SparxAPI.CheckError(result.error.ToString()), null);
				}
				SparxAPI.HideLoadingSpinner();
			});
		}

		// Token: 0x040043DE RID: 17374
		private EndPoint _api;
	}
}
