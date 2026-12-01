using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020004B0 RID: 1200
	public abstract class MessengerMessage : IComparable<MessengerMessage>
	{
		// Token: 0x06001DFE RID: 7678 RVA: 0x0007E6A0 File Offset: 0x0007C8A0
		public MessengerMessage(int index, string cdn, Hashtable data = null)
		{
			string[] array = base.GetType().Name.Split(new char[46]);
			this.Prefab = array[array.Length - 1];
			this.SecondarySortKey = index;
			this.CDN = cdn;
			this.MessageID = string.Empty;
			this.Subject = string.Empty;
			this.ShortSubject = string.Empty;
			this.Title = string.Empty;
			this.CallToAction = string.Empty;
			this.CallToActionLabel = string.Empty;
			this.CallToActionButton = string.Empty;
			this.ReadTime = 0;
			this.Expiry = -1;
			this.ForceShow = false;
			Hashtable data2 = null;
			if (data != null)
			{
				this.SecondarySortKey = Dot.Integer("sk", data, this.SecondarySortKey);
				this.CDN = Dot.String("cdn", data, this.CDN);
				this.MessageID = Dot.String("mid", data, string.Empty);
				this.MessageType = Dot.String("mtype", data, string.Empty);
				this.Subject = Dot.Loc("subject", data, string.Empty);
				this.ShortSubject = Dot.Loc("short_subject", data, string.Empty);
				this.Title = Dot.Loc("title", data, string.Empty);
				this.CallToAction = Dot.String("cta", data, this.CallToAction);
				this.CallToActionLabel = Dot.String("ctalbl", data, this.CallToActionLabel);
				this.CallToActionButton = Dot.Loc("ctabtn", data, this.CallToActionButton);
				this.ReadTime = Dot.Integer("r", data, 0);
				this.Expiry = Dot.Integer("e", data, this.Expiry);
				this.TimeStamp = Dot.Integer("_ts", data, 0);
				this.ForceShow = Dot.Bool("fs", data, false);
				data2 = Dot.Object("g", data, null);
			}
			if (string.IsNullOrEmpty(this.ShortSubject))
			{
				this.ShortSubject = this.Subject;
			}
			this.Gift = new MessengerMessage.MessageGift(data2);
		}

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06001DFF RID: 7679 RVA: 0x0007E8B4 File Offset: 0x0007CAB4
		// (set) Token: 0x06001E00 RID: 7680 RVA: 0x0007E8BC File Offset: 0x0007CABC
		public virtual string Prefab { get; private set; }

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06001E01 RID: 7681 RVA: 0x0007E8C8 File Offset: 0x0007CAC8
		// (set) Token: 0x06001E02 RID: 7682 RVA: 0x0007E8D0 File Offset: 0x0007CAD0
		public string CDN { get; private set; }

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06001E03 RID: 7683 RVA: 0x0007E8DC File Offset: 0x0007CADC
		// (set) Token: 0x06001E04 RID: 7684 RVA: 0x0007E8E4 File Offset: 0x0007CAE4
		public string MessageID { get; private set; }

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06001E05 RID: 7685 RVA: 0x0007E8F0 File Offset: 0x0007CAF0
		// (set) Token: 0x06001E06 RID: 7686 RVA: 0x0007E8F8 File Offset: 0x0007CAF8
		public string MessageType { get; private set; }

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06001E07 RID: 7687 RVA: 0x0007E904 File Offset: 0x0007CB04
		// (set) Token: 0x06001E08 RID: 7688 RVA: 0x0007E90C File Offset: 0x0007CB0C
		public string Subject { get; private set; }

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06001E09 RID: 7689 RVA: 0x0007E918 File Offset: 0x0007CB18
		// (set) Token: 0x06001E0A RID: 7690 RVA: 0x0007E920 File Offset: 0x0007CB20
		public string ShortSubject { get; private set; }

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06001E0B RID: 7691 RVA: 0x0007E92C File Offset: 0x0007CB2C
		// (set) Token: 0x06001E0C RID: 7692 RVA: 0x0007E934 File Offset: 0x0007CB34
		public string Title { get; private set; }

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x06001E0D RID: 7693 RVA: 0x0007E940 File Offset: 0x0007CB40
		// (set) Token: 0x06001E0E RID: 7694 RVA: 0x0007E948 File Offset: 0x0007CB48
		public string CallToAction { get; private set; }

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06001E0F RID: 7695 RVA: 0x0007E954 File Offset: 0x0007CB54
		// (set) Token: 0x06001E10 RID: 7696 RVA: 0x0007E95C File Offset: 0x0007CB5C
		public string CallToActionButton { get; private set; }

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06001E11 RID: 7697 RVA: 0x0007E968 File Offset: 0x0007CB68
		// (set) Token: 0x06001E12 RID: 7698 RVA: 0x0007E970 File Offset: 0x0007CB70
		public string CallToActionLabel { get; private set; }

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06001E13 RID: 7699 RVA: 0x0007E97C File Offset: 0x0007CB7C
		// (set) Token: 0x06001E14 RID: 7700 RVA: 0x0007E984 File Offset: 0x0007CB84
		public int TimeStamp { get; set; }

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06001E15 RID: 7701 RVA: 0x0007E990 File Offset: 0x0007CB90
		// (set) Token: 0x06001E16 RID: 7702 RVA: 0x0007E998 File Offset: 0x0007CB98
		public int SecondarySortKey { get; private set; }

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06001E17 RID: 7703 RVA: 0x0007E9A4 File Offset: 0x0007CBA4
		// (set) Token: 0x06001E18 RID: 7704 RVA: 0x0007E9AC File Offset: 0x0007CBAC
		public int ReadTime { get; set; }

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06001E19 RID: 7705 RVA: 0x0007E9B8 File Offset: 0x0007CBB8
		// (set) Token: 0x06001E1A RID: 7706 RVA: 0x0007E9C0 File Offset: 0x0007CBC0
		public int Expiry { get; private set; }

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06001E1B RID: 7707 RVA: 0x0007E9CC File Offset: 0x0007CBCC
		// (set) Token: 0x06001E1C RID: 7708 RVA: 0x0007E9D4 File Offset: 0x0007CBD4
		public bool ForceShow { get; set; }

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06001E1D RID: 7709 RVA: 0x0007E9E0 File Offset: 0x0007CBE0
		// (set) Token: 0x06001E1E RID: 7710 RVA: 0x0007E9E8 File Offset: 0x0007CBE8
		public MessengerMessage.MessageGift Gift { get; private set; }

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06001E1F RID: 7711 RVA: 0x0007E9F4 File Offset: 0x0007CBF4
		public bool Read
		{
			get
			{
				return this.ReadTime > 0;
			}
		}

		// Token: 0x06001E20 RID: 7712 RVA: 0x0007EA00 File Offset: 0x0007CC00
		public void ClaimGift(Action<bool> cb = null)
		{
			bool flag = true;
			bool obj = false;
			if (Hub.Instance != null && this.Gift != null)
			{
				if (this.Gift.Claimed || this.Gift.Items.Count == 0)
				{
					obj = true;
				}
				else if (Hub.Instance != null)
				{
					Hub.Instance.MessageManager.ClaimGift(this.Gift, cb);
					flag = false;
				}
			}
			if (flag && cb != null)
			{
				cb(obj);
			}
		}

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x06001E21 RID: 7713 RVA: 0x0007EA94 File Offset: 0x0007CC94
		public virtual bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.MessageID) && !string.IsNullOrEmpty(this.Subject);
			}
		}

		// Token: 0x06001E22 RID: 7714 RVA: 0x0007EAC4 File Offset: 0x0007CCC4
		public override string ToString()
		{
			return string.Format("Valid:{7} Prefab:{0} ID:{1} Subject:{2} Title:{3} CallToAction:{6} Read:{4} Gift:{5} ForceShow:{8}", new object[]
			{
				this.Prefab,
				this.MessageID,
				this.Subject,
				this.Title,
				this.Read,
				(!this.Gift.IsValid) ? "No" : this.Gift.ToString(),
				this.CallToAction,
				this.IsValid,
				this.ForceShow
			});
		}

		// Token: 0x06001E23 RID: 7715 RVA: 0x0007EB64 File Offset: 0x0007CD64
		public int CompareTo(MessengerMessage other)
		{
			if (other == null)
			{
				return -1;
			}
			if (this == null)
			{
				return 1;
			}
			if (other.TimeStamp == this.TimeStamp)
			{
				return other.SecondarySortKey - this.SecondarySortKey;
			}
			return other.TimeStamp - this.TimeStamp;
		}

		// Token: 0x020004B1 RID: 1201
		public class MessageGift
		{
			// Token: 0x06001E24 RID: 7716 RVA: 0x0007EBB0 File Offset: 0x0007CDB0
			public MessageGift(Hashtable data = null)
			{
				this.Items = null;
				this.Box = string.Empty;
				this.ClaimUrl = string.Empty;
				this.Claimed = true;
				if (data != null)
				{
					this.Items = Dot.List<RedeemerItem>("items", data, null, false);
					this.Box = Dot.String("b", data, string.Empty);
					this.ClaimUrl = Dot.String("curl", data, string.Empty);
					this.Claimed = Dot.Bool("c", data, true);
				}
				if (this.Items == null)
				{
					this.Items = new List<RedeemerItem>();
				}
			}

			// Token: 0x1700040A RID: 1034
			// (get) Token: 0x06001E25 RID: 7717 RVA: 0x0007EC54 File Offset: 0x0007CE54
			public bool IsValid
			{
				get
				{
					return this.Items.Count > 0 && !string.IsNullOrEmpty(this.Box) && !string.IsNullOrEmpty(this.ClaimUrl);
				}
			}

			// Token: 0x06001E26 RID: 7718 RVA: 0x0007EC94 File Offset: 0x0007CE94
			public override string ToString()
			{
				return string.Format("Item Count:{0} Claimed:{1}", this.Items.Count, this.Claimed);
			}

			// Token: 0x1700040B RID: 1035
			// (get) Token: 0x06001E27 RID: 7719 RVA: 0x0007ECC8 File Offset: 0x0007CEC8
			// (set) Token: 0x06001E28 RID: 7720 RVA: 0x0007ECD0 File Offset: 0x0007CED0
			public List<RedeemerItem> Items { get; private set; }

			// Token: 0x1700040C RID: 1036
			// (get) Token: 0x06001E29 RID: 7721 RVA: 0x0007ECDC File Offset: 0x0007CEDC
			// (set) Token: 0x06001E2A RID: 7722 RVA: 0x0007ECE4 File Offset: 0x0007CEE4
			public string Box { get; private set; }

			// Token: 0x1700040D RID: 1037
			// (get) Token: 0x06001E2B RID: 7723 RVA: 0x0007ECF0 File Offset: 0x0007CEF0
			// (set) Token: 0x06001E2C RID: 7724 RVA: 0x0007ECF8 File Offset: 0x0007CEF8
			public string ClaimUrl { get; private set; }

			// Token: 0x1700040E RID: 1038
			// (get) Token: 0x06001E2D RID: 7725 RVA: 0x0007ED04 File Offset: 0x0007CF04
			// (set) Token: 0x06001E2E RID: 7726 RVA: 0x0007ED0C File Offset: 0x0007CF0C
			public bool Claimed { get; set; }
		}
	}
}
