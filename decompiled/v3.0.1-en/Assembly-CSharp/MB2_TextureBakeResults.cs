using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Token: 0x020000E4 RID: 228
public class MB2_TextureBakeResults : ScriptableObject
{
	// Token: 0x06000857 RID: 2135 RVA: 0x0004B320 File Offset: 0x00049520
	public Dictionary<Material, Rect> GetMat2RectMap()
	{
		Dictionary<Material, Rect> dictionary = new Dictionary<Material, Rect>();
		if (this.materials == null || this.prefabUVRects == null || this.materials.Length != this.prefabUVRects.Length)
		{
			Debug.LogWarning("Bad TextureBakeResults could not build mat2UVRect map");
		}
		else
		{
			for (int i = 0; i < this.materials.Length; i++)
			{
				if (dictionary.ContainsKey(this.materials[i]))
				{
					if (!dictionary[this.materials[i]].Equals(this.prefabUVRects[i]))
					{
						Debug.LogError("Bad TextureBakeResults, multiple rects stored for same material");
					}
				}
				else
				{
					dictionary.Add(this.materials[i], this.prefabUVRects[i]);
				}
			}
		}
		return dictionary;
	}

	// Token: 0x06000858 RID: 2136 RVA: 0x0004B3FC File Offset: 0x000495FC
	public string GetDescription()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Shaders:\n");
		HashSet<Shader> hashSet = new HashSet<Shader>();
		if (this.materials != null)
		{
			for (int i = 0; i < this.materials.Length; i++)
			{
				hashSet.Add(this.materials[i].shader);
			}
		}
		foreach (Shader shader in hashSet)
		{
			stringBuilder.Append("  ").Append(shader.name).AppendLine();
		}
		stringBuilder.Append("Materials:\n");
		if (this.materials != null)
		{
			for (int j = 0; j < this.materials.Length; j++)
			{
				stringBuilder.Append("  ").Append(this.materials[j].name).AppendLine();
			}
		}
		return stringBuilder.ToString();
	}

	// Token: 0x04000658 RID: 1624
	public MB_AtlasesAndRects[] combinedMaterialInfo;

	// Token: 0x04000659 RID: 1625
	public Material[] materials;

	// Token: 0x0400065A RID: 1626
	public Rect[] prefabUVRects;

	// Token: 0x0400065B RID: 1627
	public Material resultMaterial;

	// Token: 0x0400065C RID: 1628
	public MB_MultiMaterial[] resultMaterials;

	// Token: 0x0400065D RID: 1629
	public bool doMultiMaterial;

	// Token: 0x0400065E RID: 1630
	public bool fixOutOfBoundsUVs;
}
