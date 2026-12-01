using System;

// Token: 0x0200071D RID: 1821
public class VFXOverrideEvent : GameEvent
{
	// Token: 0x060035AB RID: 13739 RVA: 0x0012ED84 File Offset: 0x0012CF84
	public VFXOverrideEvent(int newLOD)
	{
		this.overrideLOD = newLOD;
	}

	// Token: 0x04003DD5 RID: 15829
	public int overrideLOD;
}
