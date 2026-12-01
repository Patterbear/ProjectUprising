using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000491 RID: 1169
	public class GachaGroup : Dot.IDotListItem
	{
		// Token: 0x06001D0F RID: 7439 RVA: 0x0007B3F0 File Offset: 0x000795F0
		public GachaGroup(int index, Hashtable data = null)
		{
			this.Name = string.Empty;
			Hashtable data2 = null;
			if (data != null)
			{
				this.Name = Dot.String("group", data, string.Empty);
				data2 = Dot.Object("set", data, null);
			}
			this.Set = new GachaSet(this.Name, index, data2);
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06001D10 RID: 7440 RVA: 0x0007B44C File Offset: 0x0007964C
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Name) && this.Set.IsValid;
			}
		}

		// Token: 0x06001D11 RID: 7441 RVA: 0x0007B47C File Offset: 0x0007967C
		public override string ToString()
		{
			return string.Format("Name:{0}\nSet:{1}", this.Name, this.Set);
		}

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06001D12 RID: 7442 RVA: 0x0007B494 File Offset: 0x00079694
		// (set) Token: 0x06001D13 RID: 7443 RVA: 0x0007B49C File Offset: 0x0007969C
		public string Name { get; private set; }

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06001D14 RID: 7444 RVA: 0x0007B4A8 File Offset: 0x000796A8
		// (set) Token: 0x06001D15 RID: 7445 RVA: 0x0007B4B0 File Offset: 0x000796B0
		public GachaSet Set { get; private set; }
	}
}
