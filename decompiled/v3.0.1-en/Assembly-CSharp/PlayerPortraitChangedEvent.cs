using System;
using EB.Sparx;

// Token: 0x0200042A RID: 1066
public class PlayerPortraitChangedEvent : GameEvent
{
	// Token: 0x06002202 RID: 8706 RVA: 0x000D11D8 File Offset: 0x000CF3D8
	public PlayerPortraitChangedEvent()
	{
	}

	// Token: 0x06002203 RID: 8707 RVA: 0x000D11E0 File Offset: 0x000CF3E0
	public PlayerPortraitChangedEvent(Id pid, int cid)
	{
		this.SetData(pid, cid);
	}

	// Token: 0x170004C5 RID: 1221
	// (get) Token: 0x06002204 RID: 8708 RVA: 0x000D11F0 File Offset: 0x000CF3F0
	// (set) Token: 0x06002205 RID: 8709 RVA: 0x000D11F8 File Offset: 0x000CF3F8
	public Id PlayerID { get; private set; }

	// Token: 0x170004C6 RID: 1222
	// (get) Token: 0x06002206 RID: 8710 RVA: 0x000D1204 File Offset: 0x000CF404
	// (set) Token: 0x06002207 RID: 8711 RVA: 0x000D120C File Offset: 0x000CF40C
	public int CharacterID { get; private set; }

	// Token: 0x06002208 RID: 8712 RVA: 0x000D1218 File Offset: 0x000CF418
	public void SetData(Id pid, int cid)
	{
		this.PlayerID = pid;
		this.CharacterID = cid;
	}
}
