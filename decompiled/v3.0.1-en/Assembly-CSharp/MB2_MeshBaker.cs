using System;
using UnityEngine;

// Token: 0x020000D8 RID: 216
public class MB2_MeshBaker : MB2_MeshBakerCommon
{
	// Token: 0x060007AF RID: 1967 RVA: 0x00046B14 File Offset: 0x00044D14
	public bool doUV2()
	{
		return this.meshCombiner.doUV2();
	}

	// Token: 0x060007B0 RID: 1968 RVA: 0x00046B24 File Offset: 0x00044D24
	public Mesh GetMesh()
	{
		return this.meshCombiner.GetMesh();
	}

	// Token: 0x060007B1 RID: 1969 RVA: 0x00046B34 File Offset: 0x00044D34
	public int GetLightmapIndex()
	{
		return this.meshCombiner.GetLightmapIndex();
	}

	// Token: 0x060007B2 RID: 1970 RVA: 0x00046B44 File Offset: 0x00044D44
	public override void ClearMesh()
	{
		this._update_MB2_MeshCombiner();
		this.meshCombiner.ClearMesh();
	}

	// Token: 0x060007B3 RID: 1971 RVA: 0x00046B58 File Offset: 0x00044D58
	public override void DestroyMesh()
	{
		this._update_MB2_MeshCombiner();
		this.meshCombiner.DestroyMesh();
	}

	// Token: 0x060007B4 RID: 1972 RVA: 0x00046B6C File Offset: 0x00044D6C
	public GameObject DetatchMesh(string groupName = "", string layerName = "Obstacle")
	{
		this.meshCombiner.DetatchMesh();
		this._newChild.layer = LayerMask.NameToLayer(layerName);
		this._newChild.name = "MergedMesh_" + groupName;
		return this._newChild;
	}

	// Token: 0x060007B5 RID: 1973 RVA: 0x00046BB4 File Offset: 0x00044DB4
	public void BuildSceneMeshObject()
	{
		if (this.resultSceneObject == null)
		{
			this.resultSceneObject = new GameObject("CombinedMesh-" + base.name);
		}
		this._update_MB2_MeshCombiner();
		this._newChild = MB_Utility.buildSceneMeshObject(this.resultSceneObject, this.meshCombiner, this.meshCombiner.GetMesh(), false);
		this._update_MB2_MeshCombiner();
	}

	// Token: 0x060007B6 RID: 1974 RVA: 0x00046C1C File Offset: 0x00044E1C
	public override int GetNumObjectsInCombined()
	{
		return this.meshCombiner.GetNumObjectsInCombined();
	}

	// Token: 0x060007B7 RID: 1975 RVA: 0x00046C2C File Offset: 0x00044E2C
	public override int GetNumVerticesFor(GameObject go)
	{
		return this.meshCombiner.GetNumVerticesFor(go);
	}

	// Token: 0x060007B8 RID: 1976 RVA: 0x00046C3C File Offset: 0x00044E3C
	public override Mesh AddDeleteGameObjects(GameObject[] gos, GameObject[] deleteGOs, bool disableRendererInSource, bool fixOutOfBoundUVs)
	{
		if (this.meshCombiner.outputOption == MB2_OutputOptions.bakeIntoSceneObject || (this.meshCombiner.outputOption == MB2_OutputOptions.bakeIntoPrefab && this.meshCombiner.renderType == MB_RenderType.skinnedMeshRenderer))
		{
			this.BuildSceneMeshObject();
		}
		this._update_MB2_MeshCombiner();
		return this.meshCombiner.AddDeleteGameObjects(gos, deleteGOs, disableRendererInSource, fixOutOfBoundUVs);
	}

	// Token: 0x060007B9 RID: 1977 RVA: 0x00046C9C File Offset: 0x00044E9C
	public override bool CombinedMeshContains(GameObject go)
	{
		return this.meshCombiner.CombinedMeshContains(go);
	}

