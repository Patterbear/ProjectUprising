using System;
using UnityEngine;

// Token: 0x020000E1 RID: 225
public class MB2_MultiMeshBaker : MB2_MeshBakerCommon
{
	// Token: 0x0600081A RID: 2074 RVA: 0x0004A1C0 File Offset: 0x000483C0
	public override void ClearMesh()
	{
		this._update_MB2_MeshCombiner();
		this.meshCombiner.ClearMesh();
	}

	// Token: 0x0600081B RID: 2075 RVA: 0x0004A1D4 File Offset: 0x000483D4
	public override void DestroyMesh()
	{
		this._update_MB2_MeshCombiner();
		this.meshCombiner.DestroyMesh();
	}

	// Token: 0x0600081C RID: 2076 RVA: 0x0004A1E8 File Offset: 0x000483E8
	public override int GetNumObjectsInCombined()
	{
		return this.meshCombiner.GetNumObjectsInCombined();
	}

	// Token: 0x0600081D RID: 2077 RVA: 0x0004A1F8 File Offset: 0x000483F8
	public override int GetNumVerticesFor(GameObject go)
	{
		return this.meshCombiner.GetNumVerticesFor(go);
	}

	// Token: 0x0600081E RID: 2078 RVA: 0x0004A208 File Offset: 0x00048408
	public override Mesh AddDeleteGameObjects(GameObject[] gos, GameObject[] deleteGOs, bool disableRendererInSource, bool fixOutOfBoundUVs)
	{
		if (this.resultSceneObject == null)
		{
			this.resultSceneObject = new GameObject("CombinedMesh-" + base.name);
		}
		this._update_MB2_MeshCombiner();
		return this.meshCombiner.AddDeleteGameObjects(gos, deleteGOs, disableRendererInSource, fixOutOfBoundUVs);
	}

	// Token: 0x0600081F RID: 2079 RVA: 0x0004A25C File Offset: 0x0004845C
	public override bool CombinedMeshContains(GameObject go)
	{
		return this.meshCombiner.CombinedMeshContains(go);
	}

	// Token: 0x06000820 RID: 2080 RVA: 0x0004A26C File Offset: 0x0004846C
	public override void UpdateGameObjects(GameObject[] gos, bool recalcBounds = true)
	{
		this._update_MB2_MeshCombiner();
		this.meshCombiner.UpdateGameObjects(gos, recalcBounds);
	}

	// Token: 0x06000821 RID: 2081 RVA: 0x0004A284 File Offset: 0x00048484
	public override void Apply()
	{
		this._update_MB2_MeshCombiner();
		this.meshCombiner.Apply();
	}

	// Token: 0x06000822 RID: 2082 RVA: 0x0004A298 File Offset: 0x00048498
	public override void Apply(bool triangles, bool vertices, bool normals, bool tangents, bool uvs, bool colors, bool uv1, bool uv2, bool bones = false)
	{
		this._update_MB2_MeshCombiner();
		this.meshCombiner.Apply(triangles, vertices, normals, tangents, uvs, colors, uv1, uv2, bones);
	}

	// Token: 0x06000823 RID: 2083 RVA: 0x0004A2C8 File Offset: 0x000484C8
	public override void SaveMeshsToAssetDatabase(string folderPath, string newFileNameBase)
	{
		this.meshCombiner.SaveMeshsToAssetDatabase(folderPath, newFileNameBase);
	}

	// Token: 0x06000824 RID: 2084 RVA: 0x0004A2D8 File Offset: 0x000484D8
	public override void RebuildPrefab()
	{
		if (this.renderType == MB_RenderType.skinnedMeshRenderer)
		{
			Debug.LogWarning("Prefab will not be updated for skinned mesh. This is because all bones need to be included in the prefab for it to be usefull.");
		}
		else
		{
			this.meshCombiner.RebuildPrefab(this.resultPrefab);
		}
	}

	// Token: 0x06000825 RID: 2085 RVA: 0x0004A314 File Offset: 0x00048514
	private void _update_MB2_MeshCombiner()
	{
		this.meshCombiner.name = base.name;
		this.meshCombiner.textureBakeResults = this.textureBakeResults;
		this.meshCombiner.resultSceneObject = this.resultSceneObject;
		this.meshCombiner.renderType = this.renderType;
		this.meshCombiner.outputOption = this.outputOption;
		this.meshCombiner.lightmapOption = this.lightmapOption;
		this.meshCombiner.doNorm = this.doNorm;
		this.meshCombiner.doTan = this.doTan;
		this.meshCombiner.doCol = this.doCol;
		this.meshCombiner.doUV = this.doUV;
		this.meshCombiner.doUV1 = this.doUV1;
	}

	// Token: 0x0400063F RID: 1599
	[HideInInspector]
	public MB2_MultiMeshCombiner meshCombiner = new MB2_MultiMeshCombiner();
}
