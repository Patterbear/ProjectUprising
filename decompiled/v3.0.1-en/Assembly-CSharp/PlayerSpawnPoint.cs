using System;
using UnityEngine;

// Token: 0x020005D2 RID: 1490
public class PlayerSpawnPoint : MonoBehaviour
{
	// Token: 0x06002F41 RID: 12097 RVA: 0x00110D78 File Offset: 0x0010EF78
	private void Start()
	{
		if (base.GetComponent<Renderer>())
		{
			base.GetComponent<Renderer>().enabled = false;
		}
		else
		{
			Renderer componentInChildren = base.GetComponentInChildren<Renderer>();
			if (componentInChildren)
			{
				componentInChildren.enabled = false;
			}
		}
	}
}
