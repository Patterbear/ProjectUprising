using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000594 RID: 1428
	public class RedeemerItem : Dot.IDotListItem
	{
		// Token: 0x0600272B RID: 10027 RVA: 0x000A0248 File Offset: 0x0009E448
		public RedeemerItem(Hashtable source = null)
		{
			string type;
			string data;
			int quantity;
			RedeemerItem.ParseBasicData(source, out type, out data, out quantity);
			this.Init(type, data, quantity, source);
		}

		// Token: 0x0600272C RID: 10028 RVA: 0x000A0274 File Offset: 0x0009E474
		public RedeemerItem(string type, string data, int quantity, Hashtable source = null)
		{
			this.Init(type, data, quantity, source);
		}

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x0600272E RID: 10030 RVA: 0x000A029C File Offset: 0x0009E49C
		public static List<RedeemerItem> EmptyList
		{
			get
			{
				if (RedeemerItem._EmptyList == null)
				{
					RedeemerItem._EmptyList = new List<RedeemerItem>();
				}
				else if (RedeemerItem._EmptyList.Count > 0)
				{
					Debug.LogError("RedeemerItem.EmptyList isnt empty anymore!", new object[0]);
					RedeemerItem._EmptyList = new List<RedeemerItem>();
				}
				return RedeemerItem._EmptyList;
			}
		}

		// Token: 0x0600272F RID: 10031 RVA: 0x000A02F4 File Offset: 0x0009E4F4
		public void SetQuanity(int q)
		{
			this.Quantity = q;
		}

		// Token: 0x06002730 RID: 10032 RVA: 0x000A0300 File Offset: 0x0009E500
		public static void ParseBasicData(Hashtable source, out string type, out string data, out int quantity)
		{
			type = string.Empty;
			data = string.Empty;
			quantity = 0;
			if (source != null)
			{
				type = Dot.String("type", source, string.Empty);
				if (string.IsNullOrEmpty(type))
				{
					type = Dot.String("t", source, string.Empty);
				}
				data = Dot.String("data", source, string.Empty);
				if (string.IsNullOrEmpty(data))
				{
					data = Dot.String("n", source, string.Empty);
				}
				quantity = Dot.Integer("quantity", source, 0);
				if (quantity == 0)
				{
					quantity = Dot.Integer("q", source, 0);
				}
			}
		}

		// Token: 0x06002731 RID: 10033 RVA: 0x000A03A8 File Offset: 0x0009E5A8
		private void Init(string type, string data, int quantity, Hashtable source)
		{
			this.Type = type;
			this.Data = data;
			this.Quantity = quantity;
			this.Action = string.Empty;
			if (source != null)
			{
				this.Balance = RedeemerItem.kUnknownBalance;
				this.MaxQuantity = 0;
				this.MinQuantity = 0;
				this.Action = Dot.String("action", source, string.Empty);
				if (string.IsNullOrEmpty(this.Action))
				{
					this.Action = Dot.String("a", source, string.Empty);
				}
				this.Balance = Dot.Integer("balance", source, this.Balance);
				if (this.Balance == RedeemerItem.kUnknownBalance)
				{
					this.Balance = Dot.Integer("b", source, this.Balance);
				}
				this.MaxQuantity = Dot.Integer("max", source, this.Quantity);
				this.MinQuantity = Dot.Integer("min", source, this.Quantity);
			}
		}

		// Token: 0x06002732 RID: 10034 RVA: 0x000A04A4 File Offset: 0x0009E6A4
		public override string ToString()
		{
			if (string.IsNullOrEmpty(this.Action))
			{
				return string.Format("Type:{0} Data:{1} Quantity:{2}", this.Type, this.Data, this.Quantity);
			}
			return string.Format("Type:{0} Data:{1} Quantity:{2} Action:{3}", new object[]
			{
				this.Type,
				this.Data,
				this.Quantity,
				this.Action
			});
		}

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x06002733 RID: 10035 RVA: 0x000A051C File Offset: 0x0009E71C
		public bool IsValid
		{
			get
			{
				return this.Quantity > 0 && !string.IsNullOrEmpty(this.Type);
			}
		}

		// Token: 0x06002734 RID: 10036 RVA: 0x000A053C File Offset: 0x0009E73C
		public bool IsSameItem(RedeemerItem candidate)
		{
			return this.Type == candidate.Type && this.Data == candidate.Data;
		}

		// Token: 0x06002735 RID: 10037 RVA: 0x000A0574 File Offset: 0x0009E774
		public override bool Equals(object obj)
		{
			RedeemerItem lhs = obj as RedeemerItem;
			return lhs != null && lhs == this;
		}

		// Token: 0x06002736 RID: 10038 RVA: 0x000A05A0 File Offset: 0x0009E7A0
		public override int GetHashCode()
		{
			return RedeemerItem.GetHashCode(this.Type, this.Data, this.Quantity);
		}

		// Token: 0x06002737 RID: 10039 RVA: 0x000A05C4 File Offset: 0x0009E7C4
		public static int GetHashCode(string type, string data, int quantity)
		{
			int num = -2128831035;
			num = (num * 16777619 ^ quantity.GetHashCode());
			num = (num * 16777619 ^ type.GetHashCode());
			return num * 16777619 ^ data.GetHashCode();
		}

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x06002738 RID: 10040 RVA: 0x000A0608 File Offset: 0x0009E808
		// (set) Token: 0x06002739 RID: 10041 RVA: 0x000A0610 File Offset: 0x0009E810
		public string Type { get; private set; }

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x0600273A RID: 10042 RVA: 0x000A061C File Offset: 0x0009E81C
		// (set) Token: 0x0600273B RID: 10043 RVA: 0x000A0624 File Offset: 0x0009E824
		public string Data { get; private set; }

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x0600273C RID: 10044 RVA: 0x000A0630 File Offset: 0x0009E830
		// (set) Token: 0x0600273D RID: 10045 RVA: 0x000A0638 File Offset: 0x0009E838
		public int Quantity { get; private set; }

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x0600273E RID: 10046 RVA: 0x000A0644 File Offset: 0x0009E844
		// (set) Token: 0x0600273F RID: 10047 RVA: 0x000A064C File Offset: 0x0009E84C
		public string Action { get; private set; }

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x06002740 RID: 10048 RVA: 0x000A0658 File Offset: 0x0009E858
		// (set) Token: 0x06002741 RID: 10049 RVA: 0x000A0660 File Offset: 0x0009E860
		public int Balance { get; private set; }

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06002742 RID: 10050 RVA: 0x000A066C File Offset: 0x0009E86C
		// (set) Token: 0x06002743 RID: 10051 RVA: 0x000A0674 File Offset: 0x0009E874
		public int MaxQuantity { get; private set; }

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x06002744 RID: 10052 RVA: 0x000A0680 File Offset: 0x0009E880
		// (set) Token: 0x06002745 RID: 10053 RVA: 0x000A0688 File Offset: 0x0009E888
		public int MinQuantity { get; private set; }

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x06002746 RID: 10054 RVA: 0x000A0694 File Offset: 0x0009E894
		// (set) Token: 0x06002747 RID: 10055 RVA: 0x000A069C File Offset: 0x0009E89C
		public string Header { get; private set; }

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x06002748 RID: 10056 RVA: 0x000A06A8 File Offset: 0x0009E8A8
		// (set) Token: 0x06002749 RID: 10057 RVA: 0x000A06B0 File Offset: 0x0009E8B0
		public string Footer { get; private set; }

		// Token: 0x0600274A RID: 10058 RVA: 0x000A06BC File Offset: 0x0009E8BC
		public static bool operator ==(RedeemerItem lhs, RedeemerItem rhs)
		{
			if (rhs == null || lhs == null)
			{
				return rhs == null && lhs == null;
			}
			return lhs.Type == rhs.Type && lhs.Data == rhs.Data && lhs.Quantity == rhs.Quantity;
		}

		// Token: 0x0600274B RID: 10059 RVA: 0x000A0724 File Offset: 0x0009E924
		public static bool operator !=(RedeemerItem lhs, RedeemerItem rhs)
		{
			if (rhs == null || lhs == null)
			{
				return rhs != null || lhs != null;
			}
			return lhs.Type != rhs.Type || lhs.Data != rhs.Data || lhs.Quantity != rhs.Quantity;
		}

		// Token: 0x04001825 RID: 6181
		public static readonly int kUnknownBalance = -2;

		// Token: 0x04001826 RID: 6182
		private static List<RedeemerItem> _EmptyList = new List<RedeemerItem>();
	}
}
