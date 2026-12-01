using System;

// Token: 0x020008CB RID: 2251
public class ElementTooltipData
{
	// Token: 0x17000AB4 RID: 2740
	// (get) Token: 0x0600433C RID: 17212 RVA: 0x00160800 File Offset: 0x0015EA00
	// (set) Token: 0x0600433D RID: 17213 RVA: 0x00160808 File Offset: 0x0015EA08
	public eElement ElementType
	{
		get
		{
			return this.type;
		}
		set
		{
			this.type = value;
		}
	}

	// Token: 0x0400499B RID: 18843
	private eElement type;
}
