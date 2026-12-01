using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020007E1 RID: 2017
	public class EquipmentAPI : SparxAPI
	{
		// Token: 0x06003A3F RID: 14911 RVA: 0x001473A4 File Offset: 0x001455A4
		public EquipmentAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06003A40 RID: 14912 RVA: 0x001473B4 File Offset: 0x001455B4
		public void PowerUp(int characterId, ItemInstance item, IEnumerable<ItemInstance> sacrifices, Action<eResponseCode, ItemInstance, long> callback)
		{
			CharacterRecord currentRecord = CharacterManager.Instance.CurrentCharacter;
			if (characterId != currentRecord.Id)
			{
				Debug.LogError("Cannot power up items on a character you are not currently playing", new object[0]);
				return;
			}
			Request request = this._api.Post("/equipment/powerUp");
			request.AddData("characterId", characterId);
			request.AddData("item", item.ToHashtable());
			ArrayList arrayList = new ArrayList();
			foreach (ItemInstance itemInstance in sacrifices)
			{
				arrayList.Add(itemInstance.ToHashtable());
			}
			request.AddData("sacrifices", arrayList);
			SparxAPI.ShowLoadingSpinner();
			this._api.Service(request, delegate(Response response)
			{
				SparxAPI.HideLoadingSpinner();
				if (response.sucessful)
				{
					Hashtable record = Dot.Object("record", response.hashtable, new Hashtable());
					currentRecord.EquipmentRecord.Load(record);
					Hashtable hashtable = Dot.Object("newItem", response.hashtable, new Hashtable());
					ItemInstance obj = currentRecord.EquipmentRecord.ItemFromHashtable(hashtable);
					callback(eResponseCode.Success, obj, currentRecord.SparxCharacterData.ParseAndSetGold(response.hashtable));
					return;
				}
				callback(SparxAPI.CheckError(response.error.ToString()), null, 0L);
			});
		}

		// Token: 0x06003A41 RID: 14913 RVA: 0x001474C0 File Offset: 0x001456C0
		public void Evolve(int characterId, ItemInstance item, IEnumerable<ItemInstance> ingredients, Action<eResponseCode, ItemInstance, long> callback)
		{
			CharacterRecord currentRecord = CharacterManager.Instance.CurrentCharacter;
			if (characterId != currentRecord.Id)
			{
				Debug.LogError("Cannot evolve items on a character you are not currently playing", new object[0]);
				return;
			}
			Request request = this._api.Post("/equipment/evolve");
			request.AddData("characterId", characterId);
			request.AddData("item", item.ToHashtable());
			ArrayList arrayList = new ArrayList();
			foreach (ItemInstance itemInstance in ingredients)
			{
				arrayList.Add(itemInstance.ToHashtable());
			}
			request.AddData("ingredients", arrayList);
			SparxAPI.ShowLoadingSpinner();
			this._api.Service(request, delegate(Response response)
			{
				SparxAPI.HideLoadingSpinner();
				if (response.sucessful)
				{
					Hashtable record = Dot.Object("record", response.hashtable, new Hashtable());
					currentRecord.EquipmentRecord.Load(record);
					callback(eResponseCode.Success, currentRecord.EquipmentRecord.ItemFromHashtable((Hashtable)response.hashtable["newItem"]), currentRecord.SparxCharacterData.ParseAndSetGold(response.hashtable));
					return;
				}
				callback(SparxAPI.CheckError(response.error.ToString()), null, 0L);
			});
		}

		// Token: 0x06003A42 RID: 14914 RVA: 0x001475CC File Offset: 0x001457CC
		public void MultiEvolve(int characterId, IEnumerable<ItemInstance> items, List<List<ItemInstance>> ingredients, Action<eResponseCode, IEnumerable<ItemInstance>, long> callback)
		{
			CharacterRecord currentRecord = CharacterManager.Instance.CurrentCharacter;
			if (characterId != currentRecord.Id)
			{
				Debug.LogError("Cannot evolve items on a character you are not currently playing", new object[0]);
				return;
			}
			Request request = this._api.Post("/equipment/multiEvolve");
			request.AddData("characterId", characterId);
			ArrayList arrayList = new ArrayList();
			foreach (ItemInstance itemInstance in items)
			{
				arrayList.Add(itemInstance.ToHashtable());
			}
			request.AddData("items", arrayList);
			ArrayList arrayList2 = new ArrayList();
			foreach (List<ItemInstance> list in ingredients)
			{
				ArrayList arrayList3 = new ArrayList();
				foreach (ItemInstance itemInstance2 in list)
				{
					arrayList3.Add(itemInstance2.ToHashtable());
				}
				arrayList2.Add(arrayList3);
			}
			request.AddData("ingredients", arrayList2);
			SparxAPI.ShowLoadingSpinner();
			this._api.Service(request, delegate(Response response)
			{
				SparxAPI.HideLoadingSpinner();
				if (response.sucessful)
				{
					Hashtable record = Dot.Object("record", response.hashtable, new Hashtable());
					currentRecord.EquipmentRecord.Load(record);
					ArrayList arrayList4 = Dot.Array("newItems", response.hashtable, new ArrayList());
					List<ItemInstance> list2 = new List<ItemInstance>();
					foreach (object obj in arrayList4)
					{
						Hashtable hashtable = (Hashtable)obj;
						list2.Add(currentRecord.EquipmentRecord.ItemFromHashtable(hashtable));
					}
					callback(eResponseCode.Success, list2, currentRecord.SparxCharacterData.ParseAndSetGold(response.hashtable));
					return;
				}
				callback(SparxAPI.CheckError(response.error.ToString()), null, 0L);
			});
		}

		// Token: 0x06003A43 RID: 14915 RVA: 0x00147794 File Offset: 0x00145994
		public void Salvage(int characterId, List<ItemInstance> items, Action<eResponseCode, List<GearInstance>> callback)
		{
			CharacterRecord currentRecord = CharacterManager.Instance.CurrentCharacter;
			if (characterId != currentRecord.Id)
			{
				Debug.LogError("Cannot salvage items on a character you are not currently playing", new object[0]);
				return;
			}
			Request request = this._api.Post("/equipment/salvage");
			request.AddData("characterId", characterId);
			ArrayList arrayList = new ArrayList();
			foreach (ItemInstance itemInstance in items)
			{
				arrayList.Add(itemInstance.ToHashtable());
			}
			request.AddData("items", arrayList);
			SparxAPI.ShowLoadingSpinner();
			this._api.Service(request, delegate(Response response)
			{
				SparxAPI.HideLoadingSpinner();
				if (response.sucessful)
				{
					currentRecord.EquipmentRecord.Load(Dot.Object("record", response.hashtable, new Hashtable()));
					ArrayList arrayList2 = Dot.Array("newItems", response.hashtable, new ArrayList());
					List<GearInstance> list = new List<GearInstance>();
					foreach (object obj in arrayList2)
					{
						Hashtable table = (Hashtable)obj;
						list.Add(ItemInstance.FromHashtable(table));
					}
					callback(eResponseCode.Success, list);
					return;
				}
				callback(SparxAPI.CheckError(response.error.ToString()), null);
			});
		}

		// Token: 0x06003A44 RID: 14916 RVA: 0x00147894 File Offset: 0x00145A94
		public void Sell(int characterId, List<ItemInstance> items, Action<eResponseCode, long> callback)
		{
			CharacterRecord currentRecord = CharacterManager.Instance.CurrentCharacter;
			if (characterId != currentRecord.Id)
			{
				Debug.LogError("Cannot sell items on a character you are not currently playing", new object[0]);
				return;
			}
			Request request = this._api.Post("/equipment/sell");
			long num = 0L;
			ArrayList arrayList = new ArrayList();
			foreach (ItemInstance itemInstance in items)
			{
				num += (long)itemInstance.SellValue;
				arrayList.Add(itemInstance.ToHashtable());
			}
			request.AddData("characterId", characterId);
			request.AddData("items", arrayList);
			Hashtable hashtableForUpdate = currentRecord.EquipmentRecord.GetHashtableForUpdate();
			if (hashtableForUpdate != null)
			{
				request.AddData("record", hashtableForUpdate);
			}
			SparxAPI.ShowLoadingSpinner();
			this._api.Service(request, delegate(Response response)
			{
				SparxAPI.HideLoadingSpinner();
				if (response.sucessful)
				{
					Hashtable record = Dot.Object("record", response.hashtable, new Hashtable());
					currentRecord.EquipmentRecord.Load(record);
					callback(eResponseCode.Success, currentRecord.SparxCharacterData.ParseAndSetGold(response.hashtable));
					return;
				}
				callback(SparxAPI.CheckError(response.error.ToString()), 0L);
			});
		}

		// Token: 0x06003A45 RID: 14917 RVA: 0x001479C8 File Offset: 0x00145BC8
		public void Update(int characterId, Hashtable itemRecord, Action<eResponseCode, Hashtable> callback = null, bool force = false)
		{
			CharacterRecord currentRecord = CharacterManager.Instance.CurrentCharacter;
			if (characterId != currentRecord.Id)
			{
				Debug.LogError("Cannot update equipment on a character you are not currently playing", new object[0]);
			}
			Request request = this._api.Post("/equipment/update");
			if (force)
			{
				request = this._api.Post("/equipment/forceUpdate");
			}
			request.AddData("characterId", characterId);
			request.AddData("record", itemRecord);
			this._api.Service(request, delegate(Response response)
			{
				if (response.sucessful)
				{
					Hashtable hashtable = Dot.Object("record", response.hashtable, new Hashtable());
					currentRecord.EquipmentRecord.Load(hashtable);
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

		// Token: 0x06003A46 RID: 14918 RVA: 0x00147A74 File Offset: 0x00145C74
		public void BuySlots(int characterId, Action<eResponseCode, int, int> callback)
		{
			CharacterRecord currentRecord = CharacterManager.Instance.CurrentCharacter;
			if (characterId != currentRecord.Id)
			{
				Debug.LogError("Cannot buy item slots on a character you are not currently playing", new object[0]);
				return;
			}
			Request request = this._api.Post("/equipment/buySlots");
			request.AddData("characterId", characterId);
			SparxAPI.ShowLoadingSpinner();
			this._api.Service(request, delegate(Response response)
			{
				SparxAPI.HideLoadingSpinner();
				if (response.sucessful)
				{
					int num = Dot.Integer("maxItems", response.hashtable, currentRecord.EquipmentRecord.maxItems);
					int num2 = Dot.Integer("hardCurrency", response.hashtable, ProfileManager.Instance.HardCurrency);
					currentRecord.EquipmentRecord.maxItems = num;
					ProfileManager.Instance.HardCurrency = num2;
					DebugSystem.Log("Item slots: " + num, LogType.Log);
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

		// Token: 0x040043CA RID: 17354
		private EndPoint _api;

		// Token: 0x040043CB RID: 17355
		private Data _data;
	}
}
