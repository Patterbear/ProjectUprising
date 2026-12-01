using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x0200053A RID: 1338
	public class InventoryManager : SubSystem
	{
		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x06002354 RID: 9044 RVA: 0x00091278 File Offset: 0x0008F478
		private Hashtable _inventory
		{
			get
			{
				return (this._overrides.Count <= 0 && !this.ForceOverride) ? this._data : this._overrides;
			}
		}

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x06002355 RID: 9045 RVA: 0x000912A8 File Offset: 0x0008F4A8
		public bool IsOverriden
		{
			get
			{
				return this._overrides.Count > 0 || this.ForceOverride;
			}
		}

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x06002356 RID: 9046 RVA: 0x000912C4 File Offset: 0x0008F4C4
		public int OverrideCount
		{
			get
			{
				return this._overrides.Count;
			}
		}

		// Token: 0x06002357 RID: 9047 RVA: 0x000912D4 File Offset: 0x0008F4D4
		public string GetOverrideItem(int index)
		{
			if (index < this._overrideKeys.Count)
			{
				return this._overrideKeys[index];
			}
			Debug.LogWarning("Warning: index out of range, returning empty string", new object[0]);
			return string.Empty;
		}

		// Token: 0x06002358 RID: 9048 RVA: 0x0009130C File Offset: 0x0008F50C
		public override void Initialize(Config config)
		{
			this._config = config.InventoryConfig;
			if (this._config.Listener == null)
			{
				throw new ArgumentNullException("Must provide a valid inventory listener");
			}
			this._api = new InventoryAPI(base.Hub.ApiEndPoint);
			this._used = new Hashtable();
			this._data = new Hashtable();
			this._overrides = new Hashtable();
			this._overrideKeys = new List<string>();
			this.ForceOverride = false;
			this.EverythingFree = false;
		}

		// Token: 0x06002359 RID: 9049 RVA: 0x00091390 File Offset: 0x0008F590
		public override void Connect()
		{
			base.State = SubSystemState.Connecting;
			Hashtable hashtable = Dot.Object("inventory", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this.OnSync(0, null, hashtable);
			}
			else
			{
				this.Sync();
			}
		}

		// Token: 0x0600235A RID: 9050 RVA: 0x000913DC File Offset: 0x0008F5DC
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x0600235B RID: 9051 RVA: 0x000913E0 File Offset: 0x0008F5E0
		public void Override(Hashtable items)
		{
			this._overrides = this.SafeNames(items);
		}

		// Token: 0x0600235C RID: 9052 RVA: 0x000913F0 File Offset: 0x0008F5F0
		public void ClearOverride()
		{
			this._overrides.Clear();
			this._overrideKeys.Clear();
			this.ForceOverride = false;
			this.EverythingFree = false;
		}

		// Token: 0x0600235D RID: 9053 RVA: 0x00091424 File Offset: 0x0008F624
		public void AddOverride(string name, int count)
		{
			name = this.SafeName(name);
			this._overrides[name] = count;
			this.AddOverrideKey(name);
		}

		// Token: 0x0600235E RID: 9054 RVA: 0x00091454 File Offset: 0x0008F654
		public void AddOverrideKey(string key)
		{
			this._overrideKeys.Add(key);
		}

		// Token: 0x0600235F RID: 9055 RVA: 0x00091464 File Offset: 0x0008F664
		public void ClearOverrideKeys()
		{
			this._overrideKeys.Clear();
		}

		// Token: 0x06002360 RID: 9056 RVA: 0x00091474 File Offset: 0x0008F674
		public void SinglePlayerClearUsedInventory()
		{
			this._used.Clear();
		}

		// Token: 0x06002361 RID: 9057 RVA: 0x00091484 File Offset: 0x0008F684
		public bool IsEmpty()
		{
			if (this.EverythingFree)
			{
				return false;
			}
			foreach (object obj in this._inventory.Keys)
			{
				string item = (string)obj;
				if (this.GetCount(item) > 0)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002362 RID: 9058 RVA: 0x00091518 File Offset: 0x0008F718
		public int GetCount(string item)
		{
			item = this.SafeName(item);
			int num = Dot.Integer(item, this._inventory, 0);
			int num2 = Dot.Integer(item, this._used, 0);
			return Mathf.Max(0, num - num2);
		}

		// Token: 0x06002363 RID: 9059 RVA: 0x00091554 File Offset: 0x0008F754
		public int AddItem(string item, int quantity)
		{
			Hashtable items = new Hashtable
			{
				{
					item,
					quantity
				}
			};
			return this.AddItems(items);
		}

		// Token: 0x06002364 RID: 9060 RVA: 0x00091580 File Offset: 0x0008F780
		public int UseItem(string item, int quantity)
		{
			Hashtable items = new Hashtable
			{
				{
					item,
					quantity
				}
			};
			return this.UseItems(items);
		}

		// Token: 0x06002365 RID: 9061 RVA: 0x000915AC File Offset: 0x0008F7AC
		public int UseItems(Hashtable items)
		{
			items = this.SafeNames(items);
			return this._api.Use(items, new Action<int, string, Hashtable>(this.OnSync));
		}

		// Token: 0x06002366 RID: 9062 RVA: 0x000915D0 File Offset: 0x0008F7D0
		public bool UseInGame(string item, int quantity)
		{
			item = this.SafeName(item);
			if (this.GetCount(item) >= quantity)
			{
				int num = Dot.Integer(item, this._used, 0);
				num += quantity;
				this._used[item] = num;
				if (base.Hub.GameManager != null && base.Hub.GameManager.Game != null)
				{
					base.Hub.GameManager.Game.SendGameCommand(0U, "use", new Hashtable
					{
						{
							item,
							quantity
						}
					});
				}
				return true;
			}
			return false;
		}

		// Token: 0x06002367 RID: 9063 RVA: 0x00091670 File Offset: 0x0008F870
		public int AddItems(Hashtable items)
		{
			items = this.SafeNames(items);
			return this._api.Add(items, new Action<int, string, Hashtable>(this.OnAdd));
		}

		// Token: 0x06002368 RID: 9064 RVA: 0x00091694 File Offset: 0x0008F894
		public int PurchaseItems(Hashtable items, int cost)
		{
			items = this.SafeNames(items);
			if (cost > 0)
			{
				return this._api.Purchase(items, cost, new Action<int, string, Hashtable>(this.OnPurchase));
			}
			return this._api.Add(items, new Action<int, string, Hashtable>(this.OnAdd));
		}

		// Token: 0x06002369 RID: 9065 RVA: 0x000916E4 File Offset: 0x0008F8E4
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (InventoryManager.<>f__switch$map12 == null)
				{
					InventoryManager.<>f__switch$map12 = new Dictionary<string, int>(2)
					{
						{
							"update",
							0
						},
						{
							"sync",
							1
						}
					};
				}
				int num;
				if (InventoryManager.<>f__switch$map12.TryGetValue(text, out num))
				{
					if (num != 0)
					{
						if (num == 1)
						{
							Debug.Log("recieved sync notification", new object[0]);
							this.Sync();
						}
					}
					else
					{
						Hashtable items = new Hashtable();
						ArrayList arrayList = payload as ArrayList;
						if (arrayList != null)
						{
							foreach (object update in arrayList)
							{
								this.OnUpdate(update, ref items);
							}
						}
						else
						{
							this.OnUpdate(payload, ref items);
						}
						this._config.Listener.OnInventoryUpdated(items);
					}
				}
			}
		}

		// Token: 0x0600236A RID: 9066 RVA: 0x0009180C File Offset: 0x0008FA0C
		private void OnUpdate(object update, ref Hashtable newItems)
		{
			if (newItems == null)
			{
				newItems = new Hashtable();
			}
			string text = Dot.String("item", update, string.Empty);
			int num = Dot.Integer("quantity", update, -1);
			if (string.IsNullOrEmpty(text))
			{
				Debug.LogError("Invalid item name ({0})", new object[]
				{
					text
				});
				return;
			}
			if (num < 0)
			{
				Debug.LogError("Invalid quantity ({0}) for item {1}", new object[]
				{
					num,
					text
				});
				return;
			}
			string key = this.SafeName(text);
			this._data[key] = num;
			newItems[key] = num;
		}

		// Token: 0x0600236B RID: 9067 RVA: 0x000918B4 File Offset: 0x0008FAB4
		public int Sync()
		{
			return this._api.Sync(new Action<int, string, Hashtable>(this.OnSync));
		}

		// Token: 0x0600236C RID: 9068 RVA: 0x000918D0 File Offset: 0x0008FAD0
		public Coroutine Wait(int requestId)
		{
			return this._api.Wait(requestId);
		}

		// Token: 0x0600236D RID: 9069 RVA: 0x000918E0 File Offset: 0x0008FAE0
		private void OnPurchase(int transId, string err, Hashtable data)
		{
			if (err == "nsf")
			{
				this._config.Listener.OnInventoryPurchaseFailed(transId);
				return;
			}
			if (!string.IsNullOrEmpty(err))
			{
				base.State = SubSystemState.Error;
				return;
			}
			foreach (object obj in data)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				this._inventory[this.SafeName(dictionaryEntry.Key.ToString())] = dictionaryEntry.Value;
			}
			this._config.Listener.OnInventoryItemsAdded(transId, data);
		}

		// Token: 0x0600236E RID: 9070 RVA: 0x000919B0 File Offset: 0x0008FBB0
		private void OnAdd(int transId, string err, Hashtable data)
		{
			if (!string.IsNullOrEmpty(err))
			{
				base.State = SubSystemState.Error;
				return;
			}
			foreach (object obj in data)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				this._inventory[this.SafeName(dictionaryEntry.Key.ToString())] = dictionaryEntry.Value;
			}
			this._config.Listener.OnInventoryItemsAdded(transId, data);
		}

		// Token: 0x0600236F RID: 9071 RVA: 0x00091A5C File Offset: 0x0008FC5C
		private void OnSync(int transId, string err, Hashtable data)
		{
			if (string.IsNullOrEmpty(err))
			{
				Debug.LogWarning("SparxInventoryManager > OnSync", new object[0]);
				base.State = SubSystemState.Connected;
				if (data == null)
				{
					Debug.LogWarning("SparxInventoryManager > data is null", new object[0]);
					this._data = new Hashtable();
					if (this._config.StartingInventory.Count > 0)
					{
						Debug.Log("SparxInventoryManager > OnSync > initializing inventory", new object[0]);
						this.AddItems(this._config.StartingInventory);
					}
				}
				else
				{
					string text = "SparxInventoryManager > OnSync > data.Count is " + data.Count;
					foreach (object obj in data)
					{
						DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
						string text2 = text;
						text = string.Concat(new string[]
						{
							text2,
							"\nSparxInventoryManager > OnSync > Entry: ",
							dictionaryEntry.Key.ToString(),
							" : ",
							dictionaryEntry.Value.ToString()
						});
					}
					Debug.Log(text, new object[0]);
					this._data = this.SafeNames(data);
				}
				if (base.Hub.GameManager != null && base.Hub.GameManager.Game == null)
				{
					this._used.Clear();
				}
				this._config.Listener.OnInventorySynced(transId);
				return;
			}
			if (err == "nsf")
			{
				return;
			}
			base.FatalError(err);
		}

		// Token: 0x06002370 RID: 9072 RVA: 0x00091C0C File Offset: 0x0008FE0C
		public string SafeName(string src)
		{
			return StringUtil.SafeKey(src);
		}

		// Token: 0x06002371 RID: 9073 RVA: 0x00091C14 File Offset: 0x0008FE14
		private Hashtable SafeNames(Hashtable src)
		{
			Hashtable hashtable = new Hashtable();
			foreach (object obj in src)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				hashtable[this.SafeName(dictionaryEntry.Key.ToString())] = dictionaryEntry.Value;
			}
			return hashtable;
		}

		// Token: 0x04001626 RID: 5670
		private InventoryConfig _config;

		// Token: 0x04001627 RID: 5671
		private InventoryAPI _api;

		// Token: 0x04001628 RID: 5672
		private Hashtable _data;

		// Token: 0x04001629 RID: 5673
		private Hashtable _used;

		// Token: 0x0400162A RID: 5674
		private Hashtable _overrides;

		// Token: 0x0400162B RID: 5675
		public bool ForceOverride;

		// Token: 0x0400162C RID: 5676
		public bool EverythingFree;

		// Token: 0x0400162D RID: 5677
		private List<string> _overrideKeys;
	}
}
