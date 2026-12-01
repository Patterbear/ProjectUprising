using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000590 RID: 1424
	public class RateMyAppTrigger : Dot.IDotListItem
	{
		// Token: 0x06002707 RID: 9991 RVA: 0x0009FB58 File Offset: 0x0009DD58
		public RateMyAppTrigger(bool invalidIfNoRewards, Hashtable data = null)
		{
			this.InvalidIfNoRewards = invalidIfNoRewards;
			this.Version = string.Empty;
			this.Set = string.Empty;
			this.AskHappy = false;
			this.RateUrl = string.Empty;
			this.RateRewards = null;
			this.SuggestUrl = string.Empty;
			this.SuggestRewards = null;
			if (data != null)
			{
				this.Version = Dot.String("hash", data, this.Version);
				this.Set = Dot.String("set", data, this.Set);
				this.AskHappy = Dot.Bool("askHappy", data, this.AskHappy);
				this.RateUrl = Dot.String("url", data, this.RateUrl);
				this.RateRewards = Dot.List<RedeemerItem>("rrewards", data, this.RateRewards, false);
				this.SuggestUrl = Dot.String("suggest", data, this.SuggestUrl);
				this.SuggestRewards = Dot.List<RedeemerItem>("srewards", data, this.SuggestRewards, false);
			}
			if (this.RateRewards == null)
			{
				this.RateRewards = new List<RedeemerItem>();
			}
			if (this.SuggestRewards == null)
			{
				this.SuggestRewards = new List<RedeemerItem>();
			}
		}

		// Token: 0x06002708 RID: 9992 RVA: 0x0009FC88 File Offset: 0x0009DE88
		public RateMyAppTrigger(bool invalidIfNoRewards, string version, string set, bool askHappy, string rateUrl, List<RedeemerItem> rateRewards, string suggestUrl, List<RedeemerItem> suggestRewards)
		{
			this.InvalidIfNoRewards = invalidIfNoRewards;
			this.Version = version;
			this.Set = set;
			this.AskHappy = askHappy;
			this.RateUrl = rateUrl;
			this.RateRewards = rateRewards;
			this.SuggestUrl = suggestUrl;
			this.SuggestRewards = suggestRewards;
		}

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x06002709 RID: 9993 RVA: 0x0009FCD8 File Offset: 0x0009DED8
		public bool IsValid
		{
			get
			{
				return (!this.InvalidIfNoRewards || (this.RateRewards.Count != 0 && this.SuggestRewards.Count != 0)) && (!string.IsNullOrEmpty(this.Version) && !string.IsNullOrEmpty(this.Set) && !string.IsNullOrEmpty(this.RateUrl)) && !string.IsNullOrEmpty(this.SuggestUrl);
			}
		}

		// Token: 0x0600270A RID: 9994 RVA: 0x0009FD54 File Offset: 0x0009DF54
		public override string ToString()
		{
			return string.Format("Valid:{7} AskHappy:{0} RateUrl:{1} RateRewards:{2} SuggestionUrl:{3} SuggestionRewards:{4} Version:{5} Set:{6}", new object[]
			{
				this.AskHappy,
				this.RateUrl,
				this.RateRewards.Count,
				this.SuggestUrl,
				this.SuggestRewards.Count,
				this.Version,
				this.Set,
				this.IsValid
			});
		}

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x0600270B RID: 9995 RVA: 0x0009FDD8 File Offset: 0x0009DFD8
		// (set) Token: 0x0600270C RID: 9996 RVA: 0x0009FDE0 File Offset: 0x0009DFE0
		private bool InvalidIfNoRewards { get; set; }

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x0600270D RID: 9997 RVA: 0x0009FDEC File Offset: 0x0009DFEC
		// (set) Token: 0x0600270E RID: 9998 RVA: 0x0009FDF4 File Offset: 0x0009DFF4
		public string Version { get; private set; }

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x0600270F RID: 9999 RVA: 0x0009FE00 File Offset: 0x0009E000
		// (set) Token: 0x06002710 RID: 10000 RVA: 0x0009FE08 File Offset: 0x0009E008
		public string Set { get; private set; }

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x06002711 RID: 10001 RVA: 0x0009FE14 File Offset: 0x0009E014
		// (set) Token: 0x06002712 RID: 10002 RVA: 0x0009FE1C File Offset: 0x0009E01C
		public bool AskHappy { get; private set; }

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x06002713 RID: 10003 RVA: 0x0009FE28 File Offset: 0x0009E028
		// (set) Token: 0x06002714 RID: 10004 RVA: 0x0009FE30 File Offset: 0x0009E030
		public string RateUrl { get; private set; }

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x06002715 RID: 10005 RVA: 0x0009FE3C File Offset: 0x0009E03C
		// (set) Token: 0x06002716 RID: 10006 RVA: 0x0009FE44 File Offset: 0x0009E044
		public List<RedeemerItem> RateRewards { get; private set; }

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x06002717 RID: 10007 RVA: 0x0009FE50 File Offset: 0x0009E050
		// (set) Token: 0x06002718 RID: 10008 RVA: 0x0009FE58 File Offset: 0x0009E058
		public string SuggestUrl { get; private set; }

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x06002719 RID: 10009 RVA: 0x0009FE64 File Offset: 0x0009E064
		// (set) Token: 0x0600271A RID: 10010 RVA: 0x0009FE6C File Offset: 0x0009E06C
		public List<RedeemerItem> SuggestRewards { get; private set; }
	}
}
