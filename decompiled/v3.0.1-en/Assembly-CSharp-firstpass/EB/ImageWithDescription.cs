using System;
using System.Collections;

namespace EB
{
	// Token: 0x02000362 RID: 866
	public class ImageWithDescription : Dot.IDotListItem
	{
		// Token: 0x06001548 RID: 5448 RVA: 0x00057500 File Offset: 0x00055700
		public ImageWithDescription(string cdn, Hashtable data = null)
		{
			this.S3 = Dot.Bool("s3", data, false);
			this.Image = Dot.String("img", data, string.Empty);
			this.Description = Dot.String("desc", data, string.Empty);
			if (!string.IsNullOrEmpty(this.Image) && this.S3 && !string.IsNullOrEmpty(cdn))
			{
				this.Image = cdn + "/" + this.Image;
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06001549 RID: 5449 RVA: 0x00057590 File Offset: 0x00055790
		// (set) Token: 0x0600154A RID: 5450 RVA: 0x00057598 File Offset: 0x00055798
		public bool S3 { get; private set; }

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x0600154B RID: 5451 RVA: 0x000575A4 File Offset: 0x000557A4
		// (set) Token: 0x0600154C RID: 5452 RVA: 0x000575AC File Offset: 0x000557AC
		public string Image { get; private set; }

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x0600154D RID: 5453 RVA: 0x000575B8 File Offset: 0x000557B8
		// (set) Token: 0x0600154E RID: 5454 RVA: 0x000575C0 File Offset: 0x000557C0
		public string Description { get; private set; }

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x0600154F RID: 5455 RVA: 0x000575CC File Offset: 0x000557CC
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Image) || !string.IsNullOrEmpty(this.Description);
			}
		}

		// Token: 0x06001550 RID: 5456 RVA: 0x000575FC File Offset: 0x000557FC
		public override string ToString()
		{
			return string.Format("Image:{0} Description:{1} ", this.Image, this.Description);
		}
	}
}
