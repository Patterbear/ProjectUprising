using System;

// Token: 0x020003B4 RID: 948
public class CharacterSelectionCompleteEvent : GameEvent
{
	// Token: 0x0600209B RID: 8347 RVA: 0x000CFAB8 File Offset: 0x000CDCB8
	public CharacterSelectionCompleteEvent(int cid)
	{
		this._characterID = cid;
	}

	// Token: 0x17000491 RID: 1169
	// (get) Token: 0x0600209C RID: 8348 RVA: 0x000CFAC8 File Offset: 0x000CDCC8
	public int characterID
	{
		get
		{
			return this._characterID;
		}
	}

	// Token: 0x040018DA RID: 6362
	private int _characterID;
}
