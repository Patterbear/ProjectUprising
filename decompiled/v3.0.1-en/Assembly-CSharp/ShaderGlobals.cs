using System;
using UnityEngine;

// Token: 0x02000719 RID: 1817
[ExecuteInEditMode]
public class ShaderGlobals : MonoBehaviour
{
	// Token: 0x060035A0 RID: 13728 RVA: 0x0012E8AC File Offset: 0x0012CAAC
	public void Awake()
	{
		this.Apply();
	}

	// Token: 0x060035A1 RID: 13729 RVA: 0x0012E8B4 File Offset: 0x0012CAB4
	public void Apply()
	{
		Shader.SetGlobalColor("_FogColor", this.FogColor);
		Vector4 vec;
		vec.x = this.FogDistStart;
		vec.y = 1f / (this.FogDistEnd - this.FogDistStart);
		vec.z = this.GroundHeight + this.FogHeightEnd;
		vec.w = 1f / (this.FogHeightEnd - this.FogHeightStart);
		Shader.SetGlobalVector("_FogParams", vec);
	}

	// Token: 0x04003DC5 RID: 15813
	public Color FogColor = new Color(1f, 1f, 1f, 0f);

	// Token: 0x04003DC6 RID: 15814
	public float FogDistStart = 35f;

	// Token: 0x04003DC7 RID: 15815
	public float FogDistEnd = 50f;

	// Token: 0x04003DC8 RID: 15816
	public float FogHeightStart;

	// Token: 0x04003DC9 RID: 15817
	public float FogHeightEnd;

	// Token: 0x04003DCA RID: 15818
	public float GroundHeight;
}
