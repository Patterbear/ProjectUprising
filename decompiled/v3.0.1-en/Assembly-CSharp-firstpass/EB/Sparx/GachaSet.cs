using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200048F RID: 1167
	public class GachaSet : Dot.IDotListItem
	{
		// Token: 0x06001CF6 RID: 7414 RVA: 0x0007AF64 File Offset: 0x00079164
		public GachaSet(string group, int index, Hashtable data = null)
		{
			this.Index = index;
			this.Version = string.Empty;
			this.Name = string.Empty;
			this.Group = group;
			this.AttractImages = new List<string>();
			this.PossiblePrizes = null;
			this.Boxes = new List<GachaBox>();
			if (data != null)
			{
				this.Version = Dot.String("version", data, string.Empty);
				this.Name = Dot.String("name", data, string.Empty);
				ArrayList arrayList = Dot.Array("attracts", data, null);
				if (arrayList != null)
				{
					foreach (object obj in arrayList)
					{
						if (obj is string)
						{
							this.AttractImages.Add(obj as string);
						}
					}
					this.AttractImages.Reverse();
				}
				this.PossiblePrizes = Hub.Instance.RedeemerManager.CreateOrFind("possiblePrizes", data, null);
				ArrayList arrayList2 = Dot.Array("boxes", data, null);
				if (arrayList2 != null)
				{
					for (int i = 0; i < arrayList2.Count; i++)
					{
						GachaBox gachaBox = new GachaBox(this, i, arrayList2[i] as Hashtable);
						if (gachaBox.IsValid)
						{
							this.Boxes.Add(gachaBox);
						}
					}
				}
				this.Priority = Dot.Integer("priority", data, 0);
			}
			if (this.PossiblePrizes == null)
			{
				this.PossiblePrizes = new List<RedeemerItem>();
			}
		}

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06001CF7 RID: 7415 RVA: 0x0007B11C File Offset: 0x0007931C
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Name) && !string.IsNullOrEmpty(this.Version);
			}
		}

		// Token: 0x06001CF8 RID: 7416 RVA: 0x0007B14C File Offset: 0x0007934C
		public override string ToString()
		{
			string text = string.Empty;
			text = text + "Name:" + this.Name + "\n";
			string text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\t\t\tIsValid:",
				this.IsValid,
				"\n"
			});
			text = text + "\t\t\tGroup:" + this.Group + "\n";
			text = text + "\t\t\tVersion:" + this.Version + "\n";
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\t\t\tBoxes:",
				this.Boxes.Count,
				"\n"
			});
			foreach (GachaBox gachaBox in this.Boxes)
			{
				text += gachaBox.ToString();
			}
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\t\t\tAttracts:",
				this.AttractImages.Count,
				"\n"
			});
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\t\t\tPossiblePrizes:",
				this.PossiblePrizes.Count,
				"\n"
			});
			return text;
		}

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06001CF9 RID: 7417 RVA: 0x0007B2D4 File Offset: 0x000794D4
		// (set) Token: 0x06001CFA RID: 7418 RVA: 0x0007B2DC File Offset: 0x000794DC
		public int Index { get; private set; }

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06001CFB RID: 7419 RVA: 0x0007B2E8 File Offset: 0x000794E8
		// (set) Token: 0x06001CFC RID: 7420 RVA: 0x0007B2F0 File Offset: 0x000794F0
		public string Name { get; private set; }

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06001CFD RID: 7421 RVA: 0x0007B2FC File Offset: 0x000794FC
		// (set) Token: 0x06001CFE RID: 7422 RVA: 0x0007B304 File Offset: 0x00079504
		public string Group { get; private set; }

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06001CFF RID: 7423 RVA: 0x0007B310 File Offset: 0x00079510
		// (set) Token: 0x06001D00 RID: 7424 RVA: 0x0007B318 File Offset: 0x00079518
		public string Version { get; private set; }

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06001D01 RID: 7425 RVA: 0x0007B324 File Offset: 0x00079524
		// (set) Token: 0x06001D02 RID: 7426 RVA: 0x0007B32C File Offset: 0x0007952C
		public List<string> AttractImages { get; private set; }

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06001D03 RID: 7427 RVA: 0x0007B338 File Offset: 0x00079538
		// (set) Token: 0x06001D04 RID: 7428 RVA: 0x0007B340 File Offset: 0x00079540
		public List<RedeemerItem> PossiblePrizes { get; private set; }

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06001D05 RID: 7429 RVA: 0x0007B34C File Offset: 0x0007954C
		// (set) Token: 0x06001D06 RID: 7430 RVA: 0x0007B354 File Offset: 0x00079554
		public List<GachaBox> Boxes { get; private set; }

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06001D07 RID: 7431 RVA: 0x0007B360 File Offset: 0x00079560
		// (set) Token: 0x06001D08 RID: 7432 RVA: 0x0007B368 File Offset: 0x00079568
		public int Priority { get; private set; }
	}
}
