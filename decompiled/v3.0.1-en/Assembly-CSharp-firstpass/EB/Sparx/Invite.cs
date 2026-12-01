using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x0200053E RID: 1342
	public class Invite
	{
		// Token: 0x06002377 RID: 9079 RVA: 0x00091F0C File Offset: 0x0009010C
		public Invite(Hashtable data)
		{
			if (data != null)
			{
				this.id = Dot.String("_id", data, string.Empty);
				this.category = Dot.String("c", data, string.Empty);
				this.type = Dot.String("t", data, string.Empty);
				this.senderName = Dot.String("s_name", data, string.Empty);
				this.sender = new Id(Dot.Find("s_uid", data));
				this.organization = new Id(Dot.Find("o_id", data));
				this.expiry = Dot.Integer("e", data, 0);
				this.data = Dot.Object("d", data, Dot.EmptyObject);
				this.remainingTargets = this.GetIdList("t_uids", data);
				this.acceptedTargets = this.GetIdList("a", data);
				this.rejectedTargets = this.GetIdList("r", data);
			}
		}

		// Token: 0x06002378 RID: 9080 RVA: 0x00092008 File Offset: 0x00090208
		private List<Id> GetIdList(string name, Hashtable data)
		{
			List<Id> list = new List<Id>();
			ArrayList arrayList = Dot.Array(name, data, new ArrayList());
			for (int i = 0; i < arrayList.Count; i++)
			{
				list.Add(new Id(arrayList[i]));
			}
			return list;
		}

		// Token: 0x06002379 RID: 9081 RVA: 0x00092054 File Offset: 0x00090254
		public void RemoveTarget(Id target)
		{
			this.remainingTargets.Remove(target);
		}

		// Token: 0x0600237A RID: 9082 RVA: 0x00092064 File Offset: 0x00090264
		public bool IsExpired()
		{
			return this.expiry != 0 && this.expiry <= Time.Now;
		}

		// Token: 0x0600237B RID: 9083 RVA: 0x00092084 File Offset: 0x00090284
		public int GetExpiryCountdown()
		{
			if (this.expiry == 0)
			{
				return 0;
			}
			int a = this.expiry - Time.Now;
			return Mathf.Max(a, 0);
		}

		// Token: 0x0600237C RID: 9084 RVA: 0x000920B4 File Offset: 0x000902B4
		public bool IsFromLocal()
		{
			return this.sender == Hub.Instance.LoginManager.LocalUserId;
		}

		// Token: 0x0600237D RID: 9085 RVA: 0x000920DC File Offset: 0x000902DC
		public bool IsToLocal()
		{
			if (!this.IsFromLocal())
			{
				for (int i = 0; i < this.remainingTargets.Count; i++)
				{
					if (this.remainingTargets[i] == Hub.Instance.LoginManager.LocalUserId)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600237E RID: 9086 RVA: 0x00092138 File Offset: 0x00090338
		public bool IsFulfilled()
		{
			return this.acceptedTargets.Count >= this.GetMaxAccepts() || this.rejectedTargets.Count >= this.GetMaxRejects();
		}

		// Token: 0x0600237F RID: 9087 RVA: 0x00092174 File Offset: 0x00090374
		public int GetMaxAccepts()
		{
			int totalTargets = this.GetTotalTargets();
			InvitesDB invitesDB;
			if (!Hub.Instance.InvitesManager.invitesDB.TryGetValue(this.category, out invitesDB))
			{
				return totalTargets;
			}
			InvitesConfig invitesConfig;
			if (!invitesDB.configs.TryGetValue(this.type, out invitesConfig))
			{
				return totalTargets;
			}
			if (invitesConfig.max_accepts == -1)
			{
				return totalTargets;
			}
			return Mathf.Min(invitesConfig.max_accepts, totalTargets);
		}

		// Token: 0x06002380 RID: 9088 RVA: 0x000921E0 File Offset: 0x000903E0
		public int GetMaxRejects()
		{
			int totalTargets = this.GetTotalTargets();
			InvitesDB invitesDB;
			if (!Hub.Instance.InvitesManager.invitesDB.TryGetValue(this.category, out invitesDB))
			{
				return totalTargets;
			}
			InvitesConfig invitesConfig;
			if (!invitesDB.configs.TryGetValue(this.type, out invitesConfig))
			{
				return totalTargets;
			}
			if (invitesConfig.max_rejects == -1)
			{
				return totalTargets;
			}
			return Mathf.Min(invitesConfig.max_rejects, totalTargets);
		}

		// Token: 0x06002381 RID: 9089 RVA: 0x0009224C File Offset: 0x0009044C
		private int GetTotalTargets()
		{
			int num = 0;
			num += this.remainingTargets.Count;
			num += this.acceptedTargets.Count;
			return num + this.rejectedTargets.Count;
		}

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x06002382 RID: 9090 RVA: 0x00092288 File Offset: 0x00090488
		// (set) Token: 0x06002383 RID: 9091 RVA: 0x00092290 File Offset: 0x00090490
		public string id { get; private set; }

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x06002384 RID: 9092 RVA: 0x0009229C File Offset: 0x0009049C
		// (set) Token: 0x06002385 RID: 9093 RVA: 0x000922A4 File Offset: 0x000904A4
		public Id sender { get; private set; }

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x06002386 RID: 9094 RVA: 0x000922B0 File Offset: 0x000904B0
		// (set) Token: 0x06002387 RID: 9095 RVA: 0x000922B8 File Offset: 0x000904B8
		public string senderName { get; private set; }

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x06002388 RID: 9096 RVA: 0x000922C4 File Offset: 0x000904C4
		// (set) Token: 0x06002389 RID: 9097 RVA: 0x000922CC File Offset: 0x000904CC
		public Id organization { get; private set; }

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x0600238A RID: 9098 RVA: 0x000922D8 File Offset: 0x000904D8
		// (set) Token: 0x0600238B RID: 9099 RVA: 0x000922E0 File Offset: 0x000904E0
		public string category { get; private set; }

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x0600238C RID: 9100 RVA: 0x000922EC File Offset: 0x000904EC
		// (set) Token: 0x0600238D RID: 9101 RVA: 0x000922F4 File Offset: 0x000904F4
		public string type { get; private set; }

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x0600238E RID: 9102 RVA: 0x00092300 File Offset: 0x00090500
		// (set) Token: 0x0600238F RID: 9103 RVA: 0x00092308 File Offset: 0x00090508
		public int expiry { get; private set; }

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x06002390 RID: 9104 RVA: 0x00092314 File Offset: 0x00090514
		// (set) Token: 0x06002391 RID: 9105 RVA: 0x0009231C File Offset: 0x0009051C
		public Hashtable data { get; private set; }

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x06002392 RID: 9106 RVA: 0x00092328 File Offset: 0x00090528
		// (set) Token: 0x06002393 RID: 9107 RVA: 0x00092330 File Offset: 0x00090530
		public List<Id> remainingTargets { get; private set; }

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x06002394 RID: 9108 RVA: 0x0009233C File Offset: 0x0009053C
		// (set) Token: 0x06002395 RID: 9109 RVA: 0x00092344 File Offset: 0x00090544
		public List<Id> acceptedTargets { get; private set; }

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x06002396 RID: 9110 RVA: 0x00092350 File Offset: 0x00090550
		// (set) Token: 0x06002397 RID: 9111 RVA: 0x00092358 File Offset: 0x00090558
		public List<Id> rejectedTargets { get; private set; }
	}
}
