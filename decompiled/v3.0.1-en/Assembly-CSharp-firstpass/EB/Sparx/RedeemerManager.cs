using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x0200059A RID: 1434
	public class RedeemerManager : SubSystem, Updatable
	{
		// Token: 0x0600277F RID: 10111 RVA: 0x000A0C30 File Offset: 0x0009EE30
		public static List<RedeemerItem> InterpolateRedeemers(List<RedeemerItem> minList, List<RedeemerItem> maxList, float t, int valueMultiple = 1)
		{
			if (minList.Count == 0 && maxList.Count > 0)
			{
				minList = new List<RedeemerItem>(maxList);
				for (int i = 0; i < minList.Count; i++)
				{
					minList[i].SetQuanity(0);
				}
			}
			t = Mathf.Min(1f, t);
			t = Mathf.Max(0f, t);
			List<RedeemerItem> list = new List<RedeemerItem>();
			for (int j = 0; j < minList.Count; j++)
			{
				for (int k = 0; k < maxList.Count; k++)
				{
					if (minList[j].Type == maxList[k].Type && minList[j].Data == maxList[k].Data)
					{
						int num = maxList[k].Quantity - minList[j].Quantity;
						int num2 = Mathf.CeilToInt((float)minList[j].Quantity + (float)num * t);
						num2 = Mathf.CeilToInt((float)num2 / (float)valueMultiple) * valueMultiple;
						num2 = Mathf.Max(minList[j].Quantity, num2);
						if (num2 > 0)
						{
							RedeemerItem item = new RedeemerItem(minList[j].Type, minList[j].Data, num2, null);
							list.Add(item);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06002780 RID: 10112 RVA: 0x000A0DA0 File Offset: 0x0009EFA0
		public static List<RedeemerItem> InterpolateRedeemers(List<RedeemerItem> minList, List<RedeemerItem> maxList, int minScaler, int maxScaler, int scalerValue, int valueMultiple = 1)
		{
			if (minScaler == maxScaler)
			{
				return minList;
			}
			if (scalerValue <= minScaler)
			{
				return minList;
			}
			if (scalerValue >= maxScaler)
			{
				return maxList;
			}
			int num = maxScaler - minScaler;
			if (num <= 0)
			{
				return minList;
			}
			float t = (float)(scalerValue - minScaler) / (float)num;
			return RedeemerManager.InterpolateRedeemers(minList, maxList, t, valueMultiple);
		}

		// Token: 0x06002781 RID: 10113 RVA: 0x000A0DEC File Offset: 0x0009EFEC
		public void AddRedeemerTranslator(IRedeemerTranslator translator)
		{
			foreach (IRedeemerDisplayMapping redeemerDisplayMapping in translator.DisplayMappings)
			{
				if (redeemerDisplayMapping.IsValid)
				{
					RedeemerManager.RedeemerTypeDisplayMapper redeemerTypeDisplayMapper = null;
					if (!this.TypeTexterMappers.TryGetValue(redeemerDisplayMapping.Type, out redeemerTypeDisplayMapper))
					{
						redeemerTypeDisplayMapper = new RedeemerManager.RedeemerTypeDisplayMapper();
						this.TypeTexterMappers.Add(redeemerDisplayMapping.Type, redeemerTypeDisplayMapper);
					}
					if (redeemerTypeDisplayMapper != null)
					{
						if (redeemerDisplayMapping.UseForAllData)
						{
							redeemerTypeDisplayMapper.Global = redeemerDisplayMapping;
						}
						else
						{
							redeemerTypeDisplayMapper.DataMappings[redeemerDisplayMapping.Data] = redeemerDisplayMapping;
						}
					}
				}
			}
		}

		// Token: 0x06002782 RID: 10114 RVA: 0x000A0EB8 File Offset: 0x0009F0B8
		public bool VerifySpend(List<RedeemerItem> items)
		{
			bool result = true;
			if (items != null)
			{
				foreach (RedeemerItem redeemerItem in items)
				{
					if (redeemerItem != null)
					{
						string type = redeemerItem.Type;
						if (type != null)
						{
							if (RedeemerManager.<>f__switch$map25 == null)
							{
								RedeemerManager.<>f__switch$map25 = new Dictionary<string, int>(4)
								{
									{
										"gs",
										0
									},
									{
										"inv",
										0
									},
									{
										"chest",
										0
									},
									{
										"res",
										1
									}
								};
							}
							int num;
							if (RedeemerManager.<>f__switch$map25.TryGetValue(type, out num))
							{
								if (num != 0)
								{
									if (num == 1)
									{
										if (Hub.Instance.ResourcesManager.GetAmount(redeemerItem.Data) < (long)redeemerItem.Quantity)
										{
											result = false;
										}
									}
								}
								else if (Hub.Instance.InventoryManager.GetCount(redeemerItem.Data) < redeemerItem.Quantity)
								{
									result = false;
								}
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06002783 RID: 10115 RVA: 0x000A0FFC File Offset: 0x0009F1FC
		public string GetTextureName(RedeemerItem item, string tag = null)
		{
			string result = string.Empty;
			RedeemerManager.RedeemerTypeDisplayMapper redeemerTypeDisplayMapper = null;
			if (this.TypeTexterMappers.TryGetValue(item.Type, out redeemerTypeDisplayMapper))
			{
				IRedeemerDisplayMapping redeemerDisplayMapping = null;
				if (!redeemerTypeDisplayMapper.DataMappings.TryGetValue(item.Data, out redeemerDisplayMapping) && redeemerTypeDisplayMapper.UseGlobal)
				{
					redeemerDisplayMapping = redeemerTypeDisplayMapper.Global;
				}
				if (redeemerDisplayMapping != null)
				{
					result = redeemerDisplayMapping.GetTexture(item, tag);
				}
			}
			return result;
		}

		// Token: 0x06002784 RID: 10116 RVA: 0x000A1068 File Offset: 0x0009F268
		public Color GetQuantityTextColour(RedeemerItem item)
		{
			Color result = Color.white;
			RedeemerManager.RedeemerTypeDisplayMapper redeemerTypeDisplayMapper = null;
			if (this.TypeTexterMappers.TryGetValue(item.Type, out redeemerTypeDisplayMapper))
			{
				IRedeemerDisplayMapping redeemerDisplayMapping = null;
				if (!redeemerTypeDisplayMapper.DataMappings.TryGetValue(item.Data, out redeemerDisplayMapping) && redeemerTypeDisplayMapper.UseGlobal)
				{
					redeemerDisplayMapping = redeemerTypeDisplayMapper.Global;
				}
				if (redeemerDisplayMapping != null)
				{
					result = redeemerDisplayMapping.GetQuantityColour(item);
				}
			}
			return result;
		}

		// Token: 0x06002785 RID: 10117 RVA: 0x000A10D0 File Offset: 0x0009F2D0
		public Color GetBackgroundColour(RedeemerItem item)
		{
			Color result = Color.white;
			RedeemerManager.RedeemerTypeDisplayMapper redeemerTypeDisplayMapper = null;
			if (this.TypeTexterMappers.TryGetValue(item.Type, out redeemerTypeDisplayMapper))
			{
				IRedeemerDisplayMapping redeemerDisplayMapping = null;
				if (!redeemerTypeDisplayMapper.DataMappings.TryGetValue(item.Data, out redeemerDisplayMapping) && redeemerTypeDisplayMapper.UseGlobal)
				{
					redeemerDisplayMapping = redeemerTypeDisplayMapper.Global;
				}
				if (redeemerDisplayMapping != null)
				{
					result = redeemerDisplayMapping.GetBackgroundColour(item);
				}
			}
			return result;
		}

		// Token: 0x06002786 RID: 10118 RVA: 0x000A1138 File Offset: 0x0009F338
		public string GetLabel(RedeemerItem item)
		{
			string result = string.Empty;
			RedeemerManager.RedeemerTypeDisplayMapper redeemerTypeDisplayMapper = null;
			if (this.TypeTexterMappers.TryGetValue(item.Type, out redeemerTypeDisplayMapper))
			{
				IRedeemerDisplayMapping redeemerDisplayMapping = null;
				if (!redeemerTypeDisplayMapper.DataMappings.TryGetValue(item.Data, out redeemerDisplayMapping) && redeemerTypeDisplayMapper.UseGlobal)
				{
					redeemerDisplayMapping = redeemerTypeDisplayMapper.Global;
				}
				if (redeemerDisplayMapping != null)
				{
					result = redeemerDisplayMapping.GetLabel(item);
				}
			}
			return result;
		}

		// Token: 0x06002787 RID: 10119 RVA: 0x000A11A0 File Offset: 0x0009F3A0
		public string GetDescription(RedeemerItem item)
		{
			string result = string.Empty;
			RedeemerManager.RedeemerTypeDisplayMapper redeemerTypeDisplayMapper = null;
			if (this.TypeTexterMappers.TryGetValue(item.Type, out redeemerTypeDisplayMapper))
			{
				IRedeemerDisplayMapping redeemerDisplayMapping = null;
				if (!redeemerTypeDisplayMapper.DataMappings.TryGetValue(item.Data, out redeemerDisplayMapping) && redeemerTypeDisplayMapper.UseGlobal)
				{
					redeemerDisplayMapping = redeemerTypeDisplayMapper.Global;
				}
				if (redeemerDisplayMapping != null)
				{
					result = redeemerDisplayMapping.GetDescription(item);
				}
			}
			return result;
		}

		// Token: 0x06002788 RID: 10120 RVA: 0x000A1208 File Offset: 0x0009F408
		public string GetToolTip(RedeemerItem item)
		{
			string result = string.Empty;
			RedeemerManager.RedeemerTypeDisplayMapper redeemerTypeDisplayMapper = null;
			if (this.TypeTexterMappers.TryGetValue(item.Type, out redeemerTypeDisplayMapper))
			{
				IRedeemerDisplayMapping redeemerDisplayMapping = null;
				if (!redeemerTypeDisplayMapper.DataMappings.TryGetValue(item.Data, out redeemerDisplayMapping) && redeemerTypeDisplayMapper.UseGlobal)
				{
					redeemerDisplayMapping = redeemerTypeDisplayMapper.Global;
				}
				if (redeemerDisplayMapping != null)
				{
					result = redeemerDisplayMapping.GetTooltip(item);
				}
			}
			return result;
		}

		// Token: 0x06002789 RID: 10121 RVA: 0x000A1270 File Offset: 0x0009F470
		public string GetNSFErrorMessage(RedeemerItem item)
		{
			string result = "ID_UI_NSF_COMMON";
			RedeemerManager.RedeemerTypeDisplayMapper redeemerTypeDisplayMapper = null;
			if (this.TypeTexterMappers.TryGetValue(item.Type, out redeemerTypeDisplayMapper))
			{
				IRedeemerDisplayMapping redeemerDisplayMapping = null;
				if (!redeemerTypeDisplayMapper.DataMappings.TryGetValue(item.Data, out redeemerDisplayMapping) && redeemerTypeDisplayMapper.UseGlobal)
				{
					redeemerDisplayMapping = redeemerTypeDisplayMapper.Global;
				}
				if (redeemerDisplayMapping != null)
				{
					result = redeemerDisplayMapping.GetNSFErrorMessage(item);
				}
			}
			return result;
		}

		// Token: 0x0600278A RID: 10122 RVA: 0x000A12D8 File Offset: 0x0009F4D8
		public bool DoVerifyRedeem(RedeemerItem item)
		{
			bool result = true;
			RedeemerManager.RedeemerTypeDisplayMapper redeemerTypeDisplayMapper = null;
			if (this.TypeTexterMappers.TryGetValue(item.Type, out redeemerTypeDisplayMapper))
			{
				IRedeemerDisplayMapping redeemerDisplayMapping = null;
				if (!redeemerTypeDisplayMapper.DataMappings.TryGetValue(item.Data, out redeemerDisplayMapping))
				{
					redeemerDisplayMapping = redeemerTypeDisplayMapper.Global;
				}
				if (redeemerDisplayMapping != null)
				{
					result = redeemerDisplayMapping.DoVerifyRedeem(item);
				}
			}
			return result;
		}

		// Token: 0x0600278B RID: 10123 RVA: 0x000A1334 File Offset: 0x0009F534
		public long GetCurrentTotal(RedeemerItem item)
		{
			long result = -1L;
			RedeemerManager.RedeemerTypeDisplayMapper redeemerTypeDisplayMapper = null;
			if (this.TypeTexterMappers.TryGetValue(item.Type, out redeemerTypeDisplayMapper))
			{
				IRedeemerDisplayMapping redeemerDisplayMapping = null;
				if (!redeemerTypeDisplayMapper.DataMappings.TryGetValue(item.Data, out redeemerDisplayMapping))
				{
					redeemerDisplayMapping = redeemerTypeDisplayMapper.Global;
				}
				if (redeemerDisplayMapping != null)
				{
					result = redeemerDisplayMapping.GetCurrentTotal(item);
				}
			}
			return result;
		}

		// Token: 0x0600278C RID: 10124 RVA: 0x000A1390 File Offset: 0x0009F590
		public long GetMaxQuantity(RedeemerItem item)
		{
			long result = -1L;
			RedeemerManager.RedeemerTypeDisplayMapper redeemerTypeDisplayMapper = null;
			if (this.TypeTexterMappers.TryGetValue(item.Type, out redeemerTypeDisplayMapper))
			{
				IRedeemerDisplayMapping redeemerDisplayMapping = null;
				if (!redeemerTypeDisplayMapper.DataMappings.TryGetValue(item.Data, out redeemerDisplayMapping))
				{
					redeemerDisplayMapping = redeemerTypeDisplayMapper.Global;
				}
				if (redeemerDisplayMapping != null)
				{
					result = redeemerDisplayMapping.GetMaxQuantity(item);
				}
			}
			return result;
		}

		// Token: 0x0600278D RID: 10125 RVA: 0x000A13EC File Offset: 0x0009F5EC
		public void Refresh(Action<bool> cb)
		{
			this.API.Refresh(this.CheckHash, delegate(string err, List<ServerRedeemerTranslation> translations, string updatedCheckHash, int nextRefresh)
			{
				if (!string.IsNullOrEmpty(err))
				{
					cb(false);
				}
				else
				{
					this.NextRefresh = nextRefresh;
					if (this.CheckHash == updatedCheckHash)
					{
						cb(false);
					}
					else
					{
						this.OnServerTranslations(translations);
						this.CheckHash = updatedCheckHash;
						cb(true);
					}
				}
			});
		}

		// Token: 0x0600278E RID: 10126 RVA: 0x000A142C File Offset: 0x0009F62C
		private void OnServerTranslations(List<ServerRedeemerTranslation> translations)
		{
			if (translations != null && translations.Count > 0)
			{
				this.ServerRedeemerTranslator = new ServerRedeemerTranslator(translations);
				this.AddRedeemerTranslator(this.ServerRedeemerTranslator);
			}
		}

		// Token: 0x0600278F RID: 10127 RVA: 0x000A1464 File Offset: 0x0009F664
		public override string ToString()
		{
			string empty = string.Empty;
			return empty + "ServerTranslations:" + ((this.ServerRedeemerTranslator == null) ? "None" : this.ServerRedeemerTranslator.ToString());
		}

		// Token: 0x06002790 RID: 10128 RVA: 0x000A14A4 File Offset: 0x0009F6A4
		public override void Initialize(Config config)
		{
			this.Config = config.RedeemerConfig;
			this.API = new RedeemerAPI(base.Hub.ApiEndPoint);
			this.AddRedeemerTranslator(new GachaRedeemerTranslator(this.Config.GachaFallbackTokenTexture));
		}

		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x06002791 RID: 10129 RVA: 0x000A14EC File Offset: 0x0009F6EC
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002792 RID: 10130 RVA: 0x000A14F0 File Offset: 0x0009F6F0
		public override void Connect()
		{
			Hashtable hashtable = Dot.Object("redeemers", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this.API.OnRedeemerData(hashtable, delegate(List<ServerRedeemerTranslation> translations, string updatedCheckHash, int nextRefresh)
				{
					this.OnServerTranslations(translations);
					this.CheckHash = updatedCheckHash;
					this.NextRefresh = nextRefresh;
					base.State = SubSystemState.Connected;
				});
			}
			else
			{
				this.Refresh(delegate(bool updated)
				{
					base.State = SubSystemState.Connected;
				});
			}
		}

		// Token: 0x06002793 RID: 10131 RVA: 0x000A1550 File Offset: 0x0009F750
		public void Update()
		{
			if (this.NextRefresh != -1 && Time.Now > this.NextRefresh)
			{
				this.API.Refresh(this.CheckHash, delegate(string err, List<ServerRedeemerTranslation> translations, string updatedCheckHash, int nextRefresh)
				{
					this.OnServerTranslations(translations);
					this.CheckHash = updatedCheckHash;
					this.NextRefresh = nextRefresh;
				});
			}
		}

		// Token: 0x06002794 RID: 10132 RVA: 0x000A158C File Offset: 0x0009F78C
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x06002795 RID: 10133 RVA: 0x000A1590 File Offset: 0x0009F790
		public RedeemerItem CreateOrFind(Hashtable source)
		{
			string type;
			string data;
			int quantity;
			RedeemerItem.ParseBasicData(source, out type, out data, out quantity);
			int hashCode = RedeemerItem.GetHashCode(type, data, quantity);
			RedeemerItem redeemerItem;
			if (this.redeemerDict.TryGetValue(hashCode, out redeemerItem))
			{
				return redeemerItem;
			}
			redeemerItem = new RedeemerItem(type, data, quantity, source);
			this.redeemerDict[hashCode] = redeemerItem;
			return redeemerItem;
		}

		// Token: 0x06002796 RID: 10134 RVA: 0x000A15E4 File Offset: 0x0009F7E4
		public List<RedeemerItem> CreateOrFind(string name, Hashtable dataHash, List<RedeemerItem> defaultValue)
		{
			ArrayList arrayList = Dot.Array(name, dataHash, null);
			if (arrayList == null)
			{
				return defaultValue;
			}
			List<RedeemerItem> list = new List<RedeemerItem>();
			foreach (object obj in arrayList)
			{
				if (obj != null)
				{
					Hashtable hashtable = obj as Hashtable;
					if (hashtable != null)
					{
						list.Add(this.CreateOrFind(hashtable));
					}
				}
			}
			return list;
		}

		// Token: 0x06002797 RID: 10135 RVA: 0x000A1680 File Offset: 0x0009F880
		public void DebugAddRedeemers(string type, string data, int amount, Action<string> cb)
		{
			RedeemerItem item = new RedeemerItem(type, data, amount, null);
			this.API.DebugAddRedeemers(item, delegate(string err)
			{
				cb(err);
			});
		}

		// Token: 0x04001847 RID: 6215
		private RedeemerConfig Config = new RedeemerConfig();

		// Token: 0x04001848 RID: 6216
		private RedeemerAPI API;

		// Token: 0x04001849 RID: 6217
		private string CheckHash = string.Empty;

		// Token: 0x0400184A RID: 6218
		private int NextRefresh = -1;

		// Token: 0x0400184B RID: 6219
		private ServerRedeemerTranslator ServerRedeemerTranslator;

		// Token: 0x0400184C RID: 6220
		private Dictionary<int, RedeemerItem> redeemerDict = new Dictionary<int, RedeemerItem>();

		// Token: 0x0400184D RID: 6221
		private Dictionary<string, RedeemerManager.RedeemerTypeDisplayMapper> TypeTexterMappers = new Dictionary<string, RedeemerManager.RedeemerTypeDisplayMapper>();

		// Token: 0x0200059B RID: 1435
		private class RedeemerTypeDisplayMapper
		{
			// Token: 0x17000663 RID: 1635
			// (get) Token: 0x0600279C RID: 10140 RVA: 0x000A1718 File Offset: 0x0009F918
			public bool UseGlobal
			{
				get
				{
					return this.Global != null;
				}
			}

			// Token: 0x0400184F RID: 6223
			public Dictionary<string, IRedeemerDisplayMapping> DataMappings = new Dictionary<string, IRedeemerDisplayMapping>();

			// Token: 0x04001850 RID: 6224
			public IRedeemerDisplayMapping Global;
		}
	}
}