	// Token: 0x060007BA RID: 1978 RVA: 0x00046CAC File Offset: 0x00044EAC
	public override void UpdateGameObjects(GameObject[] gos, bool recalcBounds = true)
	{
		this._update_MB2_MeshCombiner();
		this.meshCombiner.UpdateGameObjects(gos, recalcBounds);
	}

	// Token: 0x060007BB RID: 1979 RVA: 0x00046CC4 File Offset: 0x00044EC4
	public override void Apply()
	{
		this._update_MB2_MeshCombiner();
		this.meshCombiner.Apply();
	}

	// Token: 0x060007BC RID: 1980 RVA: 0x00046CD8 File Offset: 0x00044ED8
	[Obsolete("ApplyAll is deprecated, please use Apply instead.")]
	public void ApplyAll()
	{
		this._update_MB2_MeshCombiner();
		this.meshCombiner.Apply();
	}

	// Token: 0x060007BD RID: 1981 RVA: 0x00046CEC File Offset: 0x00044EEC
	public override void Apply(bool triangles, bool vertices, bool normals, bool tangents, bool uvs, bool colors, bool uv1, bool uv2, bool bones = false)
	{
		this._update_MB2_MeshCombiner();
		this.meshCombiner.Apply(triangles, vertices, normals, tangents, uvs, colors, uv1, uv2, bones);
	}

	// Token: 0x060007BE RID: 1982 RVA: 0x00046D1C File Offset: 0x00044F1C
	public void UpdateSkinnedMeshApproximateBounds()
	{
		if (this.outputOption == MB2_OutputOptions.bakeMeshAssetsInPlace)
		{
			Debug.LogWarning("Can't UpdateSkinnedMeshApproximateBounds when output type is bakeMeshAssetsInPlace");
			return;
		}
		if (this.resultSceneObject == null)
		{
			Debug.LogWarning("Result Scene Object does not exist. No point in calling UpdateSkinnedMeshApproximateBounds.");
			return;
		}
		SkinnedMeshRenderer componentInChildren = this.resultSceneObject.GetComponentInChildren<SkinnedMeshRenderer>();
		if (componentInChildren == null)
		{
			Debug.LogWarning("No SkinnedMeshRenderer on result scene object.");
			return;
		}
		this.meshCombiner.UpdateSkinnedMeshApproximateBounds();
	}

	// Token: 0x060007BF RID: 1983 RVA: 0x00046D8C File Offset: 0x00044F8C
	public override void SaveMeshsToAssetDatabase(string folderPath, string newFileNameBase)
	{
		this.meshCombiner.SaveMeshsToAssetDatabase(folderPath, newFileNameBase);
	}

	// Token: 0x060007C0 RID: 1984 RVA: 0x00046D9C File Offset: 0x00044F9C
	public override void RebuildPrefab()
	{
		this.meshCombiner.RebuildPrefab(this.resultPrefab);
	}

	// Token: 0x060007C1 RID: 1985 RVA: 0x00046DB0 File Offset: 0x00044FB0
	private void _update_MB2_MeshCombiner()
	{
		this.meshCombiner.name = base.name;
		if (this.resultSceneObject != null)
		{
			this.meshCombiner.targetRenderer = this.resultSceneObject.GetComponentInChildren<Renderer>();
		}
		else
		{
			this.meshCombiner.targetRenderer = null;
		}
		this.meshCombiner.textureBakeResults = this.textureBakeResults;
		this.meshCombiner.renderType = this.renderType;
		this.meshCombiner.outputOption = this.outputOption;
		this.meshCombiner.lightmapOption = this.lightmapOption;
		this.meshCombiner.doNorm = this.doNorm;
		this.meshCombiner.doTan = this.doTan;
		this.meshCombiner.doCol = this.doCol;
		this.meshCombiner.doUV = this.doUV;
		this.meshCombiner.doUV1 = this.doUV1;
	}

	// Token: 0x040005EF RID: 1519
	[HideInInspector]
	public MB2_MeshCombiner meshCombiner = new MB2_MeshCombiner();

	// Token: 0x040005F0 RID: 1520
	public GameObject _newChild;
}
