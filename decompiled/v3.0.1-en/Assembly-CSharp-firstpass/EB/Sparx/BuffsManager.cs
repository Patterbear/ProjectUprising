using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000512 RID: 1298
	public class BuffsManager : SubSystem
	{
		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x060021B3 RID: 8627 RVA: 0x00089214 File Offset: 0x00087414
		// (set) Token: 0x060021B4 RID: 8628 RVA: 0x0008921C File Offset: 0x0008741C
		public Dictionary<Id, List<Buff>> activeBuffs { get; private set; }

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x060021B5 RID: 8629 RVA: 0x00089228 File Offset: 0x00087428
		// (set) Token: 0x060021B6 RID: 8630 RVA: 0x00089230 File Offset: 0x00087430
		public string cdn { get; private set; }

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x060021B7 RID: 8631 RVA: 0x0008923C File Offset: 0x0008743C
		public BuffsDB DB
		{
			get
			{
				return this._db;
			}
		}

		// Token: 0x060021B8 RID: 8632 RVA: 0x00089244 File Offset: 0x00087444
		public List<Buff> ParseBuffList(ArrayList buffList)
		{
			List<Buff> list = new List<Buff>();
			for (int i = 0; i < buffList.Count; i++)
			{
				Hashtable hashtable = buffList[i] as Hashtable;
				int num = Dot.Integer("c", hashtable, 1);
				for (int j = 0; j < num; j++)
				{
					list.Add(new Buff(hashtable, string.Empty, this._db));
				}
			}
			return list;
		}

		// Token: 0x060021B9 RID: 8633 RVA: 0x000892B8 File Offset: 0x000874B8
		public Buff GetBuffDetails(string id)
		{
			return this._db.GetBuffDetails(id);
		}

		// Token: 0x060021BA RID: 8634 RVA: 0x000892C8 File Offset: 0x000874C8
		public List<Buff> GetActiveBuffsForId(string id, bool checkGroup = false)
		{
			return this.GetActiveBuffsForId(base.Hub.LoginManager.LocalUserId, id, checkGroup);
		}

		// Token: 0x060021BB RID: 8635 RVA: 0x000892F0 File Offset: 0x000874F0
		public List<Buff> GetActiveBuffsForId(Id uid, string id, bool checkGroup = false)
		{
			List<Buff> list = new List<Buff>();
			Buff buffDetails = this.GetBuffDetails(id);
			if (buffDetails == null)
			{
				return list;
			}
			if (!this.activeBuffs.ContainsKey(uid))
			{
				return list;
			}
			List<Buff> list2 = this.activeBuffs[uid];
			if (list2 == null)
			{
				return list;
			}
			for (int i = 0; i < list2.Count; i++)
			{
				Buff buff = list2[i];
				if (buff.id == id && !buff.IsExpired())
				{
					list.Add(buff);
				}
				else if (checkGroup && buff.group == buffDetails.group && !buff.IsExpired())
				{
					list.Add(buff);
				}
			}
			return list;
		}

		// Token: 0x060021BC RID: 8636 RVA: 0x000893B8 File Offset: 0x000875B8
		public List<Buff> FindBuffs(string type, Hashtable findParams = null)
		{
			return this.FindBuffs(base.Hub.LoginManager.LocalUserId, type, findParams, null);
		}

		// Token: 0x060021BD RID: 8637 RVA: 0x000893E0 File Offset: 0x000875E0
		public List<Buff> FindBuffs(Id uid, string type, Hashtable findParams = null, string group = null)
		{
			List<Buff> list = new List<Buff>();
			if (!this.activeBuffs.ContainsKey(uid))
			{
				return list;
			}
			List<Buff> list2 = this.activeBuffs[uid];
			if (list2 == null)
			{
				return list;
			}
			for (int i = 0; i < list2.Count; i++)
			{
				Buff buff = list2[i];
				if (string.IsNullOrEmpty(type) || !(buff.buffType != type))
				{
					if (string.IsNullOrEmpty(group) || !(buff.group != group))
					{
						if (findParams != null)
						{
							bool flag = true;
							foreach (object obj in findParams)
							{
								DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
								if (buff.GetParamValue(dictionaryEntry.Key.ToString()) != dictionaryEntry.Value.ToString())
								{
									flag = false;
									break;
								}
							}
							if (!flag)
							{
								goto IL_10F;
							}
						}
						list.Add(buff);
					}
				}
				IL_10F:;
			}
			return list;
		}

		// Token: 0x060021BE RID: 8638 RVA: 0x0008952C File Offset: 0x0008772C
		public List<Buff> FindBuffs(string type, string paramKey, string paramValue)
		{
			return this.FindBuffs(base.Hub.LoginManager.LocalUserId, type, paramKey, paramValue, null);
		}

		// Token: 0x060021BF RID: 8639 RVA: 0x00089554 File Offset: 0x00087754
		public List<Buff> FindBuffs(Id uid, string type, string paramKey, string paramValue, string group = null)
		{
			Hashtable hashtable = new Hashtable();
			if (!string.IsNullOrEmpty(paramKey) && !string.IsNullOrEmpty(paramValue))
			{
				hashtable[paramKey] = paramValue;
			}
			return this.FindBuffs(uid, type, hashtable, group);
		}

		// Token: 0x060021C0 RID: 8640 RVA: 0x00089594 File Offset: 0x00087794
		public List<string> GetBuffStrings(List<Buff> buffs)
		{
			List<string> list = new List<string>();
			if (buffs == null || buffs.Count == 0)
			{
				return list;
			}
			for (int i = 0; i < buffs.Count; i++)
			{
				Buff buff = buffs[i];
				if (!buff.IsExpired())
				{
					if (buff.valueType != Buff.ValueType.String)
					{
						Debug.LogWarning("Trying to get Buff String from a non String Buff Type: " + buff.id, new object[0]);
					}
					list.AddRange(buff.valueStr);
				}
			}
			return list;
		}

		// Token: 0x060021C1 RID: 8641 RVA: 0x00089620 File Offset: 0x00087820
		public int GetBuffAmount(List<Buff> buffs, int value)
		{
			if (buffs == null || buffs.Count == 0)
			{
				return 0;
			}
			float num = 0f;
			for (int i = 0; i < buffs.Count; i++)
			{
				Buff buff = buffs[i];
				if (!buff.IsExpired())
				{
					switch (buff.valueType)
					{
					case Buff.ValueType.Percent:
						num += (float)value * (buff.value / 100f);
						break;
					case Buff.ValueType.Absolute:
						num += buff.value;
						break;
					case Buff.ValueType.String:
						break;
					default:
						Debug.LogWarning("Unhandled Buff ValueType:" + buff.valueType.ToString(), new object[0]);
						break;
					}
				}
			}
			return Mathf.FloorToInt(num);
		}

		// Token: 0x060021C2 RID: 8642 RVA: 0x000896F4 File Offset: 0x000878F4
		public override void Initialize(Config config)
		{
			this.activeBuffs = new Dictionary<Id, List<Buff>>();
			this._db = new BuffsDB(null);
		}

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x060021C3 RID: 8643 RVA: 0x00089710 File Offset: 0x00087910
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x060021C4 RID: 8644 RVA: 0x00089714 File Offset: 0x00087914
		public override int Version
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x060021C5 RID: 8645 RVA: 0x00089718 File Offset: 0x00087918
		public override string Name
		{
			get
			{
				return "buffs";
			}
		}

		// Token: 0x060021C6 RID: 8646 RVA: 0x00089720 File Offset: 0x00087920
		public override void Connect()
		{
			this.cdn = Dot.String("buffs_cdn", base.Hub.LoginManager.LoginData, string.Empty);
			Hashtable data = Dot.Object("buffs_set", base.Hub.LoginManager.LoginData, null);
			this._db = new BuffsDB(data);
			this.AddUserBuffs(base.Hub.LoginManager.LocalUserId, base.Hub.LoginManager.LoginData);
			base.State = SubSystemState.Connected;
		}

		// Token: 0x060021C7 RID: 8647 RVA: 0x000897A8 File Offset: 0x000879A8
		public override void Disconnect(bool isLogout)
		{
			this.activeBuffs.Clear();
		}

		// Token: 0x060021C8 RID: 8648 RVA: 0x000897B8 File Offset: 0x000879B8
		public void AddUserBuffs(Id uid, Hashtable data)
		{
			this.activeBuffs[uid] = new List<Buff>();
			Hashtable hashtable = Dot.Object("buffs", data, null);
			if (hashtable != null)
			{
				List<Buff> list = this.ParseBuffList(Dot.Array("activeBuffs", hashtable, Dot.EmptyArray));
				for (int i = 0; i < list.Count; i++)
				{
					this.AddBuff(uid, list[i]);
				}
			}
		}

		// Token: 0x060021C9 RID: 8649 RVA: 0x00089828 File Offset: 0x00087A28
		private void AddBuff(Id uid, Buff b)
		{
			if (!this.activeBuffs.ContainsKey(uid))
			{
				this.activeBuffs[uid] = new List<Buff>();
			}
			this.activeBuffs[uid].Add(b);
		}

		// Token: 0x060021CA RID: 8650 RVA: 0x0008986C File Offset: 0x00087A6C
		private Buff RemoveBuff(Id uid, string _id, int _expiry)
		{
			if (!this.activeBuffs.ContainsKey(uid))
			{
				return null;
			}
			for (int i = 0; i < this.activeBuffs[uid].Count; i++)
			{
				Buff buff = this.activeBuffs[uid][i];
				if (buff.id == _id && buff.expiry == _expiry)
				{
					this.activeBuffs[uid].Remove(buff);
					return buff;
				}
			}
			return null;
		}

		// Token: 0x060021CB RID: 8651 RVA: 0x000898F4 File Offset: 0x00087AF4
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (BuffsManager.<>f__switch$mapB == null)
				{
					BuffsManager.<>f__switch$mapB = new Dictionary<string, int>(2)
					{
						{
							"add-buffs",
							0
						},
						{
							"remove-buffs",
							1
						}
					};
				}
				int num;
				if (BuffsManager.<>f__switch$mapB.TryGetValue(text, out num))
				{
					if (num != 0)
					{
						if (num == 1)
						{
							List<Buff> list = this.ParseBuffList(payload as ArrayList);
							for (int i = 0; i < list.Count; i++)
							{
								Buff invite = this.RemoveBuff(base.Hub.LoginManager.LocalUserId, list[i].id, list[i].expiry);
								if (this.OnBuffRemoved != null)
								{
									this.OnBuffRemoved(invite);
								}
							}
						}
					}
					else
					{
						List<Buff> list2 = this.ParseBuffList(payload as ArrayList);
						for (int j = 0; j < list2.Count; j++)
						{
							this.AddBuff(base.Hub.LoginManager.LocalUserId, list2[j]);
							if (this.OnBuffAdded != null)
							{
								this.OnBuffAdded(list2[j]);
							}
						}
					}
				}
			}
		}

		// Token: 0x04001564 RID: 5476
		private BuffsConfig _config;

		// Token: 0x04001565 RID: 5477
		private BuffsDB _db;

		// Token: 0x04001566 RID: 5478
		public BuffsManager.InviteInfoDel OnBuffAdded;

		// Token: 0x04001567 RID: 5479
		public BuffsManager.InviteInfoDel OnBuffRemoved;

		// Token: 0x02000924 RID: 2340
		// (Invoke) Token: 0x06003C61 RID: 15457
		public delegate void InviteInfoDel(Buff invite);
	}
}
