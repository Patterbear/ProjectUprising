using System;
using UnityEngine;

// Token: 0x02000705 RID: 1797
[RequireComponent(typeof(Camera))]
public class CameraLightingProfileOverride : MonoBehaviour
{
	// Token: 0x06003536 RID: 13622 RVA: 0x0012ABB4 File Offset: 0x00128DB4
	private void OnPreRender()
	{
		this.didRevert = false;
		if (LightingUtils.inUI)
		{
			this.didRevert = true;
			LightingUtils.RevertLighting(true);
		}
	}

	// Token: 0x06003537 RID: 13623 RVA: 0x0012ABD4 File Offset: 0x00128DD4
	private void OnPostRender()
	{
		if (this.didRevert)
		{
			LightingUtils.RestoreLastUILighting();
		}
	}

	// Token: 0x04003D45 RID: 15685
	private bool didRevert;
}
