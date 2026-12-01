using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace EB.Sparx
{
	// Token: 0x02000537 RID: 1335
	public class GameStoreManager : AutoRefreshingManager
	{
		// Token: 0x0600231D RID: 8989 RVA: 0x0008FD74 File Offset: 0x0008DF74
		public GameStoreManager() : base("gamestore", GameStoreAPI.GameStoreAPIVersion)
		{
		}

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x0600231E RID: 8990 RVA: 0x0008FDEC File Offset: 0x0008DFEC
		public Dictionary<string, GameStoreReceipt> GameStoreReceipts
		{
			get
			{
				return this._gameStoreReceipts;
			}
		}

		// Token: 0x0600231F RID: 8991 RVA: 0x0008FDF4 File Offset: 0x0008DFF4
		private void RegisterFactory(string itemCategory, IGameStoreItemFactory factory)
		{
			this._itemFactories.Add(itemCategory, factory);
		}

		// Token: 0x06002320 RID: 8992 RVA: 0x0008FE04 File Offset: 0x0008E004
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (GameStoreManager.<>f__switch$map11 == null)
				{
					GameStoreManager.<>f__switch$map11 = new Dictionary<string, int>(2)
					{
						{
							"partialrefresh",
							0
						},
						{
							"receiptsrefresh",
							1
						}
					};
				}
				int num;
				if (GameStoreManager.<>f__switch$map11.TryGetValue(text, out num))
				{
					if (num == 0)
					{
						Hashtable data = payload as Hashtable;
						AutoRefreshingUpdate update = new AutoRefreshingUpdate(data);
						this.OnPartialUpdateGameStoreData(update);
						return;
					}
					if (num == 1)
					{
						Hashtable data2 = payload as Hashtable;
						this.UpdateGameStoreReceipts(data2);
						return;
					}
				}
			}
			base.Async(message, payload);
		}

		// Token: 0x06002321 RID: 8993 RVA: 0x0008FEB4 File Offset: 0x0008E0B4
		public bool UseInventoryMaxCaps()
		{
			return this.inventoryConfig.UseInventoryMax;
		}

		// Token: 0x06002322 RID: 8994 RVA: 0x0008FEC4 File Offset: 0x0008E0C4
		public List<GameStoreItem> GetAllItems()
		{
			List<GameStoreItem> list = new List<GameStoreItem>();
			foreach (GameStoreItem item in this._items)
			{
				list.Add(item);
			}
			return list;
		}

		// Token: 0x06002323 RID: 8995 RVA: 0x0008FF34 File Offset: 0x0008E134
		public bool HasGiftEntitlement(List<string> giftTypes)
		{
			HashSet<string> hashSet = new HashSet<string>();
			for (int i = 0; i < giftTypes.Count; i++)
			{
				GamestoreGiftType gamestoreGiftType = null;
				if (!this._giftTypes.TryGetValue(giftTypes[i], out gamestoreGiftType))
				{
					return false;
				}
				for (int j = 0; j < gamestoreGiftType.Entitlements.Count; j++)
				{
					hashSet.Add(gamestoreGiftType.Entitlements[j]);
				}
			}
			return hashSet.Count == 0 || Hub.Instance.GameEntitlementsManager.HasEntitlements(hashSet.ToList<string>());
		}

		// Token: 0x06002324 RID: 8996 RVA: 0x0008FFCC File Offset: 0x0008E1CC
		public List<GameStoreItem> GetGiftableItems(List<string> types = null)
		{
			List<GameStoreItem> list = new List<GameStoreItem>();
			foreach (GameStoreItem gameStoreItem in this._items)
			{
				if (gameStoreItem.GiftTypes.Count > 0)
				{
					if (types == null || types.Count == 0)
					{
						list.Add(gameStoreItem);
					}
					else
					{
						IEnumerable<string> source = gameStoreItem.GiftTypes.Intersect(types);
						if (source.Count<string>() > 0)
						{
							list.Add(gameStoreItem);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06002325 RID: 8997 RVA: 0x00090080 File Offset: 0x0008E280
		public List<string> GetAllCategories()
		{
			return new List<string>(this._categoryLists.Keys);
		}

		// Token: 0x06002326 RID: 8998 RVA: 0x00090094 File Offset: 0x0008E294
		public List<GameStoreItem> GetItemsForCategory(string category)
		{
			List<GameStoreItem> list = new List<GameStoreItem>();
			try
			{
				foreach (GameStoreItem item in this._categoryLists[category])
				{
					list.Add(item);
				}
			}
			catch (KeyNotFoundException)
			{
			}
			return list;
		}

		// Token: 0x06002327 RID: 8999 RVA: 0x0009012C File Offset: 0x0008E32C
		public GameStoreItem GetItem(string itemID)
		{
			foreach (GameStoreItem gameStoreItem in this._items)
			{
				if (gameStoreItem.Name == itemID)
				{
					return gameStoreItem;
				}
			}
			return null;
		}

		// Token: 0x06002328 RID: 9000 RVA: 0x000901A8 File Offset: 0x0008E3A8
		public void BuyItem(GameStoreBuyOrder buyOrder, Action<string, List<RedeemerItem>> cb, bool translateNSF = true, bool autoUse = false)
		{
			GameStoreBuyOrder[] buyOrders = new GameStoreBuyOrder[]
			{
				buyOrder
			};
			this.InternalBuyItems(buyOrders, autoUse, translateNSF, cb);
		}

		// Token: 0x06002329 RID: 9001 RVA: 0x000901CC File Offset: 0x0008E3CC
		public void BuyItems(GameStoreBuyOrder[] buyOrders, Action<string, List<RedeemerItem>> cb, bool translateNSF = true)
		{
			this.InternalBuyItems(buyOrders, false, translateNSF, cb);
		}

		// Token: 0x0600232A RID: 9002 RVA: 0x000901D8 File Offset: 0x0008E3D8
		public void BuyAndUseItem(GameStoreBuyOrder buyOrder, Action<string, List<RedeemerItem>> cb, bool translateNSF = true)
		{
			GameStoreBuyOrder[] buyOrders = new GameStoreBuyOrder[]
			{
				buyOrder
			};
			this.InternalBuyItems(buyOrders, true, translateNSF, cb);
		}

		// Token: 0x0600232B RID: 9003 RVA: 0x000901FC File Offset: 0x0008E3FC
		public void BuyAndUseItems(GameStoreBuyOrder[] buyOrders, Action<string, List<RedeemerItem>> cb, bool translateNSF = true)
		{
			this.InternalBuyItems(buyOrders, true, translateNSF, cb);
		}

		// Token: 0x0600232C RID: 9004 RVA: 0x00090208 File Offset: 0x0008E408
		private void InternalBuyItems(GameStoreBuyOrder[] buyOrders, bool autoUseItems, bool translateNSF, Action<string, List<RedeemerItem>> cb)
		{
			if (this._insideBuyTransaction)
			{
				string text = "GameStore: nested buy transactions are not allowed. Group your buy orders into one transaction.";
				Debug.LogError(text, new object[0]);
				cb(text, null);
			}
			else
			{
				this._insideBuyTransaction = true;
				this._api.BuyItems(buyOrders, autoUseItems, translateNSF, delegate(string err, Hashtable data)
				{
					try
					{
						if (this != null && cb != null)
						{
							cb(err, this.ParseResults(data));
						}
					}
					finally
					{
						if (this != null)
						{
							this._insideBuyTransaction = false;
						}
					}
				});
			}
		}

		// Token: 0x0600232D RID: 9005 RVA: 0x0009027C File Offset: 0x0008E47C
		public void GiftItem(GameStoreBuyOrder buyOrder, List<Id> giftToIds, Action<string, List<RedeemerItem>, List<Id>> cb, bool translateNSF = true)
		{
			GameStoreBuyOrder[] buyOrders = new GameStoreBuyOrder[]
			{
				buyOrder
			};
			this.GiftItems(buyOrders, giftToIds, cb, translateNSF);
		}

		// Token: 0x0600232E RID: 9006 RVA: 0x000902A0 File Offset: 0x0008E4A0
		public void GiftItems(GameStoreBuyOrder[] buyOrders, List<Id> giftToIds, Action<string, List<RedeemerItem>, List<Id>> cb, bool translateNSF = true)
		{
			this._api.GiftItems(buyOrders, giftToIds, translateNSF, delegate(string err, Hashtable data)
			{
				List<Id> list = new List<Id>();
				if (err != null)
				{
					ArrayList arrayList = Dot.Array("invalidIds", data, Dot.EmptyArray);
					foreach (object value in arrayList)
					{
						list.Add(new Id(value));
					}
				}
				cb(err, this.ParseResults(data), list);
			});
		}

		// Token: 0x0600232F RID: 9007 RVA: 0x000902DC File Offset: 0x0008E4DC
		public void SellItem(GameStoreSellOrder sellOrder, Action<string, List<RedeemerItem>> cb)
		{
			GameStoreSellOrder[] sellOrders = new GameStoreSellOrder[]
			{
				sellOrder
			};
			this.SellItems(sellOrders, cb);
		}

		// Token: 0x06002330 RID: 9008 RVA: 0x000902FC File Offset: 0x0008E4FC
		public void SellItems(GameStoreSellOrder[] sellOrders, Action<string, List<RedeemerItem>> cb)
		{
			this._api.SellItems(sellOrders, delegate(string err, Hashtable data)
			{
				cb(err, this.ParseResults(data));
			});
		}

		// Token: 0x06002331 RID: 9009 RVA: 0x00090338 File Offset: 0x0008E538
		public void UseItem(GameStoreItem item, Hashtable context, Action<string, List<RedeemerItem>> cb)
		{
			GameStoreUseOrder[] items = new GameStoreUseOrder[]
			{
				new GameStoreUseOrder(item)
			};
			this.UseItems(items, context, cb);
		}

		// Token: 0x06002332 RID: 9010 RVA: 0x00090360 File Offset: 0x0008E560
		public void UseItems(GameStoreItem[] items, Hashtable context, Action<string, List<RedeemerItem>> cb)
		{
			if (this._insideBuyTransaction)
			{
				string text = "GameStore: using an item within a buy transaction is not allowed. Either flag the item(s) as auto-use or call the BuyAndUse() API.";
				Debug.LogError(text, new object[0]);
				cb(text, null);
			}
			else
			{
				GameStoreUseOrder[] array = new GameStoreUseOrder[items.Length];
				for (int i = 0; i < items.Length; i++)
				{
					array[i] = new GameStoreUseOrder(items[i]);
				}
				this.UseItems(array, context, cb);
			}
		}

		// Token: 0x06002333 RID: 9011 RVA: 0x000903C8 File Offset: 0x0008E5C8
		public void UseItems(GameStoreUseOrder[] items, Hashtable context, Action<string, List<RedeemerItem>> cb)
		{
			if (this._insideBuyTransaction)
			{
				string text = "GameStore: using an item within a buy transaction is not allowed. Either flag the item(s) as auto-use or call the BuyAndUse() API.";
				Debug.LogError(text, new object[0]);
				cb(text, null);
			}
			else
			{
				this._api.UseItems(items, context, delegate(string err, Hashtable data)
				{
					cb(err, this.ParseResults(data));
				});
			}
		}

		// Token: 0x06002334 RID: 9012 RVA: 0x00090434 File Offset: 0x0008E634
		public override void OnData(Hashtable data, Action<bool> cb)
		{
			bool obj = this.OnGameStoreData(data);
			cb(obj);
		}

		// Token: 0x06002335 RID: 9013 RVA: 0x00090450 File Offset: 0x0008E650
		private bool OnGameStoreData(Hashtable data)
		{
			string defaultCDN = Dot.String("cdn", data, null);
			Hashtable hashtable = Dot.Object("giftTypes", data, null);
			if (hashtable != null)
			{
				foreach (object obj in hashtable)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					GamestoreGiftType value = new GamestoreGiftType((Hashtable)dictionaryEntry.Value);
					this._giftTypes[dictionaryEntry.Key.ToString()] = value;
				}
			}
			this._tags = Dot.List<GameStoreTag>("tags", data, new List<GameStoreTag>(), false);
			Dictionary<string, List<GameStoreItem>> dictionary = new Dictionary<string, List<GameStoreItem>>();
			string versionId = Dot.String("version_id", data, string.Empty);
			List<GameStoreItem> list = new List<GameStoreItem>();
			bool flag = Dot.Is<ArrayList>("items", data);
			if (flag)
			{
				ArrayList itemsData = Dot.Array("items", data, Dot.EmptyArray);
				this.AddItemsFromList(list, dictionary, itemsData, defaultCDN, null, null, null);
			}
			else
			{
				Hashtable hashtable2 = Dot.Object("items", data, Dot.EmptyObject);
				Hashtable setIdMap = Dot.Object("setIdMap", data, Dot.EmptyObject);
				foreach (object obj2 in hashtable2.Keys)
				{
					string text = (string)obj2;
					ArrayList itemsData2 = Dot.Array(text, hashtable2, Dot.EmptyArray);
					this.AddItemsFromList(list, dictionary, itemsData2, defaultCDN, setIdMap, versionId, text);
				}
			}
			this._items = list;
			this._categoryLists = dictionary;
			Hashtable hashtable3 = Dot.Object("inventory_config", data, null);
			if (hashtable3 != null)
			{
				this.inventoryConfig = new InventoryServerConfig(hashtable3);
			}
			return true;
		}

		// Token: 0x06002336 RID: 9014 RVA: 0x00090650 File Offset: 0x0008E850
		private bool OnPartialUpdateGameStoreData(AutoRefreshingUpdate update)
		{
			string checkHash = update.CheckHash;
			Hashtable obj = Dot.Object("gamestore", update.Data, Dot.EmptyObject);
			if (string.IsNullOrEmpty(checkHash) || string.IsNullOrEmpty(base.CheckHash))
			{
				Debug.LogError("Missing Curr/NextHash", new object[0]);
				return false;
			}
			string defaultCDN = Dot.String("cdn", obj, null);
			this._tags = Dot.List<GameStoreTag>("tags", obj, new List<GameStoreTag>(), false);
			Dictionary<string, List<GameStoreItem>> categoryLists = this._categoryLists;
			string versionId = Dot.String("version_id", obj, string.Empty);
			List<GameStoreItem> list = new List<GameStoreItem>();
			Hashtable hashtable = Dot.Object("items", obj, Dot.EmptyObject);
			Hashtable setIdMap = Dot.Object("setIdMap", obj, Dot.EmptyObject);
			if (string.IsNullOrEmpty(base.CheckHash))
			{
				return false;
			}
			int num = base.CheckHash.IndexOf("^");
			int num2 = checkHash.IndexOf("^");
			if (num < 0 || num2 < 0)
			{
				Debug.LogError("Error in partial update, version seperator not found.", new object[0]);
				return false;
			}
			string a = base.CheckHash.Substring(0, num);
			string text = checkHash.Substring(0, num2);
			if (a != text)
			{
				Debug.LogError("Different version, skipping: " + checkHash + " CURR: " + base.CheckHash, new object[0]);
				return false;
			}
			string[] array = base.CheckHash.Substring(num + 2).Split(new char[]
			{
				'.'
			});
			string[] array2 = checkHash.Substring(num2 + 2).Split(new char[]
			{
				'.'
			});
			string text2 = text + "^";
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (string text3 in array2)
			{
				string[] array4 = text3.Split(new char[]
				{
					'|'
				});
				if (array4.Length < 2)
				{
					Debug.LogError("Error, hash is missing category delimiter", new object[0]);
					return false;
				}
				string key = array4[0];
				string text4 = string.Empty;
				text4 = text4 + "." + text3;
				dictionary[key] = text4;
			}
			List<string> list2 = new List<string>();
			foreach (string text5 in array)
			{
				string[] array6 = text5.Split(new char[]
				{
					'|'
				});
				if (array6.Length < 2)
				{
					Debug.LogError("Error, hash is missing category delimiter", new object[0]);
					return false;
				}
				string text6 = array6[0];
				if (hashtable.ContainsKey(text6) && dictionary.ContainsKey(text6))
				{
					if (!list2.Contains(text6))
					{
						list2.Add(text6);
						text2 += dictionary[text6];
					}
				}
				else
				{
					text2 = text2 + "." + text5;
				}
			}
			if (text2 == base.CheckHash)
			{
				Debug.LogError("FINAL HASH EQUAL!", new object[0]);
				return false;
			}
			foreach (string key2 in list2)
			{
				categoryLists.Remove(key2);
			}
			foreach (List<GameStoreItem> collection in categoryLists.Values)
			{
				list.AddRange(collection);
			}
			foreach (string text7 in list2)
			{
				ArrayList itemsData = Dot.Array(text7, hashtable, Dot.EmptyArray);
				this.AddItemsFromList(list, categoryLists, itemsData, defaultCDN, setIdMap, versionId, text7);
			}
			this._items = list;
			this._categoryLists = categoryLists;
			base.CheckHash = text2;
			base.TriggerDataChanged();
			return true;
		}

		// Token: 0x06002337 RID: 9015 RVA: 0x00090AA0 File Offset: 0x0008ECA0
		private void AddItemsFromList(List<GameStoreItem> toFillItems, Dictionary<string, List<GameStoreItem>> toFillCategories, ArrayList itemsData, string defaultCDN, Hashtable setIdMap, string versionId, string category)
		{
			foreach (object obj in itemsData)
			{
				Hashtable hashtable = (Hashtable)obj;
				string cdn = Dot.String("cdn", hashtable, defaultCDN);
				string text = string.IsNullOrEmpty(category) ? Dot.String("category", hashtable, string.Empty) : category;
				IGameStoreItemFactory defaultFactory;
				if (!this._itemFactories.TryGetValue(text, out defaultFactory))
				{
					defaultFactory = this._defaultFactory;
				}
				GameStoreItem gameStoreItem = defaultFactory.CreateInstance(cdn, this._tags, hashtable, versionId, text);
				if (gameStoreItem.IsValid)
				{
					foreach (GameStorePricing gameStorePricing in gameStoreItem.Pricings)
					{
						gameStorePricing.VersionID = gameStoreItem.VersionID;
						if (setIdMap != null)
						{
							string setID = string.Empty;
							if (setIdMap.ContainsKey(gameStorePricing.SetID))
							{
								setID = (string)setIdMap[gameStorePricing.SetID];
								gameStorePricing.SetID = setID;
							}
							else
							{
								Debug.LogError(string.Concat(new string[]
								{
									"DID NOT FIND SET ID: ",
									gameStorePricing.SetID,
									" for ",
									gameStoreItem.Name,
									" pricing_id: ",
									gameStorePricing.PricingID
								}), new object[0]);
							}
						}
					}
					toFillItems.Add(gameStoreItem);
					try
					{
						toFillCategories[gameStoreItem.Category].Add(gameStoreItem);
					}
					catch (KeyNotFoundException)
					{
						List<GameStoreItem> list = new List<GameStoreItem>();
						list.Add(gameStoreItem);
						toFillCategories.Add(gameStoreItem.Category, list);
					}
				}
			}
		}

		// Token: 0x06002338 RID: 9016 RVA: 0x00090CC4 File Offset: 0x0008EEC4
		private List<RedeemerItem> ParseResults(Hashtable data)
		{
			List<RedeemerItem> list = Dot.List<RedeemerItem>("redeemers", data, null, false);
			if (list == null)
			{
				list = new List<RedeemerItem>();
				RedeemerItem redeemerItem = new RedeemerItem(data);
				if (redeemerItem.IsValid)
				{
					list.Add(redeemerItem);
				}
			}
			return list;
		}

		// Token: 0x06002339 RID: 9017 RVA: 0x00090D08 File Offset: 0x0008EF08
		private void UpdateGameStoreReceipts(Hashtable data = null)
		{
			if (data != null)
			{
				Dictionary<string, GameStoreReceipt> dictionary = Dot.Dictionary<string, GameStoreReceipt>(null, data, null);
				if (dictionary != null)
				{
					this._gameStoreReceipts = dictionary;
				}
				else
				{
					this._gameStoreReceipts = new Dictionary<string, GameStoreReceipt>();
				}
			}
		}

		// Token: 0x0600233A RID: 9018 RVA: 0x00090D44 File Offset: 0x0008EF44
		public override void Initialize(Config config)
		{
			base.Initialize(config);
			this._api = new GameStoreAPI(base.Hub.ApiEndPoint);
			this._config = config.GameStoreConfig;
			base.Hub.URLManager.Register("/gamestore/gift/:uid", delegate(URLRequest req)
			{
				long @long = req.GetLong("uid", 0L);
				if (this._config.JumpToGift != null && @long > 0L)
				{
					this._config.JumpToGift(@long);
				}
			}, null);
		}

		// Token: 0x0600233B RID: 9019 RVA: 0x00090D9C File Offset: 0x0008EF9C
		public override void Connect()
		{
			Hashtable data = Dot.Object("gamestore_receipts", base.Hub.LoginManager.LoginData, null);
			this.UpdateGameStoreReceipts(data);
			base.Connect();
		}

		// Token: 0x0600233C RID: 9020 RVA: 0x00090DD4 File Offset: 0x0008EFD4
		public override void Disconnect(bool isLogout)
		{
			this._insideBuyTransaction = false;
		}

		// Token: 0x04001612 RID: 5650
		private GameStoreAPI _api;

		// Token: 0x04001613 RID: 5651
		private GameStoreConfig _config;

		// Token: 0x04001614 RID: 5652
		private InventoryServerConfig inventoryConfig = new InventoryServerConfig(null);

		// Token: 0x04001615 RID: 5653
		private List<GameStoreItem> _items = new List<GameStoreItem>();

		// Token: 0x04001616 RID: 5654
		private List<GameStoreTag> _tags = new List<GameStoreTag>();

		// Token: 0x04001617 RID: 5655
		private Dictionary<string, GameStoreReceipt> _gameStoreReceipts = new Dictionary<string, GameStoreReceipt>();

		// Token: 0x04001618 RID: 5656
		private Dictionary<string, GamestoreGiftType> _giftTypes = new Dictionary<string, GamestoreGiftType>();

		// Token: 0x04001619 RID: 5657
		private Dictionary<string, List<GameStoreItem>> _categoryLists = new Dictionary<string, List<GameStoreItem>>();

		// Token: 0x0400161A RID: 5658
		private Dictionary<string, IGameStoreItemFactory> _itemFactories = new Dictionary<string, IGameStoreItemFactory>();

		// Token: 0x0400161B RID: 5659
		private IGameStoreItemFactory _defaultFactory = new DefaultGameStoreItemFactory();

		// Token: 0x0400161C RID: 5660
		private bool _insideBuyTransaction;
	}
}
