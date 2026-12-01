using System;
using UnityEngine;

// Token: 0x020002FD RID: 765
public class LinearFog : MonoBehaviour
{
	// Token: 0x06001977 RID: 6519 RVA: 0x000B0508 File Offset: 0x000AE708
	public void Start()
	{
		this._mainCamera = GameObject.Find("Main Camera").GetComponent<Camera>();
		RenderSettings.fogMode = FogMode.Linear;
		RenderSettings.fogStartDistance = this.linearFogStart;
		RenderSettings.fogEndDistance = this.linearFogEnd;
		this.oldNearClipPlane = this._mainCamera.nearClipPlane;
		this.oldFarClipPlane = this._mainCamera.farClipPlane;
		this._mainCamera.nearClipPlane = this.nearClipPlane;
		this._mainCamera.farClipPlane = this.farClipPlane;
		RenderSettings.fog = true;
	}

	// Token: 0x06001978 RID: 6520 RVA: 0x000B0590 File Offset: 0x000AE790
	public void updateLinearFogParams()
	{
		RenderSettings.fogStartDistance = this.linearFogStart;
		RenderSettings.fogEndDistance = this.linearFogEnd;
		this._mainCamera.nearClipPlane = this.nearClipPlane;
		this._mainCamera.farClipPlane = this.farClipPlane;
	}

	// Token: 0x06001979 RID: 6521 RVA: 0x000B05D8 File Offset: 0x000AE7D8
	public void disableLinearFog()
	{
		RenderSettings.fog = false;
		this._mainCamera.nearClipPlane = this.oldNearClipPlane;
		this._mainCamera.farClipPlane = this.oldFarClipPlane;
	}

	// Token: 0x0400146F RID: 5231
	public float linearFogStart = 110f;

	// Token: 0x04001470 RID: 5232
	public float linearFogEnd = 128f;

	// Token: 0x04001471 RID: 5233
	public float nearClipPlane = 0.3f;

	// Token: 0x04001472 RID: 5234
	public float farClipPlane = 128f;

	// Token: 0x04001473 RID: 5235
	public float oldNearClipPlane;

	// Token: 0x04001474 RID: 5236
	public float oldFarClipPlane;

	// Token: 0x04001475 RID: 5237
	private Camera _mainCamera;
}
