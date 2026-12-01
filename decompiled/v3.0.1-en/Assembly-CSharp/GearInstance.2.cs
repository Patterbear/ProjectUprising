using System;

// Token: 0x02000578 RID: 1400
public abstract class GearInstance<T> : GearInstance where T : GearModel
{
	// Token: 0x1700064B RID: 1611
	// (get) Token: 0x06002D46 RID: 11590
	public abstract T Model { get; }

	// Token: 0x1700064C RID: 1612
	// (get) Token: 0x06002D47 RID: 11591 RVA: 0x00106E74 File Offset: 0x00105074
	public sealed override GearModel GearModel
	{
		get
		{
			return this.Model;
		}
	}
}
