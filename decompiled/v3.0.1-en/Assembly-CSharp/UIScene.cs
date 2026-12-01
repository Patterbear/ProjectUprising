using System;
using System.Collections.Generic;
using EB;
using EB.Rendering;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000B00 RID: 2816
public class UIScene : MonoBehaviour
{
	// Token: 0x06005639 RID: 22073 RVA: 0x001BC48C File Offset: 0x001BA68C
	public static UIScene LoadScene(bool skipEnablingPostFX = false)
	{
		GameObject gameObject = Assets.Load<GameObject>("UIPrefabs/General/UIScene");
		GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject);
		Assets.Unload(gameObject);
		gameObject2.transform.position = Vector3.zero;
		UIScene component = gameObject2.GetComponent<UIScene>();
		component._canSettingsOverrideValues = true;
		component.enablePostFX = !skipEnablingPostFX;
		return component;
	}

	// Token: 0x17000DB7 RID: 3511
	// (get) Token: 0x0600563A RID: 22074 RVA: 0x001BC4DC File Offset: 0x001BA6DC
	public bool IsShowing
	{
		get
		{
			return base.gameObject.activeSelf;
		}
	}

	// Token: 0x17000DB8 RID: 3512
	// (get) Token: 0x0600563B RID: 22075 RVA: 0x001BC4EC File Offset: 0x001BA6EC
	public List<GameObject> Environment
	{
		get
		{
			return this._environment;
		}
	}

	// Token: 0x17000DB9 RID: 3513
	// (get) Token: 0x0600563C RID: 22076 RVA: 0x001BC4F4 File Offset: 0x001BA6F4
	// (set) Token: 0x0600563D RID: 22077 RVA: 0x001BC4FC File Offset: 0x001BA6FC
	public LightingProfileModel AlternateLightingModel
	{
		get
		{
			return this._alternateLightingModel;
		}
		set
		{
			this._alternateLightingModel = value;
		}
	}

	// Token: 0x0600563E RID: 22078 RVA: 0x001BC508 File Offset: 0x001BA708
	public void InitializeLocalPlayer(InventoryPlayerUIController.eAnimatorControllerType animationControllerType = InventoryPlayerUIController.eAnimatorControllerType.Inventory, bool useSettings = true)
	{
		this.InitializePlayer(CharacterManager.Instance.CurrentCharacter, animationControllerType, useSettings);
	}

	// Token: 0x0600563F RID: 22079 RVA: 0x001BC51C File Offset: 0x001BA71C
	public void InitializePlayer(CharacterRecord record, InventoryPlayerUIController.eAnimatorControllerType animationControllerType = InventoryPlayerUIController.eAnimatorControllerType.Inventory, bool useSettings = true)
	{
		GameObject gameObject = Assets.Load<GameObject>("InventoryPlayerUI");
		GameObject gameObject2 = NGUITools.AddChild(this.portraitController.gameObject, gameObject);
		Assets.Unload(gameObject);
		this._inventoryPlayerUIController = gameObject2.GetComponent<InventoryPlayerUIController>();
		this._inventoryPlayerUIController.SetPlayerUI(record, false, null, null, null, animationControllerType);
		GlobalUIData.ModelRevealSettings settings = (!useSettings) ? null : GlobalUIData.Instance.characterModelSettings;
		this.Initialize(settings);
	}

	// Token: 0x06005640 RID: 22080 RVA: 0x001BC59C File Offset: 0x001BA79C
	public void InitializeCharacter(CharacterModel character, bool useOverride = false)
	{
		GlobalUIData.ModelRevealSettings characterModelSettings = GlobalUIData.Instance.characterModelSettings;
		string path = (!useOverride) ? character.ResourcePrefabName : character.OverrideResourcePrefabName;
		GameObject gameObject = Assets.Load<GameObject>(path);
		if (gameObject.GetComponent<AnimationEventListener>() == null)
		{
			gameObject.AddComponent<AnimationEventListener>();
		}
		NGUITools.AddChild(this.portraitController.gameObject, gameObject);
		Assets.Unload(gameObject);
		this.Initialize(characterModelSettings);
	}

	// Token: 0x06005641 RID: 22081 RVA: 0x001BC60C File Offset: 0x001BA80C
	public void InitializeFeaturedItem(GearInstance instance)
	{
		if (instance is SpiritInstance)
		{
			this.portraitController.Gear = (instance.GearModel as SpiritModel);
			this._inventoryPlayerUIController = null;
			if (this.portraitController.GearFullPortrait != null)
			{
				this._inventoryPlayerUIController = this.portraitController.GearFullPortrait.GetComponent<InventoryPlayerUIController>();
			}
			this.Initialize(GlobalUIData.Instance.featuredCrewSettings);
		}
		else if (instance is ItemInstance)
		{
			List<ItemModel> list = new List<ItemModel>
			{
				instance.GearModel as ItemModel
			};
			if (list != null && list.Count > 0)
			{
				GlobalUIData.ModelRevealSettings settings = (list.Count != 1) ? GlobalUIData.Instance.featuredCrewSettings : GlobalUIData.Instance.GetSettingsForFeaturedItem(list[0]);
				this.portraitController.SetItem(list);
				this.Initialize(settings);
			}
		}
	}

	// Token: 0x06005642 RID: 22082 RVA: 0x001BC6F8 File Offset: 0x001BA8F8
	public void SetAdditionalRTCameras(Camera[] cameras)
	{
		this.additionalRTCameras = cameras;
		this.Show();
	}

	// Token: 0x06005643 RID: 22083 RVA: 0x001BC708 File Offset: 0x001BA908
	public void InitializeGear(GearInstance instance)
	{
		if (instance is SpiritInstance)
		{
			this.InitializeFullSpiritPortrait(instance.GearModel as SpiritModel, true);
		}
		else if (instance is ItemInstance)
		{
			this.InitializeItemDisplay(new List<ItemModel>
			{
				instance.GearModel as ItemModel
			});
		}
	}

	// Token: 0x06005644 RID: 22084 RVA: 0x001BC760 File Offset: 0x001BA960
	public void InitializeFullSpiritPortrait(SpiritModel spirit, bool useSettings = true)
	{
		GlobalUIData.ModelRevealSettings settings = (!useSettings) ? null : GlobalUIData.Instance.crewSettings;
		this.portraitController.Gear = spirit;
		this._inventoryPlayerUIController = null;
		if (this.portraitController.GearFullPortrait != null)
		{
			this._inventoryPlayerUIController = this.portraitController.GearFullPortrait.GetComponent<InventoryPlayerUIController>();
		}
		this.Initialize(settings);
	}

	// Token: 0x06005645 RID: 22085 RVA: 0x001BC7CC File Offset: 0x001BA9CC
	public void InitializeItemDisplay(List<ItemModel> items)
	{
		if (items == null || items.Count == 0)
		{
			return;
		}
		GlobalUIData.ModelRevealSettings settings = (items.Count != 1) ? GlobalUIData.Instance.crewSettings : GlobalUIData.Instance.GetSettingsForGear(items[0]);
		this.portraitController.SetItem(items);
		this.Initialize(settings);
	}

	// Token: 0x06005646 RID: 22086 RVA: 0x001BC82C File Offset: 0x001BAA2C
	public void Initialize(GlobalUIData.ModelRevealSettings settings)
	{
		GameUtils.SetLayerRecursive(this.portraitController.gameObject, LayerMask.NameToLayer("InSceneUI"), new int[]
		{
			LayerMask.NameToLayer("Lightsaber")
		});
		Renderer[] componentsInChildren = this.portraitController.gameObject.GetComponentsInChildren<Renderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].shadowCastingMode = ShadowCastingMode.Off;
		}
		this.Setup(settings);
		this.Show();
	}

	// Token: 0x06005647 RID: 22087 RVA: 0x001BC8A4 File Offset: 0x001BAAA4
	public void Setup(GlobalUIData.ModelRevealSettings settings)
	{
		if (settings == null)
		{
			return;
		}
		this.autoRotationSpeed = settings.autoRotationSpeed;
		this.defaultOrientation = settings.defaultOrientation;
		this.hoverCenter = settings.hoverCenter;
		this.hoverHeight = settings.hoverHeight;
		this.restrictRotation = settings.restrictRotation;
		this.rotationRange = settings.rotationRange;
		this.vertRotation = settings.vertRotation;
		this.depthOffset = ((!this._canSettingsOverrideValues) ? 0f : settings.depthOffset);
		this.modelCamera.fieldOfView = settings.fov;
		if (settings.centerBoundingBox)
		{
			foreach (object obj in this.portraitController.transform)
			{
				Transform transform = (Transform)obj;
				MeshFilter component = transform.gameObject.GetComponent<MeshFilter>();
				if (component != null && component.sharedMesh != null)
				{
					transform.localPosition = -component.sharedMesh.bounds.center;
				}
			}
		}
		TweenScale component2 = this.portraitController.GetComponent<TweenScale>();
		if (component2 != null && component2.tweenFactor < 1f)
		{
			if (!component2.enabled)
			{
				this.portraitController.transform.localScale = settings.scale * Vector3.one;
			}
			component2.to = settings.scale * Vector3.one;
		}
		else
		{
			this.portraitController.transform.localScale = settings.scale * Vector3.one;
		}
		this.portraitController.transform.localPosition = new Vector3(0f, this.hoverCenter, this.depthOffset);
		this.portraitController.transform.localEulerAngles = this.defaultOrientation;
	}

	// Token: 0x06005648 RID: 22088 RVA: 0x001BCAC0 File Offset: 0x001BACC0
	public void SetPaused(bool paused)
	{
		this._isPaused = paused;
	}

	// Token: 0x06005649 RID: 22089 RVA: 0x001BCACC File Offset: 0x001BACCC
	public void Rotate(float angle)
	{
		if (this.vertRotation != 0f)
		{
			this.portraitController.transform.Rotate(Vector3.right, -this.vertRotation, Space.World);
		}
		float num = this.portraitController.transform.eulerAngles.y + angle;
		if (this.restrictRotation)
		{
			if (angle > 0f && Mathf.DeltaAngle(num, this.rotationRange.y) < 0f)
			{
				num = this.rotationRange.y;
			}
			else if (angle < 0f && Mathf.DeltaAngle(num, this.rotationRange.x) > 0f)
			{
				num = this.rotationRange.x;
			}
		}
		this.portraitController.transform.rotation = Quaternion.Euler(new Vector3(this.portraitController.transform.eulerAngles.x, num, this.portraitController.transform.eulerAngles.z));
		if (this.vertRotation != 0f)
		{
			this.portraitController.transform.Rotate(Vector3.right, this.vertRotation, Space.World);
		}
		if (this.autoRotationSpeed != 0f && this.restrictRotation)
		{
			this.autoRotationSpeed = Mathf.Abs(this.autoRotationSpeed) * Mathf.Sign(angle);
		}
	}

	// Token: 0x0600564A RID: 22090 RVA: 0x001BCC40 File Offset: 0x001BAE40
	public void ResetRotation()
	{
		this.portraitController.transform.localRotation = Quaternion.Euler(this.defaultOrientation);
		if (this.vertRotation != 0f)
		{
			this.portraitController.transform.Rotate(Vector3.right, this.vertRotation, Space.World);
		}
	}

	// Token: 0x0600564B RID: 22091 RVA: 0x001BCC94 File Offset: 0x001BAE94
	public void AddToEnvironment(GameObject element)
	{
		if (this._environment == null)
		{
			this._environment = new List<GameObject>();
		}
		this._environment.Add(element);
		element.transform.parent = this.environmentHolder.transform;
		GameUtils.ChangeChildrenLayers(element, "InSceneUI_Alternative");
	}

	// Token: 0x0600564C RID: 22092 RVA: 0x001BCCE4 File Offset: 0x001BAEE4
	public void RemoveFromEnvironment(GameObject element)
	{
		if (this._environment == null)
		{
			DebugSystem.LogError("Can not remove element because _environment is null!");
			return;
		}
		if (this._environment.Contains(element))
		{
			this._environment.Remove(element);
			UnityEngine.Object.Destroy(element);
		}
		else
		{
			DebugSystem.LogError("Could not find element to remove from environment!");
		}
	}

	// Token: 0x0600564D RID: 22093 RVA: 0x001BCD3C File Offset: 0x001BAF3C
	public void PlaceInFrontOfNewUI()
	{
		this.SetCameraDepth(5);
	}

	// Token: 0x0600564E RID: 22094 RVA: 0x001BCD48 File Offset: 0x001BAF48
	public void PlaceBehindNewUI()
	{
		this.SetCameraDepth(3);
	}

	// Token: 0x0600564F RID: 22095 RVA: 0x001BCD54 File Offset: 0x001BAF54
	private void SetCameraDepth(int depth)
	{
		this.modelCamera.depth = (float)depth;
		if (this.environmentCamera != null)
		{
			this.environmentCamera.depth = (float)depth;
		}
		if (PerformanceManager.PostFXQuality != PerformanceInfo.ePOSTFX_QUALITY.Off)
		{
			EBPostFXManager.Instance.UpdateSharedRTDepth();
		}
	}

	// Token: 0x06005650 RID: 22096 RVA: 0x001BCDA4 File Offset: 0x001BAFA4
	public void Show(bool show)
	{
		if (show)
		{
			this.Show();
		}
		else
		{
			this.Hide();
		}
	}

	// Token: 0x06005651 RID: 22097 RVA: 0x001BCDC0 File Offset: 0x001BAFC0
	public void Hide()
	{
		base.gameObject.SetActive(false);
		UIScene._scenes.Remove(this);
		this.LightingCheck();
	}

	// Token: 0x06005652 RID: 22098 RVA: 0x001BCDE0 File Offset: 0x001BAFE0
	public void Show()
	{
		base.gameObject.SetActive(true);
		if (this._inventoryPlayerUIController != null)
		{
			this._inventoryPlayerUIController.Refresh();
		}
		if (!UIScene._scenes.Contains(this))
		{
			UIScene._scenes.Add(this);
		}
		for (int i = 0; i < UIScene._scenes.Count; i++)
		{
			if (UIScene._scenes[i] == null)
			{
				UIScene._scenes.RemoveAt(i--);
			}
			else
			{
				UIScene._scenes[i].transform.localPosition = new Vector3((float)i * 100f, 0f, 0f);
			}
		}
		this.Relocate();
		if (this.enablePostFX)
		{
			this.LightingCheck();
		}
	}

	// Token: 0x06005653 RID: 22099 RVA: 0x001BCEB8 File Offset: 0x001BB0B8
	private void LightingCheck()
	{
		List<UIScene> list = UIScene._scenes.FindAll((UIScene scene) => !(scene == null) && scene.gameObject.activeInHierarchy);
		if (list.Count == 0)
		{
			LightingUtils.ToggleUILighting(false, null, null, false, null);
		}
		else
		{
			List<Camera> list2 = new List<Camera>();
			List<Camera> list3 = new List<Camera>();
			Camera camera = null;
			LightingProfileModel lightingProfileModel = null;
			for (int i = list.Count - 1; i >= 0; i--)
			{
				UIScene uiscene = list[i];
				if (uiscene.environmentCamera != null)
				{
					list2.Add(uiscene.environmentCamera);
				}
				list2.Add(uiscene.modelCamera);
				list3.Add(uiscene.modelCamera);
				if (uiscene.modelBackgroundCamera != null)
				{
					list2.Add(uiscene.modelBackgroundCamera);
				}
				if (uiscene.additionalRTCameras != null)
				{
					for (int j = 0; j < uiscene.additionalRTCameras.Length; j++)
					{
						if (!list2.Contains(uiscene.additionalRTCameras[j]))
						{
							list2.Add(uiscene.additionalRTCameras[j]);
						}
					}
				}
				camera = uiscene.modelCamera;
				lightingProfileModel = uiscene.AlternateLightingModel;
			}
			if (lightingProfileModel != null)
			{
				LightingUtils.SetLightingProfile(lightingProfileModel, true, false, list2, camera, true);
			}
			else
			{
				LightingUtils.ToggleUILighting(true, list2, camera, true, null);
			}
			FusionPostFXLightsaber.SetLightsaberOverrideCamera(list3.ToArray());
		}
	}

	// Token: 0x06005654 RID: 22100 RVA: 0x001BD024 File Offset: 0x001BB224
	public void Destroy()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06005655 RID: 22101 RVA: 0x001BD034 File Offset: 0x001BB234
	private void OnDestroy()
	{
		if (this.locatorWidget != null)
		{
			UIWidget uiwidget = this.locatorWidget;
			uiwidget.onChange = (UIWidget.OnDimensionsChanged)Delegate.Remove(uiwidget.onChange, new UIWidget.OnDimensionsChanged(this.Relocate));
		}
		if (this._environment != null)
		{
			foreach (GameObject obj in this._environment)
			{
				UnityEngine.Object.Destroy(obj);
			}
		}
		Assets.Unload("UIPrefabs/General/UIScene");
		UIScene._scenes.Remove(this);
		this.LightingCheck();
	}

	// Token: 0x06005656 RID: 22102 RVA: 0x001BD0FC File Offset: 0x001BB2FC
	public void SetLocator(UIWidget locator)
	{
		if (this.locatorWidget != null)
		{
			UIWidget uiwidget = this.locatorWidget;
			uiwidget.onChange = (UIWidget.OnDimensionsChanged)Delegate.Remove(uiwidget.onChange, new UIWidget.OnDimensionsChanged(this.Relocate));
		}
		this.locatorWidget = locator;
		if (this.locatorWidget != null)
		{
			UIWidget uiwidget2 = this.locatorWidget;
			uiwidget2.onChange = (UIWidget.OnDimensionsChanged)Delegate.Combine(uiwidget2.onChange, new UIWidget.OnDimensionsChanged(this.Relocate));
		}
		this.Relocate();
	}

	// Token: 0x06005657 RID: 22103 RVA: 0x001BD188 File Offset: 0x001BB388
	[ContextMenu("Relocate")]
	public void Relocate()
	{
		if (this.locatorWidget != null)
		{
			Collider component = this.locatorWidget.GetComponent<Collider>();
			this.modelCamera.ResetProjectionMatrix();
			Vector3 center = component.bounds.center;
			float orthographicSize = UIHierarchyHelper.Instance.MainUICamera.GetComponent<Camera>().orthographicSize;
			center.x /= (float)Screen.width * orthographicSize / (float)Screen.height;
			center.y /= orthographicSize;
			center.z = 0f;
			float num = component.bounds.size.y / (2f * orthographicSize);
			this.modelCamera.projectionMatrix = Matrix4x4.TRS(center, Quaternion.identity, new Vector3(num, num, 1f)) * this.modelCamera.projectionMatrix;
		}
		else
		{
			DebugSystem.LogWarning("Could not Relocate scene because of null locator!");
		}
	}

	// Token: 0x06005658 RID: 22104 RVA: 0x001BD27C File Offset: 0x001BB47C
	private void Update()
	{
		if (!this._isPaused)
		{
			if (this.autoRotationSpeed != 0f)
			{
				if (this.vertRotation != 0f)
				{
					this.portraitController.transform.Rotate(Vector3.right, -this.vertRotation, Space.World);
				}
				float num = this.autoRotationSpeed * UnityEngine.Time.deltaTime + this.portraitController.transform.eulerAngles.y;
				if (this.restrictRotation)
				{
					if (Mathf.DeltaAngle(num, this.rotationRange.y) < 0f)
					{
						num = Mathf.LerpAngle(this.portraitController.transform.eulerAngles.y, this.rotationRange.y, 0.5f);
						if (Mathf.Abs(Mathf.DeltaAngle(num, this.rotationRange.y)) < 0.001f)
						{
							this.autoRotationSpeed = -this.autoRotationSpeed;
						}
					}
					else if (Mathf.DeltaAngle(num, this.rotationRange.x) > 0f)
					{
						num = Mathf.LerpAngle(this.portraitController.transform.eulerAngles.y, this.rotationRange.x, 0.5f);
						if (Mathf.Abs(Mathf.DeltaAngle(num, this.rotationRange.x)) < 0.001f)
						{
							this.autoRotationSpeed = -this.autoRotationSpeed;
						}
					}
				}
				this.portraitController.transform.rotation = Quaternion.Euler(new Vector3(this.portraitController.transform.eulerAngles.x, num, this.portraitController.transform.eulerAngles.z));
				if (this.vertRotation != 0f)
				{
					this.portraitController.transform.Rotate(Vector3.right, this.vertRotation, Space.World);
				}
			}
			if (this.hoverHeight != 0f)
			{
				this.hoverT += UnityEngine.Time.deltaTime;
				float y = this.hoverCenter + Mathf.Sin(this.hoverT * 2f * 3.1415927f * this.hoverPeriod) * this.hoverHeight;
				this.portraitController.transform.localPosition = new Vector3(0f, y, this.depthOffset);
			}
		}
		else if (this.hoverHeight != 0f)
		{
			float y = Mathf.Lerp(this.portraitController.transform.localPosition.y, this.hoverCenter, 0.5f);
			this.portraitController.transform.localPosition = new Vector3(0f, y, this.depthOffset);
		}
	}

	// Token: 0x04005B02 RID: 23298
	public Camera modelCamera;

	// Token: 0x04005B03 RID: 23299
	public Camera environmentCamera;

	// Token: 0x04005B04 RID: 23300
	public Camera modelBackgroundCamera;

	// Token: 0x04005B05 RID: 23301
	public Camera[] additionalRTCameras;

	// Token: 0x04005B06 RID: 23302
	public SpiritPortraitUIController portraitController;

	// Token: 0x04005B07 RID: 23303
	public GameObject environmentHolder;

	// Token: 0x04005B08 RID: 23304
	public UIWidget locatorWidget;

	// Token: 0x04005B09 RID: 23305
	public bool restrictRotation;

	// Token: 0x04005B0A RID: 23306
	public Vector2 rotationRange = new Vector2(-75f, 75f);

	// Token: 0x04005B0B RID: 23307
	public Vector3 defaultOrientation;

	// Token: 0x04005B0C RID: 23308
	public float autoRotationSpeed;

	// Token: 0x04005B0D RID: 23309
	public bool enablePostFX = true;

	// Token: 0x04005B0E RID: 23310
	public float depthOffset;

	// Token: 0x04005B0F RID: 23311
	public float vertRotation;

	// Token: 0x04005B10 RID: 23312
	public float hoverCenter;

	// Token: 0x04005B11 RID: 23313
	public float hoverHeight;

	// Token: 0x04005B12 RID: 23314
	public float hoverPeriod;

	// Token: 0x04005B13 RID: 23315
	private float hoverT;

	// Token: 0x04005B14 RID: 23316
	private bool _isPaused;

	// Token: 0x04005B15 RID: 23317
	private bool _canSettingsOverrideValues;

	// Token: 0x04005B16 RID: 23318
	private InventoryPlayerUIController _inventoryPlayerUIController;

	// Token: 0x04005B17 RID: 23319
	private List<GameObject> _environment;

	// Token: 0x04005B18 RID: 23320
	private LightingProfileModel _alternateLightingModel;

	// Token: 0x04005B19 RID: 23321
	private static List<UIScene> _scenes = new List<UIScene>();
}
