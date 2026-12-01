using System;
using UnityEngine;

// Token: 0x020000F3 RID: 243
[AddComponentMenu("NGUI/Interaction/Button Activate")]
public class UIButtonActivate : MonoBehaviour
{
	// Token: 0x060008BF RID: 2239 RVA: 0x00050B70 File Offset: 0x0004ED70
	private void OnClick()
	{
		if (this.target != null)
		{
			NGUITools.SetActive(this.target, this.state);
		}
	}

	// Token: 0x040006BC RID: 1724
	public GameObject target;

	// Token: 0x040006BD RID: 1725
	public bool state = true;
}
