using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000717 RID: 1815
public class PlayerCombiner : MonoBehaviour
{
	// Token: 0x06003597 RID: 13719 RVA: 0x0012DA64 File Offset: 0x0012BC64
	private static bool InitTextures()
	{
		if (PerformanceManager.SocialSpaceQuality == PerformanceInfo.eSOCIAL_SPACE_QUALITY.High)
		{
			PlayerCombiner.maxPlayers = 5;
		}
		PlayerCombiner.playerAtlases = new Texture2D[PlayerCombiner.maxPlayers];
		for (int i = 0; i < PlayerCombiner.playerAtlases.Length; i++)
		{
			PlayerCombiner.playerAtlases[i] = new Texture2D(512, 512, TextureFormat.RGB24, false);
		}
		PlayerCombiner.renderTex = new RenderTexture(512, 512, 0, RenderTextureFormat.RGB565);
		if (!PlayerCombiner.renderTex.Create())
		{
			DebugSystem.LogError("Error creating player combiner rendertexture");
			return false;
		}
		return true;
	}

	// Token: 0x06003598 RID: 13720 RVA: 0x0012DAF4 File Offset: 0x0012BCF4
	public GameObject CombinePlayer(GameObject srcPlayer, eGender gender)
	{
		if (!SystemInfo.supportsRenderTextures)
		{
			DebugSystem.LogWarning("PlayerCombiner: System does not support Render to Textures.");
			return null;
		}
		if (SystemInfo.systemMemorySize < 1000)
		{
			DebugSystem.LogWarning("PlayerCombiner: not enough memory to combine players: " + SystemInfo.systemMemorySize);
			return null;
		}
		if (srcPlayer == null)
		{
			DebugSystem.LogError("Attempting to create a combined player, but got a null src player. Bailing out.");
			return null;
		}
		if ((PlayerCombiner.playerAtlases == null || PlayerCombiner.playerAtlases.Length < 4) && !PlayerCombiner.InitTextures())
		{
			return null;
		}
		Transform parent = srcPlayer.transform.parent;
		Vector3 position = srcPlayer.transform.position;
		Quaternion rotation = srcPlayer.transform.rotation;
		Vector3 lossyScale = srcPlayer.transform.lossyScale;
		srcPlayer.transform.parent = null;
		srcPlayer.transform.position = Vector3.zero;
		srcPlayer.transform.rotation = Quaternion.identity;
		srcPlayer.transform.localScale = Vector3.one;
		EquipmentSwapSystem componentInChildren = srcPlayer.GetComponentInChildren<EquipmentSwapSystem>();
		if (componentInChildren == null)
		{
			DebugSystem.LogError("Attemtping to combine a player that doesn't have a swap system. bailing out");
			return null;
		}
		this.legObj = componentInChildren.GetGameObjectsForSlot(Equipment.eSlot.Leg)[0];
		this.legSMR = ((!this.legObj.activeSelf) ? null : this.legObj.GetComponent<SkinnedMeshRenderer>());
		this.gloveObj = componentInChildren.GetGameObjectsForSlot(Equipment.eSlot.Glove)[0];
		this.gloveSMR = ((!this.gloveObj.activeSelf) ? null : this.gloveObj.GetComponent<SkinnedMeshRenderer>());
		this.backObj = componentInChildren.GetGameObjectsForSlot(Equipment.eSlot.Backpack)[0];
		this.backSMR = ((!this.backObj.activeSelf) ? null : this.backObj.GetComponent<SkinnedMeshRenderer>());
		List<GameObject> gameObjectsForSlot = componentInChildren.GetGameObjectsForSlot(Equipment.eSlot.Chest);
		if (gameObjectsForSlot.Count > 1)
		{
			if (gameObjectsForSlot[0].name.Contains("Pauldron"))
			{
				this.pauldronObj = gameObjectsForSlot[0];
				this.chestObj = gameObjectsForSlot[1];
			}
			else
			{
				this.pauldronObj = gameObjectsForSlot[1];
				this.chestObj = gameObjectsForSlot[0];
			}
			this.pauldronSMR = ((!this.pauldronObj.activeSelf) ? null : this.pauldronObj.GetComponent<SkinnedMeshRenderer>());
		}
		else
		{
			this.chestObj = gameObjectsForSlot[0];
			this.pauldronObj = null;
		}
		this.chestSMR = ((!this.chestObj.activeSelf) ? null : this.chestObj.GetComponent<SkinnedMeshRenderer>());
		List<GameObject> gameObjectsForSlot2 = componentInChildren.GetGameObjectsForSlot(Equipment.eSlot.Helm);
		if (gameObjectsForSlot2.Count > 1)
		{
			if (gameObjectsForSlot2[0].name.Contains("Hair") && !componentInChildren.hideHelm)
			{
				this.helmHairObj = gameObjectsForSlot2[1];
				gameObjectsForSlot2[0].GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
			}
			else
			{
				this.helmHairObj = gameObjectsForSlot2[0];
			}
		}
		else if (gameObjectsForSlot2.Count > 0)
		{
			this.helmHairObj = gameObjectsForSlot2[0];
		}
		this.helmHairSMR = ((!(this.helmHairObj != null) || !this.helmHairObj.activeSelf) ? null : this.helmHairObj.GetComponent<SkinnedMeshRenderer>());
		this.headObj = componentInChildren.GetGameObjectsForSlot(Equipment.eSlot.Head)[0];
		this.headSMR = ((!this.headObj.activeSelf) ? null : this.headObj.GetComponent<SkinnedMeshRenderer>());
		this.RenderCharacterAtlas(srcPlayer, gender, PlayerCombiner.playerAtlases[PlayerCombiner.currentAtlas]);
		Material material = new Material(Shader.Find("Fusion/Character/Diffuse"));
		material.mainTexture = PlayerCombiner.playerAtlases[PlayerCombiner.currentAtlas++];
		if (PlayerCombiner.currentAtlas > PlayerCombiner.maxPlayers - 1)
		{
			PlayerCombiner.currentAtlas = 0;
		}
		Mesh mesh = new Mesh();
		List<CombineInstance> list = new List<CombineInstance>();
		this.AddObjectToCombined(this.legSMR, list, PlayerCombiner.LEG_UV_RECT);
		this.AddObjectToCombined(this.gloveSMR, list, PlayerCombiner.GLOVE_UV_RECT);
		if (!componentInChildren.hideBackpack)
		{
			this.AddObjectToCombined(this.backSMR, list, PlayerCombiner.BACKPACK_UV_RECT);
		}
		this.AddObjectToCombined(this.chestSMR, list, PlayerCombiner.CHEST_UV_RECT);
		this.AddObjectToCombined(this.headSMR, list, PlayerCombiner.HEAD_UV_RECT);
		this.AddObjectToCombined(this.helmHairSMR, list, PlayerCombiner.HELM_UV_RECT);
		this.AddObjectToCombined(this.pauldronSMR, list, PlayerCombiner.PAULDRON_UV_RECT);
		mesh.CombineMeshes(list.ToArray(), true, true);
		GameObject gameObject = new GameObject();
		gameObject.name = "Combined Player";
		mesh.boneWeights = this.uniqueBoneWeights.ToArray();
		mesh.bindposes = this.uniqueBindPoses.ToArray();
		mesh.RecalculateBounds();
		SkinnedMeshRenderer skinnedMeshRenderer = gameObject.AddComponent<SkinnedMeshRenderer>();
		skinnedMeshRenderer.sharedMesh = mesh;
		skinnedMeshRenderer.bones = this.uniqueBones.ToArray();
		skinnedMeshRenderer.material = material;
		gameObject.transform.parent = srcPlayer.transform;
		if (this.legSMR != null)
		{
			if (componentInChildren.BaseEquipmentContains(Equipment.eSlot.Leg, this.legObj))
			{
				this.legObj.SetActive(false);
			}
			else
			{
				UnityEngine.Object.Destroy(this.legObj);
			}
		}
		if (this.gloveSMR != null)
		{
			if (componentInChildren.BaseEquipmentContains(Equipment.eSlot.Glove, this.gloveObj))
			{
				this.gloveObj.SetActive(false);
			}
			else
			{
				UnityEngine.Object.Destroy(this.gloveObj);
			}
		}
		if (this.backSMR != null)
		{
			if (componentInChildren.BaseEquipmentContains(Equipment.eSlot.Backpack, this.backObj))
			{
				this.backObj.SetActive(false);
			}
			else
			{
				UnityEngine.Object.Destroy(this.backObj);
			}
		}
		if (this.chestSMR != null)
		{
			if (componentInChildren.BaseEquipmentContains(Equipment.eSlot.Chest, this.chestObj))
			{
				this.chestObj.SetActive(false);
			}
			else
			{
				UnityEngine.Object.Destroy(this.chestObj);
			}
		}
		if (this.headSMR != null)
		{
			if (componentInChildren.BaseEquipmentContains(Equipment.eSlot.Head, this.headObj))
			{
				this.headObj.SetActive(false);
			}
			else
			{
				UnityEngine.Object.Destroy(this.headObj);
			}
		}
		if (this.helmHairSMR != null)
		{
			if (componentInChildren.BaseEquipmentContains(Equipment.eSlot.Helm, this.helmHairObj))
			{
				this.helmHairObj.SetActive(false);
			}
			else
			{
				UnityEngine.Object.Destroy(this.helmHairObj);
			}
		}
		if (this.pauldronSMR != null)
		{
			UnityEngine.Object.Destroy(this.pauldronObj);
		}
		srcPlayer.transform.parent = parent;
		srcPlayer.transform.position = position;
		srcPlayer.transform.rotation = rotation;
		srcPlayer.transform.localScale = lossyScale;
		return gameObject;
	}

