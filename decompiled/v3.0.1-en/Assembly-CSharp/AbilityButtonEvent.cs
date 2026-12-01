using System;

// Token: 0x020003AD RID: 941
public class AbilityButtonEvent : GameEvent
{
	// Token: 0x06002087 RID: 8327 RVA: 0x000CF970 File Offset: 0x000CDB70
	public AbilityButtonEvent(int index, AbilityButtonEvent.eType type)
	{
		this.Index = index;
		this.Type = type;
	}

	// Token: 0x1700048F RID: 1167
	// (get) Token: 0x06002088 RID: 8328 RVA: 0x000CF988 File Offset: 0x000CDB88
	// (set) Token: 0x06002089 RID: 8329 RVA: 0x000CF990 File Offset: 0x000CDB90
	public int Index { get; private set; }

	// Token: 0x17000490 RID: 1168
	// (get) Token: 0x0600208A RID: 8330 RVA: 0x000CF99C File Offset: 0x000CDB9C
	// (set) Token: 0x0600208B RID: 8331 RVA: 0x000CF9A4 File Offset: 0x000CDBA4
	public AbilityButtonEvent.eType Type { get; private set; }

	// Token: 0x020003AE RID: 942
	public enum eType
	{
		// Token: 0x040018D1 RID: 6353
		Press,
		// Token: 0x040018D2 RID: 6354
		Release,
		// Token: 0x040018D3 RID: 6355
		Update
	}
}
