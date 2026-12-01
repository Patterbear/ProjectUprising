using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200045D RID: 1117
public struct LightingSetup
{
	// Token: 0x04002FFB RID: 12283
	public LightingProfileModel lightingModel;

	// Token: 0x04002FFC RID: 12284
	public List<Camera> sharedRTCameras;

	// Token: 0x04002FFD RID: 12285
	public Camera modelCamera;

	// Token: 0x04002FFE RID: 12286
	public bool enablePostFX;

	// Token: 0x04002FFF RID: 12287
	public bool isUI;
}
