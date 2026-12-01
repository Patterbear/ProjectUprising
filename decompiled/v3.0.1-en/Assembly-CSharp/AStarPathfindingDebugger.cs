using System;
using UnityEngine;

// Token: 0x02000285 RID: 645
[ExecuteInEditMode]
public class AStarPathfindingDebugger : MonoBehaviour
{
	// Token: 0x04001192 RID: 4498
	private const int DisplayAll = -1;

	// Token: 0x04001193 RID: 4499
	public bool allowNavMeshLoad = true;

	// Token: 0x04001194 RID: 4500
	public bool doDrawLines;

	// Token: 0x04001195 RID: 4501
	public bool doDrawMesh;

	// Token: 0x04001196 RID: 4502
	public int closeDistanceEdges = -1;

	// Token: 0x04001197 RID: 4503
	public bool doDrawEdgeTop;

	// Token: 0x04001198 RID: 4504
	public bool doDrawEdgeNormals;

	// Token: 0x04001199 RID: 4505
	public bool doDrawNodeCosts;

	// Token: 0x0400119A RID: 4506
	public bool doPrintNodeCosts;

	// Token: 0x0400119B RID: 4507
	public float navMeshAlpha = 0.5f;

	// Token: 0x0400119C RID: 4508
	public bool debugNavMeshExistence;

	// Token: 0x0400119D RID: 4509
	public bool tryLoadNavMeshIfNonExists;

	// Token: 0x0400119E RID: 4510
	public int displaySpecifiedRegion = -1;

	// Token: 0x0400119F RID: 4511
	public int displaySpecifiedTriangle = -1;

	// Token: 0x040011A0 RID: 4512
	public bool logSpecifiedTriangleInfo;
}
