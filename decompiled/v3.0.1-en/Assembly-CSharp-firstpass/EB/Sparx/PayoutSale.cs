using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x0200057A RID: 1402
	public class PayoutSale
	{
		// Token: 0x06002600 RID: 9728 RVA: 0x0009B8B8 File Offset: 0x00099AB8
		public PayoutSale(Hashtable data, string cdn)
		{
			this.Title = string.Empty;
			this.Description = string.Empty;
			this.ChevronS3 = true;
			this.Chevron = string.Empty;
			this.ImageS3 = true;
			this.Image = string.Empty;
			this.FlashS3 = true;
			this.Flash = string.Empty;
			this.Colour = Color.white;
			this.Notification = string.Empty;
			this.EndTime = 0;
			if (data != null)
			{
				this.Title = Dot.String("title", data, string.Empty);
				this.Description = Dot.String("desc", data, string.Empty);
				this.ChevronS3 = Dot.Bool("cs3", data, this.ChevronS3);
				this.Chevron = Dot.String("chevron", data, string.Empty);
				if (!string.IsNullOrEmpty(this.Chevron) && this.ChevronS3 && !string.IsNullOrEmpty(cdn))
				{
					this.Chevron = cdn + "/" + this.Chevron;
				}
				this.ImageS3 = Dot.Bool("is3", data, this.ImageS3);
				this.Image = Dot.String("image", data, string.Empty);
				if (!string.IsNullOrEmpty(this.Image) && this.ImageS3 && !string.IsNullOrEmpty(cdn))
				{
					this.Image = cdn + "/" + this.Image;
				}
				this.FlashS3 = Dot.Bool("fs3", data, this.ImageS3);
				this.Flash = Dot.String("flash", data, string.Empty);
				if (!string.IsNullOrEmpty(this.Flash) && this.FlashS3 && !string.IsNullOrEmpty(cdn))
				{
					this.Flash = cdn + "/" + this.Flash;
				}
				this.Colour = Dot.Colour("colour", data, Color.white);
				this.Notification = Dot.String("notification", data, string.Empty);
				this.Banner = new PayoutSale.PayoutBanner(Dot.Object("banner", data, null), cdn);
				this.EndTime = Dot.Integer("endtime", data, 0);
			}
			else
			{
				this.Banner = new PayoutSale.PayoutBanner(null, cdn);
			}
		}

		// Token: 0x06002601 RID: 9729 RVA: 0x0009BB0C File Offset: 0x00099D0C
		public override string ToString()
		{
			return string.Format("{0}:{1} Chevron:{7} Image:{2} Flash:{3} Colour:{4} Notification:{5} Banner:{6}", new object[]
			{
				this.Title,
				this.Description,
				this.Image,
				this.Flash,
				this.Colour,
				this.Notification,
				this.Banner,
				this.Chevron
			});
		}

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x06002602 RID: 9730 RVA: 0x0009BB78 File Offset: 0x00099D78
		// (set) Token: 0x06002603 RID: 9731 RVA: 0x0009BB80 File Offset: 0x00099D80
		public string Title { get; private set; }

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x06002604 RID: 9732 RVA: 0x0009BB8C File Offset: 0x00099D8C
		// (set) Token: 0x06002605 RID: 9733 RVA: 0x0009BB94 File Offset: 0x00099D94
		public string Description { get; private set; }

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x06002606 RID: 9734 RVA: 0x0009BBA0 File Offset: 0x00099DA0
		// (set) Token: 0x06002607 RID: 9735 RVA: 0x0009BBA8 File Offset: 0x00099DA8
		public bool ChevronS3 { get; private set; }

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x06002608 RID: 9736 RVA: 0x0009BBB4 File Offset: 0x00099DB4
		// (set) Token: 0x06002609 RID: 9737 RVA: 0x0009BBBC File Offset: 0x00099DBC
		public string Chevron { get; private set; }

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x0600260A RID: 9738 RVA: 0x0009BBC8 File Offset: 0x00099DC8
		// (set) Token: 0x0600260B RID: 9739 RVA: 0x0009BBD0 File Offset: 0x00099DD0
		public bool ImageS3 { get; private set; }

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x0600260C RID: 9740 RVA: 0x0009BBDC File Offset: 0x00099DDC
		// (set) Token: 0x0600260D RID: 9741 RVA: 0x0009BBE4 File Offset: 0x00099DE4
		public string Image { get; private set; }

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x0600260E RID: 9742 RVA: 0x0009BBF0 File Offset: 0x00099DF0
		// (set) Token: 0x0600260F RID: 9743 RVA: 0x0009BBF8 File Offset: 0x00099DF8
		public bool FlashS3 { get; private set; }

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x06002610 RID: 9744 RVA: 0x0009BC04 File Offset: 0x00099E04
		// (set) Token: 0x06002611 RID: 9745 RVA: 0x0009BC0C File Offset: 0x00099E0C
		public string Flash { get; private set; }

		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x06002612 RID: 9746 RVA: 0x0009BC18 File Offset: 0x00099E18
		// (set) Token: 0x06002613 RID: 9747 RVA: 0x0009BC20 File Offset: 0x00099E20
		public Color Colour { get; private set; }

		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x06002614 RID: 9748 RVA: 0x0009BC2C File Offset: 0x00099E2C
		// (set) Token: 0x06002615 RID: 9749 RVA: 0x0009BC34 File Offset: 0x00099E34
		public string Notification { get; private set; }

		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x06002616 RID: 9750 RVA: 0x0009BC40 File Offset: 0x00099E40
		// (set) Token: 0x06002617 RID: 9751 RVA: 0x0009BC48 File Offset: 0x00099E48
		public PayoutSale.PayoutBanner Banner { get; private set; }

		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x06002618 RID: 9752 RVA: 0x0009BC54 File Offset: 0x00099E54
		// (set) Token: 0x06002619 RID: 9753 RVA: 0x0009BC5C File Offset: 0x00099E5C
		public int EndTime { get; private set; }

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x0600261A RID: 9754 RVA: 0x0009BC68 File Offset: 0x00099E68
		public int SecondsRemaining
		{
			get
			{
				int result = -1;
				if (this.EndTime > 0)
				{
					result = this.EndTime - Time.Now;
				}
				return result;
			}
		}

		// Token: 0x0200057B RID: 1403
		public class PayoutBanner
		{
			// Token: 0x0600261B RID: 9755 RVA: 0x0009BC94 File Offset: 0x00099E94
			public PayoutBanner(Hashtable data, string cdn)
			{
				this.Title = string.Empty;
				this.SubTitle = string.Empty;
				this.ChevronS3 = true;
				this.Chevron = string.Empty;
				this.ImageS3 = true;
				this.Image = string.Empty;
				if (data != null)
				{
					this.Title = Dot.String("title", data, string.Empty);
					this.SubTitle = Dot.String("subtitle", data, string.Empty);
					this.ChevronS3 = Dot.Bool("cs3", data, this.ChevronS3);
					this.Chevron = Dot.String("chevron", data, string.Empty);
					if (!string.IsNullOrEmpty(this.Chevron) && this.ChevronS3 && !string.IsNullOrEmpty(cdn))
					{
						this.Chevron = cdn + "/" + this.Chevron;
					}
					this.ImageS3 = Dot.Bool("is3", data, this.ImageS3);
					this.Image = Dot.String("image", data, string.Empty);
					if (!string.IsNullOrEmpty(this.Image) && this.ImageS3 && !string.IsNullOrEmpty(cdn))
					{
						this.Image = cdn + "/" + this.Image;
					}
				}
			}

			// Token: 0x0600261C RID: 9756 RVA: 0x0009BDE8 File Offset: 0x00099FE8
			public override string ToString()
			{
				return string.Format("{0}:{1} Image:{2} Chevron:{3}", new object[]
				{
					this.Title,
					this.SubTitle,
					this.Image,
					this.Chevron
				});
			}

			// Token: 0x1700060B RID: 1547
			// (get) Token: 0x0600261D RID: 9757 RVA: 0x0009BE2C File Offset: 0x0009A02C
			// (set) Token: 0x0600261E RID: 9758 RVA: 0x0009BE34 File Offset: 0x0009A034
			public string Title { get; private set; }

			// Token: 0x1700060C RID: 1548
			// (get) Token: 0x0600261F RID: 9759 RVA: 0x0009BE40 File Offset: 0x0009A040
			// (set) Token: 0x06002620 RID: 9760 RVA: 0x0009BE48 File Offset: 0x0009A048
			public string SubTitle { get; private set; }

			// Token: 0x1700060D RID: 1549
			// (get) Token: 0x06002621 RID: 9761 RVA: 0x0009BE54 File Offset: 0x0009A054
			// (set) Token: 0x06002622 RID: 9762 RVA: 0x0009BE5C File Offset: 0x0009A05C
			public bool ChevronS3 { get; private set; }

			// Token: 0x1700060E RID: 1550
			// (get) Token: 0x06002623 RID: 9763 RVA: 0x0009BE68 File Offset: 0x0009A068
			// (set) Token: 0x06002624 RID: 9764 RVA: 0x0009BE70 File Offset: 0x0009A070
			public string Chevron { get; private set; }

			// Token: 0x1700060F RID: 1551
			// (get) Token: 0x06002625 RID: 9765 RVA: 0x0009BE7C File Offset: 0x0009A07C
			// (set) Token: 0x06002626 RID: 9766 RVA: 0x0009BE84 File Offset: 0x0009A084
			public bool ImageS3 { get; private set; }

			// Token: 0x17000610 RID: 1552
			// (get) Token: 0x06002627 RID: 9767 RVA: 0x0009BE90 File Offset: 0x0009A090
			// (set) Token: 0x06002628 RID: 9768 RVA: 0x0009BE98 File Offset: 0x0009A098
			public string Image { get; private set; }
		}
	}
}
