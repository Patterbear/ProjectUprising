using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000496 RID: 1174
	public class GameStoreTag : Dot.IDotListItem
	{
		// Token: 0x06001D2F RID: 7471 RVA: 0x0007BCEC File Offset: 0x00079EEC
		public GameStoreTag(Hashtable data = null)
		{
			this.Source = new Hashtable();
			this.Name = string.Empty;
			this.Description = string.Empty;
			this.Colour = Color.white;
			if (data != null)
			{
				this.Source = data;
				this.Name = Dot.String("name", data, this.Name);
				this.Description = Dot.String("desc", data, this.Description);
				this.Colour = Dot.Colour("clr", data, this.Colour);
			}
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06001D30 RID: 7472 RVA: 0x0007BD80 File Offset: 0x00079F80
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Name);
			}
		}

		// Token: 0x06001D31 RID: 7473 RVA: 0x0007BD90 File Offset: 0x00079F90
		public override string ToString()
		{
			return string.Format("{0} - Description:{1} Colour:{2}", this.Name, this.Description, this.Colour);
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06001D32 RID: 7474 RVA: 0x0007BDC0 File Offset: 0x00079FC0
		// (set) Token: 0x06001D33 RID: 7475 RVA: 0x0007BDC8 File Offset: 0x00079FC8
		public Hashtable Source { get; private set; }

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06001D34 RID: 7476 RVA: 0x0007BDD4 File Offset: 0x00079FD4
		// (set) Token: 0x06001D35 RID: 7477 RVA: 0x0007BDDC File Offset: 0x00079FDC
		public string Name { get; private set; }

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06001D36 RID: 7478 RVA: 0x0007BDE8 File Offset: 0x00079FE8
		// (set) Token: 0x06001D37 RID: 7479 RVA: 0x0007BDF0 File Offset: 0x00079FF0
		public string Description { get; private set; }

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06001D38 RID: 7480 RVA: 0x0007BDFC File Offset: 0x00079FFC
		// (set) Token: 0x06001D39 RID: 7481 RVA: 0x0007BE04 File Offset: 0x0007A004
		public Color Colour { get; private set; }
	}
}
