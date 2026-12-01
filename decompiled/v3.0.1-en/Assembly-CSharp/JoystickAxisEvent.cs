using System;

// Token: 0x020003DA RID: 986
public class JoystickAxisEvent : GameEvent
{
	// Token: 0x06002125 RID: 8485 RVA: 0x000D0548 File Offset: 0x000CE748
	public JoystickAxisEvent(float x, float y)
	{
		this.XAxis = x;
		this.YAxis = y;
	}

	// Token: 0x170004B0 RID: 1200
	// (get) Token: 0x06002126 RID: 8486 RVA: 0x000D0560 File Offset: 0x000CE760
	// (set) Token: 0x06002127 RID: 8487 RVA: 0x000D0568 File Offset: 0x000CE768
	public float XAxis { get; private set; }

	// Token: 0x170004B1 RID: 1201
	// (get) Token: 0x06002128 RID: 8488 RVA: 0x000D0574 File Offset: 0x000CE774
	// (set) Token: 0x06002129 RID: 8489 RVA: 0x000D057C File Offset: 0x000CE77C
	public float YAxis { get; private set; }
}
