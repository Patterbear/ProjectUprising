using System;
using System.Collections;
using System.Collections.Generic;
using EB.IAP;

namespace EB.Sparx
{
	// Token: 0x02000583 RID: 1411
	public class PeriodicSubscription
	{
		// Token: 0x06002667 RID: 9831 RVA: 0x0009D7B8 File Offset: 0x0009B9B8
		public PeriodicSubscription(Item payout, Hashtable data)
		{
			this.Payout = payout;
			this.Name = Dot.String("name", data, string.Empty);
			this.Purchased = Dot.Bool("purchased", data, false);
			this.RemainingPeriods = Dot.Integer("periods_until_over", data, 0);
			this.LastPurchasedOffset = Dot.Integer("last_offset", data, -1);
			this.Resubscribable = Dot.Bool("resub", data, false);
			this.Period = Dot.Integer("period", data, -1);
			this.NumPeriods = Dot.Integer("num_periods", data, -1);
			this.Expiry = Dot.Integer("expiry", data, -1);
			this.PeriodItems = Dot.List<RedeemerItem>("period_items", data, RedeemerItem.EmptyList, false);
			this.ActivationItems = Dot.List<RedeemerItem>("activation_items", data, RedeemerItem.EmptyList, false);
			this.ClaimStates = Dot.List<PeriodicSubscription.PeriodClaimStatus, List<RedeemerItem>>("claims", data, this.PeriodItems, null, false);
			if (this.ClaimStates == null)
			{
				this.ClaimStates = new List<PeriodicSubscription.PeriodClaimStatus>();
			}
			Hashtable data2 = Dot.Object("upsale", data, null);
			this.Upsale = new PeriodicSubscription.UpsaleInfo(payout.CDN, data2);
			Hashtable data3 = Dot.Object("resub_upsale", data, null);
			this.ResubUpsale = new PeriodicSubscription.UpsaleInfo(payout.CDN, data3);
			this.RemainingDescriptionFormat = Dot.String("remaining_desc", data, string.Empty);
		}

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x06002668 RID: 9832 RVA: 0x0009D918 File Offset: 0x0009BB18
		// (set) Token: 0x06002669 RID: 9833 RVA: 0x0009D920 File Offset: 0x0009BB20
		public string Name { get; private set; }

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x0600266A RID: 9834 RVA: 0x0009D92C File Offset: 0x0009BB2C
		// (set) Token: 0x0600266B RID: 9835 RVA: 0x0009D934 File Offset: 0x0009BB34
		public bool Purchased { get; private set; }

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x0600266C RID: 9836 RVA: 0x0009D940 File Offset: 0x0009BB40
		// (set) Token: 0x0600266D RID: 9837 RVA: 0x0009D948 File Offset: 0x0009BB48
		public int RemainingPeriods { get; private set; }

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x0600266E RID: 9838 RVA: 0x0009D954 File Offset: 0x0009BB54
		// (set) Token: 0x0600266F RID: 9839 RVA: 0x0009D95C File Offset: 0x0009BB5C
		public int LastPurchasedOffset { get; private set; }

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x06002670 RID: 9840 RVA: 0x0009D968 File Offset: 0x0009BB68
		// (set) Token: 0x06002671 RID: 9841 RVA: 0x0009D970 File Offset: 0x0009BB70
		public bool Resubscribable { get; private set; }

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x06002672 RID: 9842 RVA: 0x0009D97C File Offset: 0x0009BB7C
		// (set) Token: 0x06002673 RID: 9843 RVA: 0x0009D984 File Offset: 0x0009BB84
		public PeriodicSubscription.UpsaleInfo Upsale { get; private set; }

		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x06002674 RID: 9844 RVA: 0x0009D990 File Offset: 0x0009BB90
		// (set) Token: 0x06002675 RID: 9845 RVA: 0x0009D998 File Offset: 0x0009BB98
		public PeriodicSubscription.UpsaleInfo ResubUpsale { get; private set; }

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x06002676 RID: 9846 RVA: 0x0009D9A4 File Offset: 0x0009BBA4
		// (set) Token: 0x06002677 RID: 9847 RVA: 0x0009D9AC File Offset: 0x0009BBAC
		private string RemainingDescriptionFormat { get; set; }

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x06002678 RID: 9848 RVA: 0x0009D9B8 File Offset: 0x0009BBB8
		// (set) Token: 0x06002679 RID: 9849 RVA: 0x0009D9C0 File Offset: 0x0009BBC0
		public int Period { get; private set; }

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x0600267A RID: 9850 RVA: 0x0009D9CC File Offset: 0x0009BBCC
		// (set) Token: 0x0600267B RID: 9851 RVA: 0x0009D9D4 File Offset: 0x0009BBD4
		public int NumPeriods { get; private set; }

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x0600267C RID: 9852 RVA: 0x0009D9E0 File Offset: 0x0009BBE0
		// (set) Token: 0x0600267D RID: 9853 RVA: 0x0009D9E8 File Offset: 0x0009BBE8
		public int Expiry { get; private set; }

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x0600267E RID: 9854 RVA: 0x0009D9F4 File Offset: 0x0009BBF4
		// (set) Token: 0x0600267F RID: 9855 RVA: 0x0009D9FC File Offset: 0x0009BBFC
		public List<RedeemerItem> PeriodItems { get; private set; }

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x06002680 RID: 9856 RVA: 0x0009DA08 File Offset: 0x0009BC08
		// (set) Token: 0x06002681 RID: 9857 RVA: 0x0009DA10 File Offset: 0x0009BC10
		public List<RedeemerItem> ActivationItems { get; private set; }

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x06002682 RID: 9858 RVA: 0x0009DA1C File Offset: 0x0009BC1C
		// (set) Token: 0x06002683 RID: 9859 RVA: 0x0009DA24 File Offset: 0x0009BC24
		public List<PeriodicSubscription.PeriodClaimStatus> ClaimStates { get; private set; }

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x06002684 RID: 9860 RVA: 0x0009DA30 File Offset: 0x0009BC30
		public int NextClaimTime
		{
			get
			{
				int now = Time.Now;
				int num = -1;
				int i = this.ClaimStates.Count - 1;
				while (i >= 0)
				{
					PeriodicSubscription.PeriodClaimStatus periodClaimStatus = this.ClaimStates[i];
					PeriodicSubscription.PeriodClaimStatus.ClaimState claimState = periodClaimStatus.GetClaimState(now);
					int num2 = -1;
					switch (claimState)
					{
					case PeriodicSubscription.PeriodClaimStatus.ClaimState.Claimable:
						num2 = periodClaimStatus.Expiry;
						break;
					case PeriodicSubscription.PeriodClaimStatus.ClaimState.Waiting:
						num2 = periodClaimStatus.Start;
						break;
					}
					IL_71:
					if (num == -1 || (num2 != -1 && num2 < num))
					{
						num = num2;
					}
					i--;
					continue;
					goto IL_71;
				}
				return num;
			}
		}

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x06002685 RID: 9861 RVA: 0x0009DAD4 File Offset: 0x0009BCD4
		public bool Claimable
		{
			get
			{
				int now = Time.Now;
				for (int i = 0; i < this.ClaimStates.Count; i++)
				{
					if (this.ClaimStates[i].GetClaimState(now) == PeriodicSubscription.PeriodClaimStatus.ClaimState.Claimable)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x06002686 RID: 9862 RVA: 0x0009DB20 File Offset: 0x0009BD20
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Name) && this.Period > 0 && this.PeriodItems.Count > 0;
			}
		}

