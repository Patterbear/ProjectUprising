using System;
using EB.Sparx;

// Token: 0x020003F6 RID: 1014
public class DungeonCompleteEvent : GameEvent
{
	// Token: 0x06002163 RID: 8547 RVA: 0x000D09BC File Offset: 0x000CEBBC
	public DungeonCompleteEvent(DungeonModel dungeonComplete, TaskBase task)
	{
		this.dungeonComplete = dungeonComplete;
		this.task = task;
	}

	// Token: 0x04001958 RID: 6488
	public DungeonModel dungeonComplete;

	// Token: 0x04001959 RID: 6489
	public TaskBase task;
}
