using System;

// Token: 0x0200055B RID: 1371
public class GameStateAttribute : Attribute
{
	// Token: 0x06002B8D RID: 11149 RVA: 0x000FEB4C File Offset: 0x000FCD4C
	public GameStateAttribute(eGameState state)
	{
		this.State = state;
	}

	// Token: 0x17000604 RID: 1540
	// (get) Token: 0x06002B8E RID: 11150 RVA: 0x000FEB5C File Offset: 0x000FCD5C
	// (set) Token: 0x06002B8F RID: 11151 RVA: 0x000FEB64 File Offset: 0x000FCD64
	public eGameState State { get; set; }
}
