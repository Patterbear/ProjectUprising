using System;
using UnityEngine;

// Token: 0x020001FC RID: 508
public class EquipmentController : MonoBehaviour
{
	// Token: 0x0600119F RID: 4511 RVA: 0x00089C28 File Offset: 0x00087E28
	public virtual bool IsReady()
	{
		return false;
	}

	// Token: 0x060011A0 RID: 4512 RVA: 0x00089C2C File Offset: 0x00087E2C
	public virtual void Initialize()
	{
	}

	// Token: 0x04000DD7 RID: 3543
	[HideInInspector]
	public bool isInventory;
}
