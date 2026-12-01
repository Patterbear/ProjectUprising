using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000527 RID: 1319
	public class GachaManager : AutoRefreshingManager
	{
		// Token: 0x0600229A RID: 8858 RVA: 0x0008D2A8 File Offset: 0x0008B4A8
		public GachaManager() : base("gacha", GachaAPI.GachaAPIVersion)
		{
		}

		// Token: 0x14000035 RID: 53
		// (add) Token: 0x0600229B RID: 8859 RVA: 0x0008D2FC File Offset: 0x0008B4FC
		// (remove) Token: 0x0600229C RID: 8860 RVA: 0x0008D318 File Offset: 0x0008B518
		public event Action<List<string>> GroupsChanged;

		// Token: 0x14000036 RID: 54
		// (add) Token: 0x0600229D RID: 8861 RVA: 0x0008D334 File Offset: 0x0008B534
		// (remove) Token: 0x0600229E RID: 8862 RVA: 0x0008D350 File Offset: 0x0008B550
		public event Action<Dictionary<string, int>> TokensChanged;

		// Token: 0x14000037 RID: 55
		// (add) Token: 0x0600229F RID: 8863 RVA: 0x0008D36C File Offset: 0x0008B56C
		// (remove) Token: 0x060022A0 RID: 8864 RVA: 0x0008D388 File Offset: 0x0008B588
		public event Action<Dictionary<string, int>> FragmentsChanged;

		// Token: 0x14000038 RID: 56
		// (add) Token: 0x060022A1 RID: 8865 RVA: 0x0008D3A4 File Offset: 0x0008B5A4
		// (remove) Token: 0x060022A2 RID: 8866 RVA: 0x0008D3C0 File Offset: 0x0008B5C0
		public event Action<List<GachaBox>> FreeTimesChanged;

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x060022A3 RID: 8867 RVA: 0x0008D3DC File Offset: 0x0008B5DC
		// (set) Token: 0x060022A4 RID: 8868 RVA: 0x0008D3E4 File Offset: 0x0008B5E4
		public int MaxCombinedSpins { get; private set; }

		// Token: 0x060022A5 RID: 8869 RVA: 0x0008D3F0 File Offset: 0x0008B5F0
		public override void Connect()
		{
			this._sets.Clear();
			this._categories.Clear();
			this._tokens.Clear();
			this._fragments.Clear();
			base.Connect();
		}

		// Token: 0x060022A6 RID: 8870 RVA: 0x0008D430 File Offset: 0x0008B630
		public override void Disconnect(bool isLogout)
		{
			base.Disconnect(isLogout);
			this._sets.Clear();
			this._categories.Clear();
			this._tokens.Clear();
			this._fragments.Clear();
		}

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x060022A7 RID: 8871 RVA: 0x0008D470 File Offset: 0x0008B670
		public int TotalTokens
		{
			get
			{
				int num = 0;
				foreach (KeyValuePair<string, GachaSet> keyValuePair in this._sets)
				{
					if (keyValuePair.Value != null)
					{
						foreach (GachaBox gachaBox in keyValuePair.Value.Boxes)
						{
							num += this.GetTokenCount(gachaBox.Token);
						}
					}
				}
				return num;
			}
		}

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x060022A8 RID: 8872 RVA: 0x0008D544 File Offset: 0x0008B744
		public int TotalFragments
		{
			get
			{
				int num = 0;
				foreach (KeyValuePair<string, GachaSet> keyValuePair in this._sets)
				{
					if (keyValuePair.Value != null)
					{
						foreach (GachaBox gachaBox in keyValuePair.Value.Boxes)
						{
							num += this.GetTokenCount(gachaBox.Token);
						}
					}
				}
				return num;
			}
		}

		// Token: 0x060022A9 RID: 8873 RVA: 0x0008D618 File Offset: 0x0008B818
		public int GetGroupTokenCount(string group)
		{
			int num = 0;
			foreach (KeyValuePair<string, GachaSet> keyValuePair in this._sets)
			{
				if (keyValuePair.Value != null)
				{
					foreach (GachaBox gachaBox in keyValuePair.Value.Boxes)
					{
						if (gachaBox.Group == group)
						{
							num += this.GetTokenCount(gachaBox.Token);
						}
					}
				}
			}
			return num;
		}

		// Token: 0x060022AA RID: 8874 RVA: 0x0008D6FC File Offset: 0x0008B8FC
		public int GetTokenCount(string token)
		{
			int result = 0;
			if (string.IsNullOrEmpty(token))
			{
				result = this.TotalTokens;
			}
			else if (!this._tokens.TryGetValue(token, out result))
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x060022AB RID: 8875 RVA: 0x0008D738 File Offset: 0x0008B938
		public int GetFragmentCount(string token)
		{
			int result = 0;
			if (string.IsNullOrEmpty(token))
			{
				result = this.TotalFragments;
			}
			else if (!this._fragments.TryGetValue(token, out result))
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x060022AC RID: 8876 RVA: 0x0008D774 File Offset: 0x0008B974
		public GachaSet GetGachaSet(string name)
		{
			GachaSet result = null;
			if (!this._sets.TryGetValue(name, out result))
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060022AD RID: 8877 RVA: 0x0008D79C File Offset: 0x0008B99C
		public List<GachaSet> GetGachaSetsSorted()
		{
			List<GachaSet> list = new List<GachaSet>();
			foreach (KeyValuePair<string, GachaSet> keyValuePair in this._sets)
			{
				if (keyValuePair.Value != null && keyValuePair.Value.Priority > 0)
				{
					list.Add(keyValuePair.Value);
				}
			}
			list.Sort((GachaSet x, GachaSet y) => x.Priority.CompareTo(y.Priority));
			return list;
		}

		// Token: 0x060022AE RID: 8878 RVA: 0x0008D850 File Offset: 0x0008BA50
		public GachaCategory GetGachaCategory(string name)
		{
			GachaCategory result = null;
			if (!this._categories.TryGetValue(name, out result))
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060022AF RID: 8879 RVA: 0x0008D878 File Offset: 0x0008BA78
		public GachaBox GetBoxForToken(string token)
		{
			foreach (KeyValuePair<string, GachaSet> keyValuePair in this._sets)
			{
				if (keyValuePair.Value != null)
				{
					foreach (GachaBox gachaBox in keyValuePair.Value.Boxes)
					{
						if (gachaBox.Token == token)
						{
							return gachaBox;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x060022B0 RID: 8880 RVA: 0x0008D954 File Offset: 0x0008BB54
		public GachaBox GetBox(string name)
		{
			foreach (KeyValuePair<string, GachaSet> keyValuePair in this._sets)
			{
				if (keyValuePair.Value != null)
				{
					foreach (GachaBox gachaBox in keyValuePair.Value.Boxes)
					{
						if (gachaBox.Name == name)
						{
							return gachaBox;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x060022B1 RID: 8881 RVA: 0x0008DA30 File Offset: 0x0008BC30
		public void PickFromBox(string group, string boxName, string payment, int spins, Action<string, GachaPickResult> onComplete)
		{
			GachaSet gachaSet = null;
			if (!this._sets.TryGetValue(group, out gachaSet))
			{
				gachaSet = null;
			}
			if (gachaSet != null)
			{
				GachaBox box = null;
				foreach (GachaBox gachaBox in gachaSet.Boxes)
				{
					if (gachaBox.Name == boxName)
					{
						box = gachaBox;
						break;
					}
				}
				this.PickFromBox(box, payment, spins, onComplete);
			}
			else
			{
				string text = string.Format("Requested a pick on an unknown group: {0}", group);
				Debug.LogError(text, new object[0]);
				onComplete(text, null);
			}
		}

		// Token: 0x060022B2 RID: 8882 RVA: 0x0008DAFC File Offset: 0x0008BCFC
		public void PickFromBox(GachaBox box, string payment, int spins, Action<string, GachaPickResult> onComplete)
		{
			if (box != null)
			{
				this._api.PickFromBox(box.Group, box.Version, box.PickSet, box.Name, payment, spins, delegate(string error, Hashtable data)
				{
					if (data != null)
					{
						GachaPickResult gachaPickResult = new GachaPickResult(data);
						if (gachaPickResult.Items.Count > 0)
						{
							onComplete(null, gachaPickResult);
						}
						else
						{
							string text2 = (error == null) ? string.Format("Couldn't afford the Gacha Spin {0}-{1}", box, payment) : error;
							Debug.LogError(text2, new object[0]);
							onComplete(text2, null);
						}
					}
					else
					{
						Debug.LogError("Server responded with error to Gacha Pick: '{0}'", new object[]
						{
							error
						});
						onComplete(error, null);
					}
				});
			}
			else
			{
				string text = string.Format("Requested a pick on an null box", new object[0]);
				Debug.LogError(text, new object[0]);
				onComplete(text, null);
			}
		}

		// Token: 0x060022B3 RID: 8883 RVA: 0x0008DBAC File Offset: 0x0008BDAC
		public void ClaimFreeBox(GachaBox box, Action<string, GachaTokenCount, int> onComplete)
		{
			if (box != null)
			{
				this._api.ClaimFreeBox(box.Group, box.Version, box.PickSet, box.Name, delegate(string error, Hashtable data)
				{
					if (data != null)
					{
						GachaTokenCount obj = new GachaTokenCount(data);
						int obj2 = Dot.Integer("free", data, -1);
						onComplete(null, obj, obj2);
					}
					else
					{
						Debug.LogError("Server responded with error to ClaimFreeBox: '{0}'", new object[]
						{
							error
						});
						onComplete(error, null, -1);
					}
				});
			}
			else
			{
				string text = string.Format("Requested a pick on an null box", new object[0]);
				Debug.LogError(text, new object[0]);
				onComplete(text, null, -1);
			}
		}

		// Token: 0x060022B4 RID: 8884 RVA: 0x0008DC2C File Offset: 0x0008BE2C
		public string GetTokenTexture(string token)
		{
			foreach (KeyValuePair<string, GachaSet> keyValuePair in this._sets)
			{
				foreach (GachaBox gachaBox in keyValuePair.Value.Boxes)
				{
					if (gachaBox.Token == token && !string.IsNullOrEmpty(gachaBox.TokenImage))
					{
						return gachaBox.TokenImage;
					}
				}
			}
			return string.Empty;
		}

		// Token: 0x060022B5 RID: 8885 RVA: 0x0008DD18 File Offset: 0x0008BF18
		public string GetTokenLabel(string token)
		{
			foreach (KeyValuePair<string, GachaSet> keyValuePair in this._sets)
			{
				foreach (GachaBox gachaBox in keyValuePair.Value.Boxes)
				{
					if (gachaBox.Token == token && !string.IsNullOrEmpty(gachaBox.DisplayName))
					{
						return gachaBox.DisplayName;
					}
				}
			}
			return string.Empty;
		}

		// Token: 0x060022B6 RID: 8886 RVA: 0x0008DE04 File Offset: 0x0008C004
		public string GetFragmentLabel(string token)
		{
			foreach (KeyValuePair<string, GachaSet> keyValuePair in this._sets)
			{
				foreach (GachaBox gachaBox in keyValuePair.Value.Boxes)
				{
					if (gachaBox.Token == token)
					{
						if (!string.IsNullOrEmpty(gachaBox.FragmentName))
						{
							return gachaBox.FragmentName;
						}
						if (!string.IsNullOrEmpty(gachaBox.DisplayName))
						{
							return gachaBox.DisplayName;
						}
					}
				}
			}
			return string.Empty;
		}

		// Token: 0x060022B7 RID: 8887 RVA: 0x0008DF0C File Offset: 0x0008C10C
		public string GetFragmentTexture(string token)
		{
			foreach (KeyValuePair<string, GachaSet> keyValuePair in this._sets)
			{
				foreach (GachaBox gachaBox in keyValuePair.Value.Boxes)
				{
					if (gachaBox.Token == token && !string.IsNullOrEmpty(gachaBox.FragmentImage))
					{
						return gachaBox.FragmentImage;
					}
				}
			}
			return string.Empty;
		}

		// Token: 0x060022B8 RID: 8888 RVA: 0x0008DFF8 File Offset: 0x0008C1F8
		private GachaBox GetBoxFromType(string type, string data)
		{
			GachaBox result = null;
			if (!string.IsNullOrEmpty(type) && !string.IsNullOrEmpty(data))
			{
				if (type != null)
				{
					if (GachaManager.<>f__switch$mapE == null)
					{
						GachaManager.<>f__switch$mapE = new Dictionary<string, int>(2)
						{
							{
								"token",
								0
							},
							{
								"box",
								1
							}
						};
					}
					int num;
					if (GachaManager.<>f__switch$mapE.TryGetValue(type, out num))
					{
						if (num == 0)
						{
							return this.GetBoxForToken(data);
						}
						if (num == 1)
						{
							return this.GetBox(data);
						}
					}
				}
				Debug.LogError("Unknown Gacha CallToAction Type {0}", new object[]
				{
					type
				});
			}
			return result;
		}

		// Token: 0x060022B9 RID: 8889 RVA: 0x0008E0AC File Offset: 0x0008C2AC
		public override void Initialize(Config config)
		{
			base.Initialize(config);
			this._config = config.GachaConfig;
			this._api = new GachaAPI(base.Hub.ApiEndPoint);
			base.Hub.URLManager.Register("/gacha/pick/:type/:data", delegate(URLRequest req)
			{
				string @string = req.GetString("type", string.Empty);
				string string2 = req.GetString("data", string.Empty);
				GachaBox boxFromType = this.GetBoxFromType(@string, string2);
				if (boxFromType != null && this._config.JumpToPick != null)
				{
					int tokenCount = this.GetTokenCount(boxFromType.Token);
					this._config.JumpToPick(boxFromType, tokenCount);
				}
				else if (this._config.JumpToStore != null)
				{
					this._config.JumpToStore(boxFromType);
				}
			}, null);
			base.Hub.URLManager.Register("/gacha/store/:type/:data", delegate(URLRequest req)
			{
				string @string = req.GetString("type", string.Empty);
				string string2 = req.GetString("data", string.Empty);
				GachaBox boxFromType = this.GetBoxFromType(@string, string2);
				if (this._config.JumpToStore != null)
				{
					this._config.JumpToStore(boxFromType);
				}
			}, null);
			base.Hub.URLManager.Register("/gacha/store", delegate(URLRequest req)
			{
				if (this._config.JumpToStore != null)
				{
					this._config.JumpToStore(null);
				}
			}, null);
			base.Hub.URLManager.Register("/gacha/claimfree/:type/:data", delegate(URLRequest req)
			{
				string @string = req.GetString("type", string.Empty);
				string string2 = req.GetString("data", string.Empty);
				GachaBox box = this.GetBoxFromType(@string, string2);
				if (box != null)
				{
					this.ClaimFreeBox(box, delegate(string err, GachaTokenCount token, int freeTime)
					{
						int obj = (token == null) ? 0 : token.Count;
						if (this._config.JumpToPick != null)
						{
							this._config.JumpToPick(box, obj);
						}
						else if (this._config.JumpToStore != null)
						{
							this._config.JumpToStore(box);
						}
					});
				}
				else if (this._config.JumpToStore != null)
				{
					this._config.JumpToStore(box);
				}
			}, null);
		}

		// Token: 0x060022BA RID: 8890 RVA: 0x0008E16C File Offset: 0x0008C36C
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			switch (text)
			{
			case "token":
			{
				Hashtable hashtable = payload as Hashtable;
				if (hashtable != null)
				{
					List<GachaTokenCount> tokens = Dot.List<GachaTokenCount>("changes", hashtable, null, false);
					this.OnGachaTokens(tokens);
				}
				break;
			}
			case "fragment":
			{
				Hashtable hashtable2 = payload as Hashtable;
				if (hashtable2 != null)
				{
					List<GachaFragmentCount> fragments = Dot.List<GachaFragmentCount>("changes", hashtable2, null, false);
					this.OnGachaFragments(fragments);
				}
				break;
			}
			case "free":
			{
				Hashtable hashtable3 = payload as Hashtable;
				if (hashtable3 != null)
				{
					List<GachaFreeTimeChange> changes = Dot.List<GachaFreeTimeChange>("changes", hashtable3, null, false);
					this.OnGachaFreeTimeChanges(changes);
				}
				break;
			}
			}
		}

		// Token: 0x060022BB RID: 8891 RVA: 0x0008E274 File Offset: 0x0008C474
		public override void OnData(Hashtable data, Action<bool> cb)
		{
			this._api.OnGachaData(data, delegate(List<GachaGroup> groups, List<GachaCategory> categories, List<GachaTokenCount> tokens, List<GachaFragmentCount> fragments, int maxSpins)
			{
				if (maxSpins > 0)
				{
					this.MaxCombinedSpins = maxSpins;
				}
				this.OnGachaCategories(categories);
				this.OnGachaGroups(groups);
				this.OnGachaTokens(tokens);
				this.OnGachaFragments(fragments);
				cb(true);
			});
		}

		// Token: 0x060022BC RID: 8892 RVA: 0x0008E2B0 File Offset: 0x0008C4B0
		private void OnGachaGroups(List<GachaGroup> groups)
		{
			if (groups != null)
			{
				foreach (GachaGroup gachaGroup in groups)
				{
					this._sets[gachaGroup.Name] = gachaGroup.Set;
					foreach (GachaBox gachaBox in gachaGroup.Set.Boxes)
					{
						if (gachaBox.IsValid)
						{
							if (gachaBox.BackgroundOnCDN && !string.IsNullOrEmpty(gachaBox.BackgroundImage))
							{
								Cache.Precache(gachaBox.BackgroundImage);
							}
							if (gachaBox.OpenOnCDN && !string.IsNullOrEmpty(gachaBox.OpenImage))
							{
								Cache.Precache(gachaBox.OpenImage);
							}
							if (gachaBox.ClosedOnCDN && !string.IsNullOrEmpty(gachaBox.ClosedImage))
							{
								Cache.Precache(gachaBox.ClosedImage);
							}
							if (gachaBox.TokenImageOnCDN && !string.IsNullOrEmpty(gachaBox.TokenImage))
							{
								Cache.Precache(gachaBox.TokenImage);
							}
						}
					}
				}
				if (groups.Count > 0 && this.GroupsChanged != null)
				{
					List<string> list = new List<string>();
					foreach (GachaGroup gachaGroup2 in groups)
					{
						list.Add(gachaGroup2.Name);
					}
					this.GroupsChanged(list);
				}
			}
		}

		// Token: 0x060022BD RID: 8893 RVA: 0x0008E4A4 File Offset: 0x0008C6A4
		private void OnGachaCategories(List<GachaCategory> categories)
		{
			if (categories != null)
			{
				foreach (GachaCategory gachaCategory in categories)
				{
					this._categories[gachaCategory.Name] = gachaCategory;
				}
			}
		}

		// Token: 0x060022BE RID: 8894 RVA: 0x0008E518 File Offset: 0x0008C718
		private void OnGachaTokens(List<GachaTokenCount> tokens)
		{
			if (tokens != null)
			{
				foreach (GachaTokenCount gachaTokenCount in tokens)
				{
					this._tokens[gachaTokenCount.Name] = gachaTokenCount.Count;
				}
				if (tokens.Count > 0 && this.TokensChanged != null)
				{
					Dictionary<string, int> dictionary = new Dictionary<string, int>();
					foreach (GachaTokenCount gachaTokenCount2 in tokens)
					{
						dictionary[gachaTokenCount2.Name] = gachaTokenCount2.Count;
					}
					this.TokensChanged(dictionary);
				}
			}
		}

		// Token: 0x060022BF RID: 8895 RVA: 0x0008E618 File Offset: 0x0008C818
		private void OnGachaFragments(List<GachaFragmentCount> fragments)
		{
			if (fragments != null)
			{
				foreach (GachaFragmentCount gachaFragmentCount in fragments)
				{
					this._fragments[gachaFragmentCount.Name] = gachaFragmentCount.Count;
				}
				if (fragments.Count > 0 && this.FragmentsChanged != null)
				{
					Dictionary<string, int> dictionary = new Dictionary<string, int>();
					foreach (GachaFragmentCount gachaFragmentCount2 in fragments)
					{
						dictionary[gachaFragmentCount2.Name] = gachaFragmentCount2.Count;
					}
					this.FragmentsChanged(dictionary);
				}
			}
		}

		// Token: 0x060022C0 RID: 8896 RVA: 0x0008E718 File Offset: 0x0008C918
		private void OnGachaFreeTimeChanges(List<GachaFreeTimeChange> changes)
		{
			if (changes != null)
			{
				List<GachaBox> list = new List<GachaBox>();
				foreach (GachaFreeTimeChange gachaFreeTimeChange in changes)
				{
					GachaSet gachaSet = null;
					if (this._sets.TryGetValue(gachaFreeTimeChange.Group, out gachaSet))
					{
						foreach (GachaBox gachaBox in gachaSet.Boxes)
						{
							if (gachaBox.Name == gachaFreeTimeChange.Box)
							{
								gachaBox.FreeTime = gachaFreeTimeChange.FreeTime;
								list.Add(gachaBox);
								break;
							}
						}
					}
				}
				if (list.Count > 0 && this.FreeTimesChanged != null)
				{
					this.FreeTimesChanged(list);
				}
			}
		}

		// Token: 0x060022C1 RID: 8897 RVA: 0x0008E840 File Offset: 0x0008CA40
		public override string ToString()
		{
			string text = string.Empty;
			text = text + "\n\tGroups: " + this._sets.Count;
			foreach (KeyValuePair<string, GachaSet> keyValuePair in this._sets)
			{
				string text2 = text;
				text = string.Concat(new string[]
				{
					text2,
					"\n\t\t",
					keyValuePair.Key,
					" -> ",
					keyValuePair.Value.ToString()
				});
			}
			text = text + "\n\tCategories: " + this._categories.Count;
			foreach (KeyValuePair<string, GachaCategory> keyValuePair2 in this._categories)
			{
				string text2 = text;
				text = string.Concat(new string[]
				{
					text2,
					"\n\t\t",
					keyValuePair2.Key,
					" -> ",
					keyValuePair2.Value.ToString()
				});
			}
			text = text + "\n\tTokens: " + this._tokens.Count;
			foreach (KeyValuePair<string, int> keyValuePair3 in this._tokens)
			{
				string text2 = text;
				text = string.Concat(new string[]
				{
					text2,
					"\n\t\t",
					keyValuePair3.Key,
					" -> ",
					keyValuePair3.Value.ToString()
				});
			}
			text = text + "\n\tFragments: " + this._fragments.Count;
			foreach (KeyValuePair<string, int> keyValuePair4 in this._fragments)
			{
				string text2 = text;
				text = string.Concat(new string[]
				{
					text2,
					"\n\t\t",
					keyValuePair4.Key,
					" -> ",
					keyValuePair4.Value.ToString()
				});
			}
			return text;
		}

		// Token: 0x040015DF RID: 5599
		private GachaConfig _config = new GachaConfig();

		// Token: 0x040015E0 RID: 5600
		private GachaAPI _api;

		// Token: 0x040015E1 RID: 5601
		private Dictionary<string, GachaSet> _sets = new Dictionary<string, GachaSet>();

		// Token: 0x040015E2 RID: 5602
		private Dictionary<string, GachaCategory> _categories = new Dictionary<string, GachaCategory>();

		// Token: 0x040015E3 RID: 5603
		private Dictionary<string, int> _tokens = new Dictionary<string, int>();

		// Token: 0x040015E4 RID: 5604
		private Dictionary<string, int> _fragments = new Dictionary<string, int>();
	}
}