		// Token: 0x06002687 RID: 9863 RVA: 0x0009DB5C File Offset: 0x0009BD5C
		public override string ToString()
		{
			return string.Format("{0} - Purchased:{1} Resubscribable:{2} Period:{3} NumPeriods:{4} Period Items:{5} Activation Items:{6}", new object[]
			{
				this.Name,
				this.Purchased,
				this.Resubscribable,
				this.Period,
				this.NumPeriods,
				this.PeriodItems.Count,
				this.ActivationItems.Count
			});
		}

		// Token: 0x06002688 RID: 9864 RVA: 0x0009DBE0 File Offset: 0x0009BDE0
		public string GetRemainingDescription(int count)
		{
			if (string.IsNullOrEmpty(this.RemainingDescriptionFormat))
			{
				return string.Empty;
			}
			string arg = string.Empty;
			if (count >= 0)
			{
				arg = count.ToString();
			}
			string text = string.Format(this.RemainingDescriptionFormat, arg);
			return text.Trim();
		}

		// Token: 0x040017CB RID: 6091
		public Item Payout;

		// Token: 0x02000584 RID: 1412
		public class UpsaleInfo
		{
			// Token: 0x06002689 RID: 9865 RVA: 0x0009DC2C File Offset: 0x0009BE2C
			public UpsaleInfo(string cdn = "", Hashtable data = null)
			{
				this.ImageS3 = true;
				this.Image = string.Empty;
				this.Description = string.Empty;
				this.CallToAction = string.Empty;
				this.CallToActionText = string.Empty;
				if (data != null)
				{
					this.ImageS3 = Dot.Bool("img_s3", data, this.ImageS3);
					this.Image = Dot.String("img", data, this.Image);
					if (!string.IsNullOrEmpty(this.Image) && this.ImageS3 && !string.IsNullOrEmpty(cdn))
					{
						this.Image = cdn + "/" + this.Image;
					}
					this.Description = Dot.String("txt", data, this.Description);
					this.CallToAction = Dot.String("cta", data, this.CallToAction);
					this.CallToActionText = Dot.String("cta_txt", data, this.CallToActionText);
				}
			}

