using System;
using UnityEngine;

// Token: 0x02000718 RID: 1816
[ExecuteInEditMode]
public class PostRenderTextureCombine : MonoBehaviour
{
	// Token: 0x0600359E RID: 13726 RVA: 0x0012E85C File Offset: 0x0012CA5C
	private void OnRenderImage(RenderTexture src, RenderTexture dest)
	{
		Graphics.Blit(src, dest, this.mat);
	}

	// Token: 0x04003DC4 RID: 15812
	public Material mat;
}
