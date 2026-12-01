using System;

// Token: 0x020003C5 RID: 965
public class GameStateChangedEvent : GameEvent
{
	// Token: 0x060020BD RID: 8381 RVA: 0x000CFD34 File Offset: 0x000CDF34
	public GameStateChangedEvent(eGameState oldState, eGameState newState)
	{
		this.oldState = oldState;
		this.newState = newState;
	}

	// Token: 0x040018F7 RID: 6391
	public eGameState oldState;

	// Token: 0x040018F8 RID: 6392
	public eGameState newState;
}
