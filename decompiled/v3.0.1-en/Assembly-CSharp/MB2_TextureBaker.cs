using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000E5 RID: 229
public class MB2_TextureBaker : MB2_MeshBakerRoot
{
	// Token: 0x0600085B RID: 2139 RVA: 0x0004B56C File Offset: 0x0004976C
	public override List<GameObject> GetObjectsToCombine()
	{
		return this.objsToMesh;
	}

	// Token: 0x0600085C RID: 2140 RVA: 0x0004B574 File Offset: 0x00049774
	public MB_AtlasesAndRects[] CreateAtlases(ProgressUpdateDelegate progressInfo, out bool success, bool saveAtlasesAsAssets = false, MB_TextureCombiner.FileSaveFunction fileSaveFunction = null)
	{
		if (this.doMultiMaterial)
		{
			for (int i = 0; i < this.resultMaterials.Length; i++)
			{
				MB_MultiMaterial mb_MultiMaterial = this.resultMaterials[i];
				if (mb_MultiMaterial.combinedMaterial == null)
				{
					Debug.LogError("Combined Material is null please create and assign a result material.");
					success = false;
					return null;
				}
				Shader shader = mb_MultiMaterial.combinedMaterial.shader;
				for (int j = 0; j < mb_MultiMaterial.sourceMaterials.Count; j++)
				{
					if (mb_MultiMaterial.sourceMaterials[j] == null)
					{
						Debug.LogError("There are null entries in the list of Source Materials");
						success = false;
						return null;
					}
					if (shader != mb_MultiMaterial.sourceMaterials[j].shader)
					{
						Debug.LogWarning(string.Concat(new object[]
						{
							"Source material ",
							mb_MultiMaterial.sourceMaterials[j],
							" does not use shader ",
							shader,
							" it may not have the required textures. If not empty textures will be generated."
						}));
					}
				}
			}
		}
		else
		{
			if (this.resultMaterial == null)
			{
				Debug.LogError("Combined Material is null please create and assign a result material.");
				success = false;
				return null;
			}
			Shader shader2 = this.resultMaterial.shader;
			for (int k = 0; k < this.objsToMesh.Count; k++)
			{
				foreach (Material material in MB_Utility.GetGOMaterials(this.objsToMesh[k]))
				{
					if (material == null)
					{
						Debug.LogError("Game object " + this.objsToMesh[k] + " has a null material. Can't build atlases");
						success = false;
						return null;
					}
					if (material.shader != shader2)
					{
						Debug.LogWarning(string.Concat(new object[]
						{
							"Game object ",
							this.objsToMesh[k],
							" does not use shader ",
							shader2,
							" it may not have the required textures. If not empty textures will be generated."
						}));
					}
				}
			}
		}
		int num = 1;
		if (this.doMultiMaterial)
		{
			num = this.resultMaterials.Length;
		}
		MB_AtlasesAndRects[] array = new MB_AtlasesAndRects[num];
		for (int m = 0; m < array.Length; m++)
		{
			array[m] = new MB_AtlasesAndRects();
		}
		MB_TextureCombiner mb_TextureCombiner = new MB_TextureCombiner();
		List<Material> sourceMaterials = null;
		for (int n = 0; n < array.Length; n++)
		{
			Material combinedMaterial;
			if (this.doMultiMaterial)
			{
				sourceMaterials = this.resultMaterials[n].sourceMaterials;
				combinedMaterial = this.resultMaterials[n].combinedMaterial;
			}
			else
			{
				combinedMaterial = this.resultMaterial;
			}
			Debug.Log("Creating atlases for result material " + combinedMaterial);
			success = mb_TextureCombiner.combineTexturesIntoAtlases(progressInfo, array[n], combinedMaterial, this.objsToMesh, sourceMaterials, this.atlasPadding, this.customShaderPropNames, this.resizePowerOfTwoTextures, this.fixOutOfBoundsUVs, this.maxTilingBakeSize, saveAtlasesAsAssets, fileSaveFunction);
			if (!success)
			{
				return null;
			}
		}
		if (array != null)
		{
			this.textureBakeResults.combinedMaterialInfo = array;
			this.textureBakeResults.doMultiMaterial = this.doMultiMaterial;
			this.textureBakeResults.resultMaterial = this.resultMaterial;
			this.textureBakeResults.resultMaterials = this.resultMaterials;
			this.textureBakeResults.fixOutOfBoundsUVs = this.fixOutOfBoundsUVs;
			this.unpackMat2RectMap(this.textureBakeResults);
			if (Application.isPlaying)
			{
				if (this.doMultiMaterial)
				{
					for (int num2 = 0; num2 < this.resultMaterials.Length; num2++)
					{
						Material combinedMaterial2 = this.resultMaterials[num2].combinedMaterial;
						Texture2D[] atlases = array[num2].atlases;
						for (int num3 = 0; num3 < atlases.Length; num3++)
						{
							combinedMaterial2.SetTexture(array[num2].texPropertyNames[num3], atlases[num3]);
						}
					}
				}
				else
				{
					Material material2 = this.resultMaterial;
					Texture2D[] atlases2 = array[0].atlases;
					for (int num4 = 0; num4 < atlases2.Length; num4++)
					{
						material2.SetTexture(array[0].texPropertyNames[num4], atlases2[num4]);
					}
				}
			}
		}
		if (MB2_TextureBaker.VERBOSE)
		{
			Debug.Log("Created Atlases");
		}
		success = true;
		return array;
	}