			// Token: 0x0600268A RID: 9866 RVA: 0x0009DD28 File Offset: 0x0009BF28
			public override string ToString()
			{
				return string.Format("Image:{0}-{1} Desc:{2} CTA:{3} CTA Text:{4}", new object[]
				{
					(!this.ImageS3) ? string.Empty : "S3",
					this.Image,
					this.Description,
					this.CallToAction,
					this.CallToActionText
				});
			}

			// Token: 0x1700062C RID: 1580
			// (get) Token: 0x0600268B RID: 9867 RVA: 0x0009DD88 File Offset: 0x0009BF88
			// (set) Token: 0x0600268C RID: 9868 RVA: 0x0009DD90 File Offset: 0x0009BF90
			public bool ImageS3 { get; set; }

			// Token: 0x1700062D RID: 1581
			// (get) Token: 0x0600268D RID: 9869 RVA: 0x0009DD9C File Offset: 0x0009BF9C
			// (set) Token: 0x0600268E RID: 9870 RVA: 0x0009DDA4 File Offset: 0x0009BFA4
			public string Image { get; private set; }

			// Token: 0x1700062E RID: 1582
			// (get) Token: 0x0600268F RID: 9871 RVA: 0x0009DDB0 File Offset: 0x0009BFB0
			// (set) Token: 0x06002690 RID: 9872 RVA: 0x0009DDB8 File Offset: 0x0009BFB8
			public string Description { get; set; }

			// Token: 0x1700062F RID: 1583
			// (get) Token: 0x06002691 RID: 9873 RVA: 0x0009DDC4 File Offset: 0x0009BFC4
			// (set) Token: 0x06002692 RID: 9874 RVA: 0x0009DDCC File Offset: 0x0009BFCC
			public string CallToAction { get; set; }

			// Token: 0x17000630 RID: 1584
			// (get) Token: 0x06002693 RID: 9875 RVA: 0x0009DDD8 File Offset: 0x0009BFD8
			// (set) Token: 0x06002694 RID: 9876 RVA: 0x0009DDE0 File Offset: 0x0009BFE0
			public string CallToActionText { get; set; }
		}

		// Token: 0x02000585 RID: 1413
		public class PeriodClaimStatus : Dot.IDotListItem
		{
			// Token: 0x06002695 RID: 9877 RVA: 0x0009DDEC File Offset: 0x0009BFEC
			public PeriodClaimStatus(List<RedeemerItem> periodItems, Hashtable data)
			{
				this.Title = string.Empty;
				this.Offset = -1;
				this.Start = -1;
				this.Expiry = -1;
				this.Claimed = -1;
				this.Items = null;
				if (data != null)
				{
					this.Title = Dot.String("title", data, string.Empty);
					this.Offset = Dot.Integer("offset", data, -2);
					this.Start = Dot.Integer("start", data, -1);
					this.Expiry = Dot.Integer("expiry", data, -1);
					this.Claimed = Dot.Integer("claimed", data, -1);
					this.Items = Dot.List<RedeemerItem>("items", data, null, false);
				}
				if (this.Items == null)
				{
					this.Items = periodItems;
				}
			}

