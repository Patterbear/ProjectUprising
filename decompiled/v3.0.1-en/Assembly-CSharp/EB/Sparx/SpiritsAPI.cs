using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020007F8 RID: 2040
	public class SpiritsAPI : SparxAPI
	{
		// Token: 0x06003AC2 RID: 15042 RVA: 0x00149CEC File Offset: 0x00147EEC
		public SpiritsAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06003AC3 RID: 15043 RVA: 0x00149CFC File Offset: 0x00147EFC
		public void PowerUp(int characterId, SpiritInstance spirit, IEnumerable<SpiritInstance> sacrifices, Action<eResponseCode, SpiritInstance, SpiritInstance, long> callback)
		{
			CharacterRecord currentRecord = CharacterManager.Instance.CurrentCharacter;
			if (characterId != currentRecord.Id)
			{
				Debug.LogError("Cannot power up spirits on a character you are not currently playing", new object[0]);
				return;
			}
			Request request = this._api.Post("/spirits/powerUp");
			request.AddData("characterId", characterId);
			request.AddData("spirit", spirit.ToHashtable());
			ArrayList arrayList = new ArrayList();
			foreach (SpiritInstance spiritInstance in sacrifices)
			{
				arrayList.Add(spiritInstance.ToHashtable());
			}
			request.AddData("sacrifices", arrayList);
			SparxAPI.ShowLoadingSpinner();
			this._api.Service(request, delegate(Response response)
			{
				SparxAPI.HideLoadingSpinner();
				if (response.sucessful)
				{
					SpiritInstance obj = new SpiritInstance(spirit);
					Hashtable record = Dot.Object("record", response.hashtable, new Hashtable());
					currentRecord.SpiritsRecord.Load(record);
					Hashtable table = Dot.Object("newSpirit", response.hashtable, new Hashtable());
					SpiritInstance obj2 = SpiritInstance.FromHashtable(table, spirit);
					callback(eResponseCode.Success, obj2, obj, currentRecord.SparxCharacterData.ParseAndSetGold(response.hashtable));
					return;
				}
				callback(SparxAPI.CheckError(response.error.ToString()), null, null, 0L);
			});
		}

		// Token: 0x06003AC4 RID: 15044 RVA: 0x00149E18 File Offset: 0x00148018
		public void Evolve(int characterId, SpiritInstance spirit, IEnumerable<SpiritInstance> ingredients, IEnumerable<ItemInstance> items, Action<eResponseCode, SpiritInstance, long> callback)
		{
			CharacterRecord currentRecord = CharacterManager.Instance.CurrentCharacter;
			if (characterId != currentRecord.Id)
			{
				Debug.LogError("Cannot evolve spirits on a character you are not currently playing", new object[0]);
				return;
			}
			Request request = this._api.Post("/spirits/evolve");
			request.AddData("characterId", characterId);
			request.AddData("spirit", spirit.ToHashtable());
			ArrayList arrayList = new ArrayList();
			foreach (SpiritInstance spiritInstance in ingredients)
			{
				arrayList.Add(spiritInstance.ToHashtable());
			}
			request.AddData("ingredients", arrayList);
			ArrayList arrayList2 = new ArrayList();
			foreach (ItemInstance itemInstance in items)
			{
				arrayList2.Add(itemInstance.ToHashtable());
			}
			request.AddData("items", arrayList2);
			SparxAPI.ShowLoadingSpinner();
			this._api.Service(request, delegate(Response response)
			{
				SparxAPI.HideLoadingSpinner();
				if (response.sucessful)
				{
					currentRecord.SpiritsRecord.Load(Dot.Object("record", response.hashtable, new Hashtable()));
					currentRecord.EquipmentRecord.Load(Dot.Object("equipment", response.hashtable, new Hashtable()));
					callback(eResponseCode.Success, SpiritInstance.FromHashtable((Hashtable)response.hashtable["newSpirit"], null), currentRecord.SparxCharacterData.ParseAndSetGold(response.hashtable));
					return;
				}
				callback(SparxAPI.CheckError(response.error.ToString()), null, 0L);
			});
		}

		// Token: 0x06003AC5 RID: 15045 RVA: 0x00149F94 File Offset: 0x00148194
		public void Sell(int characterId, List<SpiritInstance> spirits, Action<eResponseCode, long> callback)
		{
			CharacterRecord currentRecord = CharacterManager.Instance.CurrentCharacter;
			if (characterId != currentRecord.Id)
			{
				Debug.LogError("Cannot sell spirits on a character you are not currently playing", new object[0]);
				return;
			}
			Request request = this._api.Post("/spirits/sell");
			long num = 0L;
			ArrayList arrayList = new ArrayList();
			foreach (SpiritInstance spiritInstance in spirits)
			{
				num += (long)spiritInstance.SellValue;
				arrayList.Add(spiritInstance.ToHashtable());
			}
			request.AddData("characterId", characterId);
			request.AddData("spirits", arrayList);
			SparxAPI.ShowLoadingSpinner();
			this._api.Service(request, delegate(Response response)
			{
				SparxAPI.HideLoadingSpinner();
				if (response.sucessful)
				{
					Hashtable record = Dot.Object("record", response.hashtable, new Hashtable());
					currentRecord.SpiritsRecord.Load(record);
					callback(eResponseCode.Success, currentRecord.SparxCharacterData.ParseAndSetGold(response.hashtable));
					return;
				}
				callback(SparxAPI.CheckError(response.error.ToString()), 0L);
			});
		}

		// Token: 0x06003AC6 RID: 15046 RVA: 0x0014A0A0 File Offset: 0x001482A0
		public void Update(int characterId, Hashtable spiritRecord, Action<eResponseCode, Hashtable> callback = null, bool force = false)
		{
			CharacterRecord currentRecord = CharacterManager.Instance.CurrentCharacter;
			if (characterId != currentRecord.Id)
			{
				Debug.LogError("Cannot update spirits on a character you are not currently playing", new object[0]);
				return;
			}
			Request request = this._api.Post("/spirits/update");
			if (force)
			{
				request = this._api.Post("/spirits/forceUpdate");
			}
			request.AddData("characterId", characterId);
			request.AddData("record", spiritRecord);
			this._api.Service(request, delegate(Response response)
			{
				if (response.sucessful)
				{
					Hashtable hashtable = Dot.Object("record", response.hashtable, new Hashtable());
					currentRecord.SpiritsRecord.Load(hashtable);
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

		// Token: 0x06003AC7 RID: 15047 RVA: 0x0014A14C File Offset: 0x0014834C
		public void BuySlots(int characterId, Action<eResponseCode, int, int> callback = null)
		{
			CharacterRecord currentRecord = CharacterManager.Instance.CurrentCharacter;
			if (characterId != currentRecord.Id)
			{
				Debug.LogError("Cannot buy spirit slots on a character you are not currently playing", new object[0]);
				return;
			}
			Request request = this._api.Post("/spirits/buySlots");
			request.AddData("characterId", characterId);
			SparxAPI.ShowLoadingSpinner();
			this._api.Service(request, delegate(Response response)
			{
				SparxAPI.HideLoadingSpinner();
				if (response.sucessful)
				{
					int num = Dot.Integer("maxSpirits", response.hashtable, 20);
					int num2 = Dot.Integer("hardCurrency", response.hashtable, ProfileManager.Instance.HardCurrency);
					currentRecord.SpiritsRecord.maxSpirits = num;
					ProfileManager.Instance.HardCurrency = num2;
					DebugSystem.Log("Spirit slots: " + num, LogType.Log);
					DebugSystem.Log("Hard currency: " + num2, LogType.Log);
					if (callback != null)
					{
						callback(eResponseCode.Success, num, num2);
					}
				}
				else if (callback != null)
				{
					callback(SparxAPI.CheckError(response.error.ToString()), 0, 0);
				}
			});
		}

		// Token: 0x040044A0 RID: 17568
		private EndPoint _api;

		// Token: 0x040044A1 RID: 17569
		private Data _data;
	}
}
