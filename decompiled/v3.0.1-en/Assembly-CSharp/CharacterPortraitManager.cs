using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000B0D RID: 2829
public class CharacterPortraitManager
{
	// Token: 0x060056B5 RID: 22197 RVA: 0x001BEBD4 File Offset: 0x001BCDD4
	private CharacterPortraitManager()
	{
		this._portraitSize = 216;
	}

	// Token: 0x17000DC9 RID: 3529
	// (get) Token: 0x060056B7 RID: 22199 RVA: 0x001BECCC File Offset: 0x001BCECC
	public static CharacterPortraitManager Instance
	{
		get
		{
			if (CharacterPortraitManager.instanceInternal == null)
			{
				CharacterPortraitManager.instanceInternal = new CharacterPortraitManager();
			}
			return CharacterPortraitManager.instanceInternal;
		}
	}

	// Token: 0x17000DCA RID: 3530
	// (get) Token: 0x060056B8 RID: 22200 RVA: 0x001BECE8 File Offset: 0x001BCEE8
	// (set) Token: 0x060056B9 RID: 22201 RVA: 0x001BECF0 File Offset: 0x001BCEF0
	public bool IsTakingPortrait { get; private set; }

	// Token: 0x060056BA RID: 22202 RVA: 0x001BECFC File Offset: 0x001BCEFC
	private bool InitializeBaseObjects(CharacterRecord characterRecord, bool setAltAmbient = false)
	{
		if (characterRecord == null)
		{
			EB.Debug.LogError("[CharacterPortraitUtility] InitializeBaseObjects, null character record", new object[0]);
			return false;
		}
		if (this._characterContainer == null)
		{
			this._characterContainer = (UnityEngine.Object.Instantiate(FusionLoader.Load(CharacterPortraitManager.PLAYER_CHARACTER_PORTRAIT_PREFAB_NAME, eFileExtension.PREFAB), this._location, Quaternion.identity) as GameObject);
			if (this._characterContainer == null)
			{
				EB.Debug.LogError("[CharacterPortraitUtility] InitializeBaseObjects, null character container", new object[0]);
				return false;
			}
			this._characterContainer.name = CharacterPortraitManager.PLAYER_CHARACTER_PORTRAIT_PREFAB_NAME;
			UnityEngine.Object.DontDestroyOnLoad(this._characterContainer);
		}
		string name = "PortraitCamera_" + characterRecord.GeneralRecord.gender;
		Transform transform = this._characterContainer.transform.FindChild(name);
		if (transform == null)
		{
			EB.Debug.LogError("[CharacterPortraitUtility] InitializeBaseObjects, null camera transform", new object[0]);
			return false;
		}
		this._characterPortraitCameraContainer = transform.gameObject;
		this._characterPortraitCameraContainer.SetActive(false);
		Transform transform2 = this._characterContainer.transform.FindChild("ModelHolder");
		if (transform2 == null)
		{
			EB.Debug.LogError("[CharacterPortraitUtility] InitializeBaseObjects, null model holder", new object[0]);
			return false;
		}
		GameObject gameObject = transform2.gameObject;
		this._characterModel = NGUITools.AddChild(gameObject, Assets.Load<GameObject>("InventoryPlayerUI"));
		if (this._characterModel == null)
		{
			EB.Debug.LogError("[CharacterPortraitUtility] InitializeBaseObjects, null character model", new object[0]);
			return false;
		}
		InventoryPlayerUIController component = this._characterModel.GetComponent<InventoryPlayerUIController>();
		if (component == null)
		{
			EB.Debug.LogError("[CharacterPortraitUtility] InitializeBaseObjects, null inventory controller", new object[0]);
			return false;
		}
		component.SetPlayerUI(characterRecord, false, null, null, null, InventoryPlayerUIController.eAnimatorControllerType.Inventory);
		this._playerController = this._characterModel.GetComponentInChildren<InventoryPlayerUIController>();
		SkinnedMeshRenderer[] componentsInChildren = this._characterModel.GetComponentsInChildren<SkinnedMeshRenderer>(true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i] == null)
			{
				EB.Debug.LogError("[CharacterPortraitUtility] InitializeBaseObjects, null renderer", new object[0]);
				return false;
			}
			componentsInChildren[i].localBounds = new Bounds(componentsInChildren[i].localBounds.center, new Vector3(5000f, 5000f, 5000f));
			if (setAltAmbient)
			{
				componentsInChildren[i].material.shader = Shader.Find("Hidden/" + componentsInChildren[i].material.shader.name + " - AltAmb");
				componentsInChildren[i].material.SetColor("_AltAmbient", CharacterPortraitManager.PORTRAIT_AMBIENT_COLOR);
			}
		}
		Transform transform3 = this._characterContainer.transform.FindChild("ScanlineBG");
		if (transform3 == null)
		{
			EB.Debug.LogError("[CharacterPortraitUtility] InitializeBaseObjects, scanline bg transform", new object[0]);
			return false;
		}
		this._scanlineBG = transform3.gameObject;
		GameUtils.ChangeChildrenLayers(this._characterModel, "InSceneUI_Alternative");
		return true;
	}

	// Token: 0x060056BB RID: 22203 RVA: 0x001BEFF4 File Offset: 0x001BD1F4
	public void TakeCharacterPortrait(CharacterRecord characterRecord)
	{
		if (!this.InitializeBaseObjects(characterRecord, true))
		{
			return;
		}
		if (Application.isPlaying)
		{
			LightingUtils.MainLight.cullingMask &= ~(1 << LayerMask.NameToLayer("InSceneUI_Alternative"));
		}
		Coroutines.Run(this.SwapCharacter());
		PostRenderTextureCombine component = this._characterPortraitCameraContainer.GetComponent<PostRenderTextureCombine>();
		UnityEngine.Object.Destroy(component);
		this.RenderPortrait(characterRecord.Id, this._characterModel, this._characterPortraitCameraContainer.GetComponent<Camera>(), this._portraitSize, this._portraitSize);
	}

	// Token: 0x060056BC RID: 22204 RVA: 0x001BF084 File Offset: 0x001BD284
	private IEnumerator SwapCharacter()
	{
		WaitForEndOfFrame wait = new WaitForEndOfFrame();
		this._playerController.SetPortraitPose();
		while (this._playerController != null && !this._playerController.IsInPortraitPose())
		{
			yield return wait;
		}
		yield return null;
		yield break;
	}

	// Token: 0x060056BD RID: 22205 RVA: 0x001BF0A0 File Offset: 0x001BD2A0
	private void RenderPortrait(int characterID, GameObject modelHolder, Camera renderCamera, int width, int height)
	{
		if (null != renderCamera)
		{
			this.IsTakingPortrait = true;
			this._scanlineBG.SetActive(true);
			this._portraitLight = new GameObject();
			this._portraitLight.transform.position = Vector3.zero;
			this._portraitLight.transform.rotation = CharacterPortraitManager.PORTRAIT_DIFFUSE_ROTATION;
			Light light = this._portraitLight.AddComponent<Light>();
			light.intensity = 0.8f;
			light.cullingMask = 1 << LayerMask.NameToLayer("InSceneUI_Alternative");
			light.color = CharacterPortraitManager.PORTRAIT_DIFFUSE_COLOR;
			light.type = LightType.Directional;
			RenderTexture temporary = RenderTexture.GetTemporary(width, height, 16, RenderTextureFormat.ARGB32);
			renderCamera.targetTexture = temporary;
			renderCamera.gameObject.SetActive(true);
			renderCamera.backgroundColor = CharacterPortraitManager.PORTRAIT_BACKGROUND_COLOR;
			renderCamera.Render();
			Texture2D texture2D = new Texture2D(width, height, TextureFormat.RGB24, false);
			RenderTexture.active = temporary;
			texture2D.ReadPixels(new Rect(0f, 0f, (float)width, (float)height), 0, 0);
			renderCamera.gameObject.SetActive(false);
			renderCamera.targetTexture = null;
			RenderTexture.active = null;
			RenderTexture.ReleaseTemporary(temporary);
			byte[] array = texture2D.EncodeToPNG();
			UnityEngine.Object.Destroy(texture2D);
			if (array != null)
			{
				SocialManager socialManager = Hub.Instance.GetManager("SocialManager") as SocialManager;
				if (socialManager != null)
				{
					string portraitInBase = Encoding.ToBase64String(array);
					socialManager.UploadPortrait(characterID, portraitInBase, delegate(eResponseCode response)
					{
						this._portraitChangeEvent.SetData(Hub.Instance.LoginManager.LocalUserId, characterID);
						EventManager.instance.Raise(this._portraitChangeEvent);
						this.IsTakingPortrait = false;
					});
				}
			}
			this.DestroyEditorOrPlayMode(texture2D);
		}
		this.DestroyEditorOrPlayMode(modelHolder);
		this.DestroyEditorOrPlayMode(this._portraitLight);
		if (Application.isPlaying)
		{
			LightingUtils.MainLight.cullingMask |= 1 << LayerMask.NameToLayer("InSceneUI_Alternative");
			Assets.Unload("InventoryPlayerUI");
		}
		this._scanlineBG.SetActive(false);
	}

	// Token: 0x060056BE RID: 22206 RVA: 0x001BF288 File Offset: 0x001BD488
	private void DestroyEditorOrPlayMode(UnityEngine.Object o)
	{
		UnityEngine.Object.Destroy(o);
	}

	// Token: 0x04005B6C RID: 23404
	private static CharacterPortraitManager instanceInternal;

	// Token: 0x04005B6D RID: 23405
	public static readonly string CIRCLE_PORTRAIT_PREFAB_NAME = "PortraitCircleContainer";

	// Token: 0x04005B6E RID: 23406
	public static readonly string SQUARE_PORTRAIT_PREFAB_NAME = "PortraitSquareContainer";

	// Token: 0x04005B6F RID: 23407
	public static readonly string BIGSQUARE_PORTRAIT_PREFAB_NAME = "PortraitBigSquareContainer";

	// Token: 0x04005B70 RID: 23408
	public static readonly string PLAYER_CHARACTER_PORTRAIT_PREFAB_NAME = "PortraitCharacterContainer";

	// Token: 0x04005B71 RID: 23409
	public static readonly string UI_PATH_KEY = "{UI_FOLDER}";

	// Token: 0x04005B72 RID: 23410
	public static readonly Color PORTRAIT_AMBIENT_COLOR = new Color(0.20392157f, 0.13333334f, 0.13333334f, 1f);

	// Token: 0x04005B73 RID: 23411
	public static readonly Color PORTRAIT_BACKGROUND_COLOR = new Color(0.078431375f, 0.13725491f, 0.29411766f, 1f);

	// Token: 0x04005B74 RID: 23412
	public static readonly Color PORTRAIT_DIFFUSE_COLOR = new Color(0.69411767f, 0.6431373f, 0.5294118f);

	// Token: 0x04005B75 RID: 23413
	public static readonly Quaternion PORTRAIT_DIFFUSE_ROTATION = Quaternion.Euler(new Vector3(26.2f, -21.7f, 0f));

	// Token: 0x04005B76 RID: 23414
	private int _portraitSize;

	// Token: 0x04005B77 RID: 23415
	private Vector3 _location = new Vector3(0f, -150f, -100f);

	// Token: 0x04005B78 RID: 23416
	private InventoryPlayerUIController _playerController;

	// Token: 0x04005B79 RID: 23417
	private GameObject _characterContainer;

	// Token: 0x04005B7A RID: 23418
	private GameObject _characterModel;

	// Token: 0x04005B7B RID: 23419
	private GameObject _characterPortraitCameraContainer;

	// Token: 0x04005B7C RID: 23420
	private GameObject _portraitLight;

	// Token: 0x04005B7D RID: 23421
	private GameObject _scanlineBG;

	// Token: 0x04005B7E RID: 23422
	private PlayerPortraitChangedEvent _portraitChangeEvent = new PlayerPortraitChangedEvent();
}