			// Token: 0x06002696 RID: 9878 RVA: 0x0009DEB8 File Offset: 0x0009C0B8
			public override string ToString()
			{
				return string.Format("{0}:{1} Start {2}, Expiry:{3} Title:{4}", new object[]
				{
					this.Offset,
					this.GetClaimState(Time.Now).ToString(),
					this.Start,
					this.Expiry,
					this.Title
				});
			}

			// Token: 0x06002697 RID: 9879 RVA: 0x0009DF20 File Offset: 0x0009C120
			public PeriodicSubscription.PeriodClaimStatus.ClaimState GetClaimState(int now)
			{
				if (this.Claimed >= 0)
				{
					return PeriodicSubscription.PeriodClaimStatus.ClaimState.Claimed;
				}
				if (this.Start > now)
				{
					return PeriodicSubscription.PeriodClaimStatus.ClaimState.Waiting;
				}
				if (this.Expiry <= now)
				{
					return PeriodicSubscription.PeriodClaimStatus.ClaimState.Missed;
				}
				return PeriodicSubscription.PeriodClaimStatus.ClaimState.Claimable;
			}

			// Token: 0x17000631 RID: 1585
			// (get) Token: 0x06002698 RID: 9880 RVA: 0x0009DF58 File Offset: 0x0009C158
			public bool IsValid
			{
				get
				{
					return this.Offset >= -1 && this.Start >= 0 && this.Expiry >= 0;
				}
			}

			// Token: 0x17000632 RID: 1586
			// (get) Token: 0x06002699 RID: 9881 RVA: 0x0009DF8C File Offset: 0x0009C18C
			// (set) Token: 0x0600269A RID: 9882 RVA: 0x0009DF94 File Offset: 0x0009C194
			public string Title { get; set; }

			// Token: 0x17000633 RID: 1587
			// (get) Token: 0x0600269B RID: 9883 RVA: 0x0009DFA0 File Offset: 0x0009C1A0
			// (set) Token: 0x0600269C RID: 9884 RVA: 0x0009DFA8 File Offset: 0x0009C1A8
			public int Offset { get; private set; }

			// Token: 0x17000634 RID: 1588
			// (get) Token: 0x0600269D RID: 9885 RVA: 0x0009DFB4 File Offset: 0x0009C1B4
			// (set) Token: 0x0600269E RID: 9886 RVA: 0x0009DFBC File Offset: 0x0009C1BC
			public int Start { get; set; }

			// Token: 0x17000635 RID: 1589
			// (get) Token: 0x0600269F RID: 9887 RVA: 0x0009DFC8 File Offset: 0x0009C1C8
			// (set) Token: 0x060026A0 RID: 9888 RVA: 0x0009DFD0 File Offset: 0x0009C1D0
			public int Expiry { get; set; }

			// Token: 0x17000636 RID: 1590
			// (get) Token: 0x060026A1 RID: 9889 RVA: 0x0009DFDC File Offset: 0x0009C1DC
			// (set) Token: 0x060026A2 RID: 9890 RVA: 0x0009DFE4 File Offset: 0x0009C1E4
			public int Claimed { get; set; }

			// Token: 0x17000637 RID: 1591
			// (get) Token: 0x060026A3 RID: 9891 RVA: 0x0009DFF0 File Offset: 0x0009C1F0
			// (set) Token: 0x060026A4 RID: 9892 RVA: 0x0009DFF8 File Offset: 0x0009C1F8
			public List<RedeemerItem> Items { get; private set; }

			// Token: 0x02000586 RID: 1414
			public enum ClaimState
			{
				// Token: 0x040017E6 RID: 6118
				Claimed,
				// Token: 0x040017E7 RID: 6119
				Claimable,
				// Token: 0x040017E8 RID: 6120
				Missed,
				// Token: 0x040017E9 RID: 6121
				Waiting
			}
		}
	}
}
