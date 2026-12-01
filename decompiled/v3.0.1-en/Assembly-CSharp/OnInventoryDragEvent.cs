using System;

// Token: 0x020003EB RID: 1003
public class OnInventoryDragEvent : GameEvent
{
	// Token: 0x0600214D RID: 8525 RVA: 0x000D0864 File Offset: 0x000CEA64
	public OnInventoryDragEvent(eItemSlot itemType, bool isDragging)
	{
		this.itemType = itemType;
		this.isDragging = isDragging;
	}

	// Token: 0x04001947 RID: 6471
	public eItemSlot itemType;

	// Token: 0x04001948 RID: 6472
	public bool isDragging;
}
