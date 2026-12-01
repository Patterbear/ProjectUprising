using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000DD RID: 221
public abstract class MB2_MeshBakerCommon : MB2_MeshBakerRoot
{
	// Token: 0x060007C4 RID: 1988 RVA: 0x00046EE0 File Offset: 0x000450E0
	public override List<GameObject> GetObjectsToCombine()
	{
		if (this.objsToMesh == null)
		{
			this.objsToMesh = new List<GameObject>();
		}
		return this.objsToMesh;
	}

	// Token: 0x060007C5 RID: 1989 RVA: 0x00046F00 File Offset: 0x00045100
	public void EnableDisableSourceObjectRenderers(bool show)
	{
		for (int i = 0; i < this.objsToMesh.Count; i++)
		{
			GameObject gameObject = this.objsToMesh[i];
			if (gameObject != null)
			{
				Renderer renderer = MB_Utility.GetRenderer(gameObject);
				if (renderer != null)
				{
					renderer.enabled = show;
				}
			}
		}
	}

	// Token: 0x060007C6 RID: 1990
	public abstract void ClearMesh();

	// Token: 0x060007C7 RID: 1991
	public abstract void DestroyMesh();

	// Token: 0x060007C8 RID: 1992
	public abstract int GetNumObjectsInCombined();

	// Token: 0x060007C9 RID: 1993
	public abstract int GetNumVerticesFor(GameObject go);

	// Token: 0x060007CA RID: 1994 RVA: 0x00046F5C File Offset: 0x0004515C
	public Mesh AddDeleteGameObjects(GameObject[] gos, GameObject[] deleteGOs)
	{
		if (this.textureBakeResults == null)
		{
			Debug.LogError("Material Bake Results is not set.");
			return null;
		}
		return this.AddDeleteGameObjects(gos, deleteGOs, true, this.textureBakeResults.fixOutOfBoundsUVs);
	}

	// Token: 0x060007CB RID: 1995 RVA: 0x00046F9C File Offset: 0x0004519C
	public Mesh AddDeleteGameObjects(GameObject[] gos, GameObject[] deleteGOs, bool disableRendererInSource)
	{
		if (this.textureBakeResults == null)
		{
			Debug.LogError("Material Bake Results is not set.");
			return null;
		}
		return this.AddDeleteGameObjects(gos, deleteGOs, disableRendererInSource, this.textureBakeResults.fixOutOfBoundsUVs);
	}

	// Token: 0x060007CC RID: 1996
	public abstract Mesh AddDeleteGameObjects(GameObject[] gos, GameObject[] deleteGOs, bool disableRendererInSource, bool fixOutOfBoundUVs);

	// Token: 0x060007CD RID: 1997
	public abstract bool CombinedMeshContains(GameObject go);

	// Token: 0x060007CE RID: 1998
	public abstract void UpdateGameObjects(GameObject[] gos, bool recalcBounds = true);

	// Token: 0x060007CF RID: 1999
	public abstract void Apply();

	// Token: 0x060007D0 RID: 2000
	public abstract void Apply(bool triangles, bool vertices, bool normals, bool tangents, bool uvs, bool colors, bool uv1, bool uv2, bool bones = false);

	// Token: 0x060007D1 RID: 2001
	public abstract void SaveMeshsToAssetDatabase(string folderPath, string newFileNameBase);

	// Token: 0x060007D2 RID: 2002
	public abstract void RebuildPrefab();

	// Token: 0x040005FF RID: 1535
	public List<GameObject> objsToMesh;

	// Token: 0x04000600 RID: 1536
	public bool useObjsToMeshFromTexBaker = true;

	// Token: 0x04000601 RID: 1537
	[HideInInspector]
	public GameObject resultPrefab;

	// Token: 0x04000602 RID: 1538
	[HideInInspector]
	public GameObject resultSceneObject;

	// Token: 0x04000603 RID: 1539
	[HideInInspector]
	public MB_RenderType renderType;

	// Token: 0x04000604 RID: 1540
	[HideInInspector]
	public MB2_OutputOptions outputOption;

	// Token: 0x04000605 RID: 1541
	[HideInInspector]
	public MB2_LightmapOptions lightmapOption = MB2_LightmapOptions.ignore_UV2;

	// Token: 0x04000606 RID: 1542
	[HideInInspector]
	public bool doNorm = true;

	// Token: 0x04000607 RID: 1543
	[HideInInspector]
	public bool doTan = true;

	// Token: 0x04000608 RID: 1544
	[HideInInspector]
	public bool doCol;

	// Token: 0x04000609 RID: 1545
	[HideInInspector]
	public bool doUV = true;

	// Token: 0x0400060A RID: 1546
	[HideInInspector]
	public bool doUV1;
}
