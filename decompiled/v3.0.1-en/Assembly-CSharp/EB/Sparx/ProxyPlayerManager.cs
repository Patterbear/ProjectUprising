using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020008C0 RID: 2240
	public class ProxyPlayerManager : Manager
	{
		// Token: 0x17000AAC RID: 2732
		// (get) Token: 0x060042EC RID: 17132 RVA: 0x0015F34C File Offset: 0x0015D54C
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060042ED RID: 17133 RVA: 0x0015F350 File Offset: 0x0015D550
		public override void Initialize(Config config)
		{
		}

		// Token: 0x060042EE RID: 17134 RVA: 0x0015F354 File Offset: 0x0015D554
		public void GetStoredCharacterAttributes(int characterId)
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("c", characterId);
			Hub.Instance.PushManager.SimpleRPC("3", hashtable);
		}

		// Token: 0x060042EF RID: 17135 RVA: 0x0015F390 File Offset: 0x0015D590
		public void GetStoredPlayerAttributes()
		{
			Hub.Instance.PushManager.SimpleRPC("2", null);
		}

		// Token: 0x060042F0 RID: 17136 RVA: 0x0015F3A8 File Offset: 0x0015D5A8
		public void GetRandomPeers(Id[] friends, int totalRequired, string cartelId, long[] fallbackPeers)
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("total", totalRequired);
			hashtable.Add("guildId", cartelId);
			hashtable.Add("fallback", fallbackPeers);
			hashtable.Add("friends", friends);
			Hub.Instance.PushManager.SimpleRPC("1", hashtable);
		}

		// Token: 0x060042F1 RID: 17137 RVA: 0x0015F408 File Offset: 0x0015D608
		public void RequestPlayerAttributes(Id uid)
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("u", uid);
			Hub.Instance.PushManager.SimpleRPC("6", hashtable);
		}

		// Token: 0x060042F2 RID: 17138 RVA: 0x0015F43C File Offset: 0x0015D63C
		public void RequestBasicPlayerAttributes(Id uid)
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("u", uid);
			Hub.Instance.PushManager.SimpleRPC("11", hashtable);
		}

		// Token: 0x060042F3 RID: 17139 RVA: 0x0015F470 File Offset: 0x0015D670
		public void UpdateBasicPlayerAttributes(Hashtable attributes)
		{
			Hub.Instance.PushManager.SimpleRPC("10", attributes);
		}

		// Token: 0x060042F4 RID: 17140 RVA: 0x0015F488 File Offset: 0x0015D688
		public void UpdateBasicPlayerAttributesVip(Hashtable attributes, List<Id> vips)
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("a", attributes);
			hashtable.Add("v", vips);
			Hub.Instance.PushManager.SimpleRPC("9", hashtable);
		}

		// Token: 0x060042F5 RID: 17141 RVA: 0x0015F4C8 File Offset: 0x0015D6C8
		public void Enter(Hashtable info)
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("inventory", info);
			Hub.Instance.PushManager.SimpleRPC("4", hashtable);
		}

		// Token: 0x060042F6 RID: 17142 RVA: 0x0015F4FC File Offset: 0x0015D6FC
		public void Leave(Hashtable attributes = null)
		{
			Hub.Instance.PushManager.SimpleRPC("5", attributes);
		}

		// Token: 0x060042F7 RID: 17143 RVA: 0x0015F514 File Offset: 0x0015D714
		public override void Async(string message, object payload)
		{
			switch (message)
			{
			case "1":
				this.OnReceiveMessagePlayerAttributes(payload);
				break;
			case "2":
				this.OnReceiveMessagePullPlayerAttributes(payload);
				break;
			case "3":
				this.OnReceiveMessageRandomPeerList(payload);
				break;
			case "4":
				this.OnReceiveMessagePlayerEntered(payload);
				break;
			case "5":
				this.OnReceiveMessagePlayerLeft(payload);
				break;
			case "7":
				this.OnReceiveMessageStoredCharacterAttributes(payload);
				break;
			case "8":
				this.OnReceiveMessageBasicPlayerAttributes(payload);
				break;
			case "9":
				this.OnReceiveMessagePullBasicPlayerAttributes(payload);
				break;
			}
		}

		// Token: 0x060042F8 RID: 17144 RVA: 0x0015F640 File Offset: 0x0015D840
		private void OnReceiveMessagePlayerAttributes(object payload)
		{
			if (this.OnPlayerAttributesUpdate != null)
			{
				Id obj = new Id(Dot.Find("u", payload));
				Hashtable obj2 = Dot.Object("a", payload, null);
				if (this.OnPlayerAttributesUpdate != null && this.OnPlayerAttributesUpdate.Target != null)
				{
					this.OnPlayerAttributesUpdate(obj, obj2);
				}
			}
		}

		// Token: 0x060042F9 RID: 17145 RVA: 0x0015F6A0 File Offset: 0x0015D8A0
		private void OnReceiveMessageBasicPlayerAttributes(object payload)
		{
			if (this.OnBasicPlayerAttributesUpdate != null)
			{
				Id obj = new Id(Dot.Find("u", payload));
				Hashtable obj2 = Dot.Object("a", payload, null);
				if (this.OnBasicPlayerAttributesUpdate != null && this.OnBasicPlayerAttributesUpdate.Target != null)
				{
					this.OnBasicPlayerAttributesUpdate(obj, obj2);
				}
			}
		}

		// Token: 0x060042FA RID: 17146 RVA: 0x0015F700 File Offset: 0x0015D900
		private void OnReceiveMessagePlayerEntered(object payload)
		{
			if (this.OnPlayerEntered == null)
			{
				return;
			}
			Id obj = new Id(Dot.Find("u", payload));
			this.OnPlayerEntered(obj);
		}

		// Token: 0x060042FB RID: 17147 RVA: 0x0015F738 File Offset: 0x0015D938
		private void OnReceiveMessagePlayerLeft(object payload)
		{
			if (this.OnPlayerEntered == null)
			{
				return;
			}
			Id obj = new Id(Dot.Find("u", payload));
			this.OnPlayerLeft(obj);
		}

		// Token: 0x060042FC RID: 17148 RVA: 0x0015F770 File Offset: 0x0015D970
		private void OnReceiveMessagePullPlayerAttributes(object payload)
		{
			if (this.OnPullPlayerAttributes == null)
			{
				return;
			}
			ArrayList arrayList = Dot.Array("r", payload, null);
			List<Id> list = new List<Id>();
			foreach (object value in arrayList)
			{
				list.Add(new Id(value));
			}
			this.OnPullPlayerAttributes(list);
		}

		// Token: 0x060042FD RID: 17149 RVA: 0x0015F808 File Offset: 0x0015DA08
		private void OnReceiveMessagePullBasicPlayerAttributes(object payload)
		{
			if (this.OnPullBasicPlayerAttributes == null)
			{
				return;
			}
			ArrayList arrayList = Dot.Array("r", payload, null);
			List<Id> list = new List<Id>();
			foreach (object value in arrayList)
			{
				list.Add(new Id(value));
			}
			this.OnPullBasicPlayerAttributes(list);
		}

		// Token: 0x060042FE RID: 17150 RVA: 0x0015F8A0 File Offset: 0x0015DAA0
		private void OnReceiveMessageRandomPeerList(object payload)
		{
			if (this.OnRandomPeersUpdate == null)
			{
				return;
			}
			ArrayList arrayList = Dot.Array("p", payload, null);
			List<SocialSpacePeerData> list = new List<SocialSpacePeerData>();
			foreach (object obj in arrayList)
			{
				list.Add(new SocialSpacePeerData((Hashtable)obj));
			}
			this.OnRandomPeersUpdate(list);
		}

		// Token: 0x060042FF RID: 17151 RVA: 0x0015F940 File Offset: 0x0015DB40
		private void OnReceiveMessageStoredCharacterAttributes(object payload)
		{
			if (this.OnStoredCharacterAttributes == null)
			{
				return;
			}
			this.OnStoredCharacterAttributes(new StoredCharacterAttributesData((Hashtable)payload));
		}

		// Token: 0x0400495D RID: 18781
		protected const string kNotificationMessagePlayerAttributes = "1";

		// Token: 0x0400495E RID: 18782
		protected const string kNotificationMessagePullPlayerAttributes = "2";

		// Token: 0x0400495F RID: 18783
		protected const string kNotificationMessageRandomPeerList = "3";

		// Token: 0x04004960 RID: 18784
		protected const string kNotificationMessagePlayerEntered = "4";

		// Token: 0x04004961 RID: 18785
		protected const string kNotificationMessagePlayerLeft = "5";

		// Token: 0x04004962 RID: 18786
		protected const string kNotificationMessageStoredCharacterAttributes = "7";

		// Token: 0x04004963 RID: 18787
		protected const string kNotificationMessageBasicPlayerAttributes = "8";

		// Token: 0x04004964 RID: 18788
		protected const string kNotificationMessagePullBasicPlayerAttributes = "9";

		// Token: 0x04004965 RID: 18789
		public Action<Id, Hashtable> OnPlayerAttributesUpdate;

		// Token: 0x04004966 RID: 18790
		public Action<Id, Hashtable> OnBasicPlayerAttributesUpdate;

		// Token: 0x04004967 RID: 18791
		public Action<Id> OnPlayerEntered;

		// Token: 0x04004968 RID: 18792
		public Action<Id> OnPlayerLeft;

		// Token: 0x04004969 RID: 18793
		public Action<List<Id>> OnPullPlayerAttributes;

		// Token: 0x0400496A RID: 18794
		public Action<List<Id>> OnPullBasicPlayerAttributes;

		// Token: 0x0400496B RID: 18795
		public Action<List<SocialSpacePeerData>> OnRandomPeersUpdate;

		// Token: 0x0400496C RID: 18796
		public Action<StoredPlayerAttributesData> OnStoredPlayerAttributes;

		// Token: 0x0400496D RID: 18797
		public Action<StoredCharacterAttributesData> OnStoredCharacterAttributes;
	}
}
