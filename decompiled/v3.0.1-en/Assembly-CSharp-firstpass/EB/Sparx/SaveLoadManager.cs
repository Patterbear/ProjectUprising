using System;
using System.Collections;
using System.Collections.Generic;
using EB.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020005A1 RID: 1441
	public class SaveLoadManager : SubSystem, Updatable
	{
		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x060027DF RID: 10207 RVA: 0x000A2398 File Offset: 0x000A0598
		public bool UpdateOffline
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x060027E0 RID: 10208 RVA: 0x000A239C File Offset: 0x000A059C
		public override int Version
		{
			get
			{
				return this._config.Version;
			}
		}

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x060027E1 RID: 10209 RVA: 0x000A23AC File Offset: 0x000A05AC
		public Id LoadedId
		{
			get
			{
				if (this._loadedId != null)
				{
					return this._loadedId;
				}
				return base.Hub.LoginManager.LocalUserId;
			}
		}

		// Token: 0x060027E2 RID: 10210 RVA: 0x000A23E4 File Offset: 0x000A05E4
		private void Reset()
		{
			this._nextSaveId = 1;
			this._doneSaveId = 0;
			this._loadId = null;
			this._loadedId = null;
			this._saves.Clear();
			this.IsLoading = false;
			this.IsSaving = false;
			this.IsError = false;
			this._doLoad = false;
			this._ignoreLoginData = false;
		}

		// Token: 0x060027E3 RID: 10211 RVA: 0x000A243C File Offset: 0x000A063C
		public void Register(ISaveLoadInterface obj)
		{
			this.Unregister(obj);
			this._saveMap.Add(obj);
		}

		// Token: 0x060027E4 RID: 10212 RVA: 0x000A2454 File Offset: 0x000A0654
		public void Unregister(ISaveLoadInterface obj)
		{
			this._saveMap.Remove(obj);
		}

		// Token: 0x060027E5 RID: 10213 RVA: 0x000A2464 File Offset: 0x000A0664
		public void Update()
		{
			if (this.IsSaving || this.IsLoading)
			{
				return;
			}
			if (this._saves.Count > 0)
			{
				this._saveDelay -= Time.deltaTime;
				if (this._saveDelay > 0f)
				{
					return;
				}
				Id localUserId = base.Hub.LoginManager.LocalUserId;
				if (localUserId == this._loadedId)
				{
					base.StartCoroutine(this.DoSave(this._saves.Dequeue()));
					return;
				}
				Debug.LogError("Cant save because we havent loaded yet!", new object[0]);
			}
			if (this._doLoad)
			{
				this._doLoad = false;
				base.StartCoroutine(this.DoLoad(this._loadId ?? base.Hub.LoginManager.LocalUserId));
				return;
			}
		}

		// Token: 0x060027E6 RID: 10214 RVA: 0x000A2544 File Offset: 0x000A0744
		public Coroutine Save(params ISaveLoadInterface[] saveLoad)
		{
			return this._SaveInternal(saveLoad);
		}

		// Token: 0x060027E7 RID: 10215 RVA: 0x000A2550 File Offset: 0x000A0750
		public void Load(Id userId, bool ignoreLoginData = false)
		{
			this._doLoad = true;
			this._ignoreLoginData = ignoreLoginData;
			this._loadId = userId;
		}

		// Token: 0x060027E8 RID: 10216 RVA: 0x000A2568 File Offset: 0x000A0768
		public override void Async(string message, object options)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (SaveLoadManager.<>f__switch$map27 == null)
				{
					SaveLoadManager.<>f__switch$map27 = new Dictionary<string, int>(2)
					{
						{
							"save",
							0
						},
						{
							"load",
							1
						}
					};
				}
				int num;
				if (SaveLoadManager.<>f__switch$map27.TryGetValue(text, out num))
				{
					if (num == 0)
					{
						this.Save(null);
						return;
					}
					if (num == 1)
					{
						this.Load(base.Hub.LoginManager.LocalUserId, true);
						return;
					}
				}
			}
			Debug.LogError(string.Concat(new object[]
			{
				"SaveLoadManager > Unknown Async Message: ",
				message,
				" -> ",
				options
			}), new object[0]);
		}

		// Token: 0x060027E9 RID: 10217 RVA: 0x000A2634 File Offset: 0x000A0834
		public Coroutine LoadSingle(Id userId, ISaveLoadInterface loader)
		{
			return base.StartCoroutine(this.DoLoadSingle(userId, loader));
		}

		// Token: 0x060027EA RID: 10218 RVA: 0x000A2644 File Offset: 0x000A0844
		public Coroutine _SaveInternal(ISaveLoadInterface[] saveLoad)
		{
			if (saveLoad == null || saveLoad.Length == 0)
			{
				Debug.Log("Full Save Requested", new object[0]);
				saveLoad = this._saveMap.ToArray();
			}
			SaveLoadManager.SaveInfo saveInfo;
			if (this._saves.Count > 0)
			{
				saveInfo = this._saves.Peek();
			}
			else
			{
				saveInfo = new SaveLoadManager.SaveInfo();
				saveInfo.id = this._nextSaveId++;
				this._saves.Enqueue(saveInfo);
			}
			this._saveDelay = this._config.SaveDelay;
			saveInfo.Add(saveLoad);
			return this.Wait(saveInfo.id);
		}

		// Token: 0x060027EB RID: 10219 RVA: 0x000A26F0 File Offset: 0x000A08F0
		public Coroutine Wait(int saveId)
		{
			return base.StartCoroutine(this.DoWait(saveId));
		}

		// Token: 0x060027EC RID: 10220 RVA: 0x000A2700 File Offset: 0x000A0900
		private IEnumerator DoWait(int saveId)
		{
			while (this._doneSaveId < saveId)
			{
				yield return this._waiter;
			}
			yield break;
		}

		// Token: 0x060027ED RID: 10221 RVA: 0x000A272C File Offset: 0x000A092C
		private IEnumerator DoLoadSingle(Id userId, ISaveLoadInterface loader)
		{
			bool complete = false;
			bool error = false;
			base.Hub.DataManager.Load(userId, loader.Key, delegate(string err, Data result)
			{
				complete = true;
				if (!string.IsNullOrEmpty(err))
				{
					error = true;
					base.Hub.FatalError(err ?? "Failed to load data");
					return;
				}
			}, this._ignoreLoginData);
			while (!complete)
			{
				yield return 1;
			}
			if (error)
			{
				yield break;
			}
			Data data = base.Hub.DataManager.GetData(userId);
			object obj = data.data[loader.Key];
			Hashtable value = obj as Hashtable;
			if (value == null)
			{
				value = new Hashtable();
			}
			yield return base.StartCoroutine(loader.Load(userId, value));
			yield return base.StartCoroutine(loader.PostLoad(userId));
			this._ignoreLoginData = false;
			yield break;
		}

		// Token: 0x060027EE RID: 10222 RVA: 0x000A2764 File Offset: 0x000A0964
		private IEnumerator DoSave(SaveLoadManager.SaveInfo info)
		{
			this.IsSaving = true;
			Debug.Log("Do Save: " + info, new object[0]);
			Id userId = base.Hub.LoginManager.LocalUserId;
			Hashtable master = new Hashtable();
			for (int i = 0; i < info.interfaces.Count; i++)
			{
				ISaveLoadInterface saveLoad = info.interfaces[i];
				Hashtable data = new Hashtable();
				yield return base.StartCoroutine(saveLoad.Save(userId, data));
				master[saveLoad.Key] = data;
			}
			master["version"] = this.Version.ToString();
			master["platform"] = Application.platform.ToString();
			bool complete = false;
			base.Hub.DataManager.Save(userId, master, delegate(string error)
			{
				if (!string.IsNullOrEmpty(error))
				{
					base.Hub.FatalError(error);
				}
				complete = true;
			});
			while (!complete)
			{
				yield return 1;
			}
			this.IsSaving = false;
			this._doneSaveId++;
			yield break;
		}

		// Token: 0x060027EF RID: 10223 RVA: 0x000A2790 File Offset: 0x000A0990
		public Coroutine DebugClear()
		{
			return base.StartCoroutine(this.DoDebugClear());
		}

		// Token: 0x060027F0 RID: 10224 RVA: 0x000A27A0 File Offset: 0x000A09A0
		private IEnumerator DoDebugClear()
		{
			Hashtable tmp = new Hashtable();
			foreach (ISaveLoadInterface saveload in this._saveMap)
			{
				tmp[saveload.Key] = new Hashtable();
			}
			tmp["version"] = 0;
			bool complete = false;
			base.Hub.DataManager.Save(base.Hub.LoginManager.LocalUserId, tmp, delegate(string obj)
			{
				complete = true;
			});
			while (!complete)
			{
				yield return 1;
			}
			yield break;
		}

		// Token: 0x060027F1 RID: 10225 RVA: 0x000A27BC File Offset: 0x000A09BC
		private int GetVersion(IDictionary data)
		{
			if (data == null)
			{
				return 0;
			}
			object obj = data["version"];
			if (obj != null)
			{
				int result = 0;
				if (int.TryParse(obj.ToString(), out result))
				{
					return result;
				}
			}
			return this.Version;
		}

		// Token: 0x060027F2 RID: 10226 RVA: 0x000A2800 File Offset: 0x000A0A00
		private IEnumerator DoLoad(Id userId)
		{
			this.IsLoading = true;
			bool complete = false;
			base.Hub.DataManager.Load(userId, string.Empty, delegate(string err, Data res)
			{
				if (!string.IsNullOrEmpty(err))
				{
					base.Hub.FatalError(err);
				}
				complete = true;
			}, this._ignoreLoginData);
			while (!complete)
			{
				yield return 1;
			}
			this._loadedId = userId;
			IDictionary master = base.Hub.DataManager.GetData(userId).data;
			if (this.GetVersion(master) != this.Version)
			{
				Debug.Log("Version Mismatch, defaulting data!!", new object[0]);
				master = new Hashtable();
			}
			for (int i = 0; i < this._saveMap.Count; i++)
			{
				ISaveLoadInterface saveLoad = this._saveMap[i];
				object obj = master[saveLoad.Key];
				Hashtable data = obj as Hashtable;
				if (data == null)
				{
					data = new Hashtable();
				}
				yield return base.StartCoroutine(saveLoad.Load(userId, data));
			}
			for (int j = 0; j < this._saveMap.Count; j++)
			{
				ISaveLoadInterface saveLoad2 = this._saveMap[j];
				yield return base.StartCoroutine(saveLoad2.PostLoad(userId));
			}
			if (userId == base.Hub.LoginManager.LocalUserId)
			{
				Hashtable saveData = new Hashtable();
				for (int k = 0; k < this._saveMap.Count; k++)
				{
					ISaveLoadInterface saveLoad3 = this._saveMap[k];
					if (saveLoad3.PostLoadSaveRequired)
					{
						Debug.LogWarning("PostLoadSave: " + saveLoad3.Key, new object[0]);
						Hashtable data2 = new Hashtable();
						yield return base.StartCoroutine(saveLoad3.Save(userId, data2));
						saveData[saveLoad3.Key] = data2;
					}
				}
				if (saveData.Count > 0)
				{
					Debug.Log("Handling post load save", new object[0]);
					complete = false;
					base.Hub.DataManager.Save(userId, saveData, delegate(string error)
					{
						complete = true;
					});
					while (!complete)
					{
						yield return 1;
					}
				}
				base.State = SubSystemState.Connected;
			}
			this.IsLoading = false;
			SaveLoadManager.IsReady = true;
			this._ignoreLoginData = false;
			yield break;
		}

		// Token: 0x060027F3 RID: 10227 RVA: 0x000A282C File Offset: 0x000A0A2C
		public override void Connect()
		{
			base.State = SubSystemState.Connecting;
			this.Load(base.Hub.LoginManager.LocalUserId, false);
		}

		// Token: 0x060027F4 RID: 10228 RVA: 0x000A2858 File Offset: 0x000A0A58
		public override void Initialize(Config config)
		{
			this._config = config.SaveLoadConfig;
		}

		// Token: 0x060027F5 RID: 10229 RVA: 0x000A2868 File Offset: 0x000A0A68
		public override void Disconnect(bool isLogout)
		{
			base.State = SubSystemState.Disconnected;
			this.Reset();
			base.Hub.DataManager.Reset();
		}

		// Token: 0x04001862 RID: 6242
		private const string kVersionKey = "version";

		// Token: 0x04001863 RID: 6243
		private List<ISaveLoadInterface> _saveMap = new List<ISaveLoadInterface>();

		// Token: 0x04001864 RID: 6244
		private SaveLoadManagerConfig _config;

		// Token: 0x04001865 RID: 6245
		private bool _doLoad;

		// Token: 0x04001866 RID: 6246
		private bool _ignoreLoginData;

		// Token: 0x04001867 RID: 6247
		private Id _loadId = Id.Null;

		// Token: 0x04001868 RID: 6248
		private Id _loadedId;

		// Token: 0x04001869 RID: 6249
		private float _saveDelay;

		// Token: 0x0400186A RID: 6250
		public bool IsLoading;

		// Token: 0x0400186B RID: 6251
		public bool IsSaving;

		// Token: 0x0400186C RID: 6252
		public bool IsError;

		// Token: 0x0400186D RID: 6253
		public static bool IsReady;

		// Token: 0x0400186E RID: 6254
		private EB.Collections.Queue<SaveLoadManager.SaveInfo> _saves = new EB.Collections.Queue<SaveLoadManager.SaveInfo>();

		// Token: 0x0400186F RID: 6255
		private int _nextSaveId = 1;

		// Token: 0x04001870 RID: 6256
		private int _doneSaveId;

		// Token: 0x04001871 RID: 6257
		private WaitForFixedUpdate _waiter = new WaitForFixedUpdate();

		// Token: 0x020005A2 RID: 1442
		private class SaveInfo
		{
			// Token: 0x060027F7 RID: 10231 RVA: 0x000A28A8 File Offset: 0x000A0AA8
			public void Add(ISaveLoadInterface[] other)
			{
				foreach (ISaveLoadInterface item in other)
				{
					if (!this.interfaces.Contains(item))
					{
						this.interfaces.Add(item);
					}
				}
			}

			// Token: 0x060027F8 RID: 10232 RVA: 0x000A28EC File Offset: 0x000A0AEC
			public override string ToString()
			{
				string text = string.Empty;
				for (int i = 0; i < this.interfaces.Count; i++)
				{
					text = text + this.interfaces[i].Key + ",";
				}
				return text;
			}

			// Token: 0x04001873 RID: 6259
			public int id;

			// Token: 0x04001874 RID: 6260
			public List<ISaveLoadInterface> interfaces = new List<ISaveLoadInterface>();
		}
	}
}
