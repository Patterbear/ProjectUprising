using System;
using UnityEngine;

// Token: 0x02000309 RID: 777
public class InteractionSetHelper : MonoBehaviour
{
	// Token: 0x060019D4 RID: 6612 RVA: 0x000B181C File Offset: 0x000AFA1C
	private void OnDrawGizmos()
	{
		if (base.transform.parent == null || base.transform.parent.parent == null)
		{
			return;
		}
		ZoneHelper component = base.transform.parent.parent.GetComponent<ZoneHelper>();
		if (component == null)
		{
			return;
		}
		this.ShowInteractionSet(true);
	}

	// Token: 0x060019D5 RID: 6613 RVA: 0x000B1888 File Offset: 0x000AFA88
	private void ShowInteractionSet(bool show)
	{
		if (!Application.isPlaying)
		{
			foreach (Renderer renderer in base.GetComponentsInChildren<Renderer>())
			{
				renderer.enabled = show;
			}
		}
	}

	// Token: 0x040014A6 RID: 5286
	[HideInInspector]
	public GameObject selectedObject;
}
