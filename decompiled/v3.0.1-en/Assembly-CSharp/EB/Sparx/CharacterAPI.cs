using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020007DE RID: 2014
	public class CharacterAPI : SparxAPI
	{
		// Token: 0x06003A2D RID: 14893 RVA: 0x00146D80 File Offset: 0x00144F80
		public CharacterAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06003A2E RID: 14894 RVA: 0x00146D90 File Offset: 0x00144F90
		public void Create(Hashtable properties, Hashtable generalRecord, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/character/create");
			request.AddData("properties", properties);
			request.AddData("generalRecord", generalRecord);
			request.AddData("isManualStarterSpirit", 1);
			SparxAPI.ShowLoadingSpinner();
			this._api.Service(request, delegate(Response result)
			{
				SparxAPI.HideLoadingSpinner();
				if (result.sucessful)
				{
					callback(eResponseCode.Success, result.hashtable);
					return;
				}
				callback(SparxAPI.CheckError(result.error.ToString()), result.hashtable);
			});
		}

		// Token: 0x06003A2F RID: 14895 RVA: 0x00146E04 File Offset: 0x00145004
		public void Delete(int characterId, Action<eResponseCode> callback)
		{
			Request request = this._api.Post("/character/delete");
			request.AddData("characterId", characterId);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(eResponseCode.Success);
					return;
				}
				callback(SparxAPI.CheckError(result.error.ToString()));
			});
		}

		// Token: 0x06003A30 RID: 14896 RVA: 0x00146E5C File Offset: 0x0014505C
		public void GetAll(Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Get("/character/getAll");
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(eResponseCode.Success, result.hashtable);
					return;
				}
				callback(SparxAPI.CheckError(result.error.ToString()), null);
			});
		}

		// Token: 0x06003A31 RID: 14897 RVA: 0x00146EA0 File Offset: 0x001450A0
		public void Open(int characterId, bool blockUI, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/character/open");
			request.AddData("characterId", characterId);
			if (blockUI)
			{
				SparxAPI.ShowLoadingSpinner();
			}
			this._api.Service(request, delegate(Response result)
			{
				if (blockUI)
				{
					SparxAPI.HideLoadingSpinner();
				}
				if (result.sucessful)
				{
					callback(eResponseCode.Success, result.hashtable);
					return;
				}
				callback(SparxAPI.CheckError(result.error.ToString()), null);
			});
		}

		// Token: 0x06003A32 RID: 14898 RVA: 0x00146F0C File Offset: 0x0014510C
		public void RefillStamina(int characterId, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/character/refillStamina");
			request.AddData("characterId", characterId);
			SparxAPI.ShowLoadingSpinner();
			this._api.Service(request, delegate(Response result)
			{
				SparxAPI.HideLoadingSpinner();
				if (result.sucessful)
				{
					callback(eResponseCode.Success, result.hashtable);
					return;
				}
				callback(SparxAPI.CheckError(result.error.ToString()), null);
			});
		}

		// Token: 0x06003A33 RID: 14899 RVA: 0x00146F68 File Offset: 0x00145168
		public void Revive(int characterId, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/character/revive");
			request.AddData("characterId", characterId);
			SparxAPI.ShowLoadingSpinner();
			this._api.Service(request, delegate(Response result)
			{
				SparxAPI.HideLoadingSpinner();
				if (result.sucessful)
				{
					callback(eResponseCode.Success, result.hashtable);
					return;
				}
				callback(SparxAPI.CheckError(result.error.ToString()), null);
			});
		}

		// Token: 0x06003A34 RID: 14900 RVA: 0x00146FC4 File Offset: 0x001451C4
		public void SetStarterSpirit(int characterId, int starterSpiritId, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/character/setStarterSpirit");
			request.AddData("characterId", characterId);
			request.AddData("starterSpiritId", starterSpiritId);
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

		// Token: 0x06003A35 RID: 14901 RVA: 0x00147030 File Offset: 0x00145230
		public void UpdateAbilities(int characterId, Hashtable abilitiesRecord, Action<eResponseCode, Hashtable> callback)
		{
			CharacterRecord currentRecord = CharacterManager.Instance.CurrentCharacter;
			if (characterId != currentRecord.Id)
			{
				Debug.LogError("Cannot equip abilities on a character you are not currently playing", new object[0]);
				return;
			}
			Request request = this._api.Post("/character/updateAbilities");
			request.AddData("characterId", characterId);
			request.AddData("abilities", abilitiesRecord);
			SparxAPI.ShowLoadingSpinner();
			this._api.Service(request, delegate(Response response)
			{
				SparxAPI.HideLoadingSpinner();
				if (response.sucessful)
				{
					Hashtable hashtable = Dot.Object("record.stats.abilities", response.hashtable, new Hashtable());
					currentRecord.AbilitiesRecord.Load(hashtable);
					if (callback != null)
					{
						callback(eResponseCode.Success, hashtable);
					}
				}
				else if (callback != null)
				{
					callback(SparxAPI.CheckError(response.error.ToString()), null);
				}
			});
		}

		// Token: 0x06003A36 RID: 14902 RVA: 0x001470C8 File Offset: 0x001452C8
		public void DebugSetGold(int characterId, int gold)
		{
			Request request = this._api.Post("/character/debugSetGold");
			request.AddData("characterId", characterId);
			request.AddData("gold", gold);
			this._api.Service(request, delegate(Response result)
			{
				CharacterManager.Instance.CurrentCharacter.SparxCharacterData.ParseAndSetGold(result.hashtable);
			});
		}

		// Token: 0x06003A37 RID: 14903 RVA: 0x00147134 File Offset: 0x00145334
		public void DebugSetLevel(int characterId, int level, int xp, Action callback)
		{
			Request request = this._api.Post("/character/debugSetLevel");
			request.AddData("characterId", characterId);
			request.AddData("level", level);
			request.AddData("xp", xp);
			this._api.Service(request, delegate(Response result)
			{
				if (result.hashtable.ContainsKey("level"))
				{
					CharacterManager.Instance.CurrentCharacter.GeneralRecord.level = Dot.Integer("level", result.hashtable, 0);
					CharacterManager.Instance.CurrentCharacter.GeneralRecord.xp = Dot.Integer("xp", result.hashtable, 0);
				}
				callback();
			});
		}

		// Token: 0x06003A38 RID: 14904 RVA: 0x001471AC File Offset: 0x001453AC
		public void ChangeTitle(int characterId, string titleId, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/character/changeTitle");
			request.AddData("characterId", characterId);
			request.AddData("newTitleId", titleId);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful && result.hashtable.ContainsKey("newTitleId"))
				{
					string titleId2 = Dot.String("newTitleId", result.hashtable, string.Empty);
					CharacterManager.Instance.UpdateTitle(titleId2);
					callback(eResponseCode.Success, result.hashtable);
					return;
				}
				callback(SparxAPI.CheckError(result.error.ToString()), null);
			});
		}

		// Token: 0x06003A39 RID: 14905 RVA: 0x00147210 File Offset: 0x00145410
		public void ClearTitle(int characterId, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/character/clearTitle");
			request.AddData("characterId", characterId);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful && result.hashtable.ContainsKey("newTitleId"))
				{
					CharacterManager.Instance.UpdateTitle(string.Empty);
					callback(eResponseCode.Success, result.hashtable);
					return;
				}
				callback(SparxAPI.CheckError(result.error.ToString()), null);
			});
		}

		// Token: 0x06003A3A RID: 14906 RVA: 0x00147268 File Offset: 0x00145468
		public void Update(int characterId, Hashtable properties, bool blockUI, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/character/update");
			request.AddData("characterId", characterId);
			request.AddData("properties", properties);
			if (blockUI)
			{
				SparxAPI.ShowLoadingSpinner();
			}
			this._api.Service(request, delegate(Response result)
			{
				if (blockUI)
				{
					SparxAPI.HideLoadingSpinner();
				}
				if (result.sucessful)
				{
					callback(eResponseCode.Success, result.hashtable);
					return;
				}
				callback(SparxAPI.CheckError(result.error.ToString()), null);
			});
		}

		// Token: 0x040043C4 RID: 17348
		private EndPoint _api;

		// Token: 0x020007DF RID: 2015
		public enum eErrorCodes
		{
			// Token: 0x040043C7 RID: 17351
			Unknown = -1,
			// Token: 0x040043C8 RID: 17352
			InsufficientStamina = 1
		}
	}
}