	// Token: 0x0600085D RID: 2141 RVA: 0x0004B9B8 File Offset: 0x00049BB8
	public MB_AtlasesAndRects[] CreateAtlases()
	{
		bool flag = true;
		return this.CreateAtlases(null, out flag, false, null);
	}

	// Token: 0x0600085E RID: 2142 RVA: 0x0004B9D4 File Offset: 0x00049BD4
	private void unpackMat2RectMap(MB2_TextureBakeResults results)
	{
		List<Material> list = new List<Material>();
		List<Rect> list2 = new List<Rect>();
		for (int i = 0; i < results.combinedMaterialInfo.Length; i++)
		{
			MB_AtlasesAndRects mb_AtlasesAndRects = results.combinedMaterialInfo[i];
			Dictionary<Material, Rect> mat2rect_map = mb_AtlasesAndRects.mat2rect_map;
			foreach (Material material in mat2rect_map.Keys)
			{
				list.Add(material);
				list2.Add(mat2rect_map[material]);
			}
		}
		results.materials = list.ToArray();
		results.prefabUVRects = list2.ToArray();
	}

	// Token: 0x0600085F RID: 2143 RVA: 0x0004BA9C File Offset: 0x00049C9C
	public void CreateAndSaveAtlases(ProgressUpdateDelegate progressInfo, MB_TextureCombiner.FileSaveFunction fileSaveFunction, out bool success)
	{
		success = false;
		MB_AtlasesAndRects[] array = null;
		try
		{
			if (MB_Utility.doCombinedValidate(this, MB_ObjsToCombineTypes.dontCare))
			{
				array = this.CreateAtlases(progressInfo, out success, true, fileSaveFunction);
				if (array != null)
				{
					MB2_MeshBakerCommon component = base.GetComponent<MB2_MeshBakerCommon>();
					if (component != null)
					{
						component.textureBakeResults = this.textureBakeResults;
					}
				}
			}
		}
		catch (Exception message)
		{
			Debug.LogError(message);
		}
		finally
		{
			if (array != null)
			{
				foreach (MB_AtlasesAndRects mb_AtlasesAndRects in array)
				{
					if (mb_AtlasesAndRects != null && mb_AtlasesAndRects.atlases != null)
					{
						for (int j = 0; j < mb_AtlasesAndRects.atlases.Length; j++)
						{
							if (mb_AtlasesAndRects.atlases[j] != null)
							{
								MB_Utility.Destroy(mb_AtlasesAndRects.atlases[j]);
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x0400065F RID: 1631
	private static bool VERBOSE;

	// Token: 0x04000660 RID: 1632
	[HideInInspector]
	public int maxTilingBakeSize = 1024;

	// Token: 0x04000661 RID: 1633
	[HideInInspector]
	public bool doMultiMaterial;

	// Token: 0x04000662 RID: 1634
	[HideInInspector]
	public bool fixOutOfBoundsUVs;

	// Token: 0x04000663 RID: 1635
	[HideInInspector]
	public Material resultMaterial;

	// Token: 0x04000664 RID: 1636
	public MB_MultiMaterial[] resultMaterials = new MB_MultiMaterial[0];

	// Token: 0x04000665 RID: 1637
	[HideInInspector]
	public int atlasPadding = 1;

	// Token: 0x04000666 RID: 1638
	[HideInInspector]
	public bool resizePowerOfTwoTextures = true;

	// Token: 0x04000667 RID: 1639
	public List<string> customShaderPropNames = new List<string>();

	// Token: 0x04000668 RID: 1640
	public List<GameObject> objsToMesh;
}