	// Token: 0x06003599 RID: 13721 RVA: 0x0012E1E8 File Offset: 0x0012C3E8
	public static GameObject Combine(GameObject srcPlayer, eGender gender)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("PlayerCombiner")) as GameObject;
		gameObject.transform.position = new Vector3(0f, (float)PlayerCombiner.currentAtlas * 50f, 0f);
		if (gameObject == null)
		{
			DebugSystem.LogError("Could not instantiate PlayerCombiner gameobject for atlas rendering");
			return null;
		}
		PlayerCombiner component = gameObject.GetComponent<PlayerCombiner>();
		GameObject result = component.CombinePlayer(srcPlayer, gender);
		UnityEngine.Object.Destroy(gameObject);
		return result;
	}

	// Token: 0x0600359A RID: 13722 RVA: 0x0012E260 File Offset: 0x0012C460
	private void TryAddBoneToCombinedIndices(Transform bone, Matrix4x4 bindPose)
	{
		if (!this.combinedBoneIndices.ContainsKey(bone))
		{
			this.uniqueBones.Add(bone);
			this.uniqueBindPoses.Add(bindPose);
			this.combinedBoneIndices[bone] = this.uniqueBones.Count - 1;
		}
	}

	// Token: 0x0600359B RID: 13723 RVA: 0x0012E2B0 File Offset: 0x0012C4B0
	private void AddObjectToCombined(SkinnedMeshRenderer smr, List<CombineInstance> ciList, Rect UVRect)
	{
		if (smr == null)
		{
			return;
		}
		Mesh mesh = new Mesh();
		mesh.vertices = smr.sharedMesh.vertices;
		mesh.SetIndices(smr.sharedMesh.GetIndices(0), MeshTopology.Triangles, 0);
		Vector2[] uv = smr.sharedMesh.uv;
		for (int i = 0; i < uv.Length; i++)
		{
			Vector2[] array = uv;
			int num = i;
			array[num].x = array[num].x * UVRect.size.x;
			Vector2[] array2 = uv;
			int num2 = i;
			array2[num2].y = array2[num2].y * UVRect.size.y;
			Vector2[] array3 = uv;
			int num3 = i;
			array3[num3].x = array3[num3].x + UVRect.x;
			Vector2[] array4 = uv;
			int num4 = i;
			array4[num4].y = array4[num4].y + UVRect.y;
		}
		mesh.uv = uv;
		mesh.bindposes = smr.sharedMesh.bindposes;
		mesh.normals = smr.sharedMesh.normals;
		mesh.tangents = smr.sharedMesh.tangents;
		mesh.boneWeights = smr.sharedMesh.boneWeights;
		BoneWeight[] boneWeights = mesh.boneWeights;
		Transform[] bones = smr.bones;
		Matrix4x4[] bindposes = mesh.bindposes;
		for (int j = 0; j < bones.Length; j++)
		{
			this.TryAddBoneToCombinedIndices(bones[j], bindposes[j]);
		}
		for (int k = 0; k < boneWeights.Length; k++)
		{
			BoneWeight item = boneWeights[k];
			Transform transform = bones[item.boneIndex0];
			this.TryAddBoneToCombinedIndices(transform, bindposes[boneWeights[k].boneIndex0]);
			item.boneIndex0 = this.combinedBoneIndices[transform];
			transform = bones[boneWeights[k].boneIndex1];
			this.TryAddBoneToCombinedIndices(transform, bindposes[boneWeights[k].boneIndex1]);
			item.boneIndex1 = this.combinedBoneIndices[transform];
			transform = bones[boneWeights[k].boneIndex2];
			this.TryAddBoneToCombinedIndices(transform, bindposes[boneWeights[k].boneIndex2]);
			item.boneIndex2 = this.combinedBoneIndices[transform];
			transform = bones[boneWeights[k].boneIndex3];
			this.TryAddBoneToCombinedIndices(transform, bindposes[boneWeights[k].boneIndex3]);
			item.boneIndex3 = this.combinedBoneIndices[transform];
			this.uniqueBoneWeights.Add(item);
		}
		ciList.Add(new CombineInstance
		{
			mesh = mesh,
			transform = smr.transform.localToWorldMatrix
		});
	}

	// Token: 0x0600359C RID: 13724 RVA: 0x0012E598 File Offset: 0x0012C798
	private void RenderCharacterAtlas(GameObject srcPlayer, eGender gender, Texture2D resultTexture)
	{
		Camera component = base.GetComponent<Camera>();
		component.cullingMask = 1 << LayerMask.NameToLayer("Ignore Raycast");
		component.enabled = false;
		component.aspect = 1f;
		Light[] array = UnityEngine.Object.FindObjectsOfType<Light>();
		LayerMask[] array2 = new LayerMask[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = array[i].cullingMask;
			array[i].cullingMask &= ~(1 << LayerMask.NameToLayer("Ignore Raycast"));
		}
		this.legQuad.sharedMaterial = this.legSMR.sharedMaterial;
		if (this.gloveSMR != null)
		{
			this.gloveQuad.sharedMaterial = this.gloveSMR.sharedMaterial;
		}
		if (this.backSMR != null)
		{
			this.backQuad.sharedMaterial = this.backSMR.sharedMaterial;
		}
		if (this.pauldronSMR != null)
		{
			this.pauldronQuad.sharedMaterial = this.pauldronSMR.sharedMaterial;
		}
		if (this.chestSMR != null)
		{
			this.chestQuad.sharedMaterial = this.chestSMR.sharedMaterial;
		}
		if (this.helmHairSMR != null)
		{
			this.helmHairQuad.sharedMaterial = this.helmHairSMR.sharedMaterial;
		}
		if (this.headSMR != null)
		{
			this.headQuad.sharedMaterial = this.headSMR.sharedMaterial;
		}
		if (this.headQuad.sharedMaterial != null)
		{
			if (gender == eGender.Male)
			{
				this.headQuad.sharedMaterial.SetVector("_UV2Adjust", new Vector4(-0.96f, -0.23f, 2.4f, 2.4f));
			}
			else
			{
				this.headQuad.sharedMaterial.SetVector("_UV2Adjust", new Vector4(-1.058f, -0.22f, 2.3f, 2.3f));
			}
		}
		PlayerCombiner.renderTex.DiscardContents();
		Color ambientLight = RenderSettings.ambientLight;
		RenderSettings.ambientLight = Color.white;
		component.targetTexture = PlayerCombiner.renderTex;
		component.Render();
		RenderSettings.ambientLight = ambientLight;
		component.targetTexture = null;
		RenderTexture.active = PlayerCombiner.renderTex;
		resultTexture.ReadPixels(new Rect(0f, 0f, 512f, 512f), 0, 0);
		resultTexture.Apply();
		RenderTexture.active = null;
		for (int j = 0; j < array.Length; j++)
		{
			array[j].cullingMask = array2[j];
		}
	}

	// Token: 0x04003D9B RID: 15771
	private const string PLAYER_COMBINER_PREFAB = "PlayerCombiner";

	// Token: 0x04003D9C RID: 15772
	private const int kRenderTextureSize = 512;

	// Token: 0x04003D9D RID: 15773
	private const int kMinMemory = 1000;

	// Token: 0x04003D9E RID: 15774
	private const RenderTextureFormat kRenderTextureFormat = RenderTextureFormat.RGB565;

	// Token: 0x04003D9F RID: 15775
	private const TextureFormat kSavedTextureFormat = TextureFormat.RGB24;

	// Token: 0x04003DA0 RID: 15776
	private static readonly Rect CHEST_UV_RECT = new Rect(0f, 0f, 0.5f, 0.5f);

	// Token: 0x04003DA1 RID: 15777
	private static readonly Rect HEAD_UV_RECT = new Rect(0f, 0.5f, 0.5f, 0.5f);

	// Token: 0x04003DA2 RID: 15778
	private static readonly Rect LEG_UV_RECT = new Rect(0.5f, 0f, 0.5f, 0.5f);

	// Token: 0x04003DA3 RID: 15779
	private static readonly Rect GLOVE_UV_RECT = new Rect(0.5f, 0.5f, 0.25f, 0.25f);

	// Token: 0x04003DA4 RID: 15780
	private static readonly Rect HELM_UV_RECT = new Rect(0.75f, 0.5f, 0.25f, 0.25f);

	// Token: 0x04003DA5 RID: 15781
	private static readonly Rect BACKPACK_UV_RECT = new Rect(0.5f, 0.75f, 0.25f, 0.25f);

	// Token: 0x04003DA6 RID: 15782
	private static readonly Rect PAULDRON_UV_RECT = new Rect(0.75f, 0.75f, 0.25f, 0.25f);

	// Token: 0x04003DA7 RID: 15783
	private static RenderTexture renderTex;

	// Token: 0x04003DA8 RID: 15784
	private static Texture2D[] playerAtlases;

	// Token: 0x04003DA9 RID: 15785
	private static int currentAtlas = 0;

	// Token: 0x04003DAA RID: 15786
	private static int maxPlayers = 4;

	// Token: 0x04003DAB RID: 15787
	public Renderer chestQuad;

	// Token: 0x04003DAC RID: 15788
	public Renderer headQuad;

	// Token: 0x04003DAD RID: 15789
	public Renderer legQuad;

	// Token: 0x04003DAE RID: 15790
	public Renderer gloveQuad;

	// Token: 0x04003DAF RID: 15791
	public Renderer backQuad;

	// Token: 0x04003DB0 RID: 15792
	public Renderer pauldronQuad;

	// Token: 0x04003DB1 RID: 15793
	public Renderer helmHairQuad;

	// Token: 0x04003DB2 RID: 15794
	private GameObject legObj;

	// Token: 0x04003DB3 RID: 15795
	private GameObject gloveObj;

	// Token: 0x04003DB4 RID: 15796
	private GameObject backObj;

	// Token: 0x04003DB5 RID: 15797
	private GameObject chestObj;

	// Token: 0x04003DB6 RID: 15798
	private GameObject pauldronObj;

	// Token: 0x04003DB7 RID: 15799
	private GameObject helmHairObj;

	// Token: 0x04003DB8 RID: 15800
	private GameObject headObj;

	// Token: 0x04003DB9 RID: 15801
	private SkinnedMeshRenderer legSMR;

	// Token: 0x04003DBA RID: 15802
	private SkinnedMeshRenderer gloveSMR;

	// Token: 0x04003DBB RID: 15803
	private SkinnedMeshRenderer backSMR;

	// Token: 0x04003DBC RID: 15804
	private SkinnedMeshRenderer chestSMR;

	// Token: 0x04003DBD RID: 15805
	private SkinnedMeshRenderer pauldronSMR;

	// Token: 0x04003DBE RID: 15806
	private SkinnedMeshRenderer helmHairSMR;

	// Token: 0x04003DBF RID: 15807
	private SkinnedMeshRenderer headSMR;

	// Token: 0x04003DC0 RID: 15808
	private Dictionary<Transform, int> combinedBoneIndices = new Dictionary<Transform, int>();

	// Token: 0x04003DC1 RID: 15809
	private List<Transform> uniqueBones = new List<Transform>();

	// Token: 0x04003DC2 RID: 15810
	private List<Matrix4x4> uniqueBindPoses = new List<Matrix4x4>();

	// Token: 0x04003DC3 RID: 15811
	private List<BoneWeight> uniqueBoneWeights = new List<BoneWeight>();
}
