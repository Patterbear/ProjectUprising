using System;
using UnityEngine;

// Token: 0x020003C7 RID: 967
public interface IPlayMakerEvent
{
	// Token: 0x060020BF RID: 8383
	GameObject[] GetRelevantGameObjects();

	// Token: 0x060020C0 RID: 8384
	void UpdateFsmEventData();
}
