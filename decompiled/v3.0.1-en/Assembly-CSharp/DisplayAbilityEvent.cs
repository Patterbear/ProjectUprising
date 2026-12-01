using System;

// Token: 0x020003B8 RID: 952
public class DisplayAbilityEvent : GameEvent
{
	// Token: 0x060020A5 RID: 8357 RVA: 0x000CFB50 File Offset: 0x000CDD50
	public DisplayAbilityEvent(int type)
	{
		this.abilityType = type;
	}

	// Token: 0x040018E1 RID: 6369
	public int abilityType;
}
