using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x02000A7E RID: 2686
public class SpiritSceneUIController : MonoBehaviour
{
	// Token: 0x06005293 RID: 21139 RVA: 0x001A95DC File Offset: 0x001A77DC
	public static GameObject LoadScene(string name = "UI_CrewPortrait_Container", bool useRevealItemModel = false)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Assets.Load<GameObject>("UIPrefabs/General/" + name));
		gameObject.name = name;
		gameObject.transform.position = Vector3.zero;
		if (useRevealItemModel)
		{
			gameObject.GetComponent<UIScene>().AlternateLightingModel = EnvironmentCatalog.Instance.GetModel("ItemReveal").GetLightingModel("Neutral");
		}
		return gameObject;
	}

	// Token: 0x17000D2C RID: 3372
	// (get) Token: 0x06005294 RID: 21140 RVA: 0x001A9644 File Offset: 0x001A7844
	// (set) Token: 0x06005295 RID: 21141 RVA: 0x001A964C File Offset: 0x001A784C
	public float ViewportWidth { get; set; }

	// Token: 0x17000D2D RID: 3373
	// (get) Token: 0x06005296 RID: 21142 RVA: 0x001A9658 File Offset: 0x001A7858
	public bool ShowingPortrait
	{
		get
		{
			return this._showingPortrait;
		}
	}

	// Token: 0x17000D2E RID: 3374
	// (get) Token: 0x06005297 RID: 21143 RVA: 0x001A9660 File Offset: 0x001A7860
	// (set) Token: 0x06005298 RID: 21144 RVA: 0x001A9668 File Offset: 0x001A7868
	public GearInstance Gear
	{
		get
		{
			return this._gear;
		}
		set
		{
			this.SetGear(value);
		}
	}

	// Token: 0x06005299 RID: 21145 RVA: 0x001A9674 File Offset: 0x001A7874
	public void Awake()
	{
		this.ClearVFX();
		if (OpaqueScreenHUDLogic.Instance())
		{
			OpaqueScreenHUDLogic.Instance().FadeToTransparent(0f, false);
		}
		this._showingPortrait = true;
	}

	// Token: 0x0600529A RID: 21146 RVA: 0x001A96B0 File Offset: 0x001A78B0
	public void Show()
	{
		if (this.cam == null)
		{
			return;
		}
		this._showingPortrait = true;
		this.cam.enabled = true;
	}

	// Token: 0x0600529B RID: 21147 RVA: 0x001A96D8 File Offset: 0x001A78D8
	public void Hide()
	{
		if (this.cam == null)
		{
			return;
		}
		this._showingPortrait = false;
		this.cam.enabled = false;
	}

	// Token: 0x0600529C RID: 21148 RVA: 0x001A9700 File Offset: 0x001A7900
	public void CenterSpirit()
	{
		this.cam.ResetProjectionMatrix();
	}

	// Token: 0x0600529D RID: 21149 RVA: 0x001A9710 File Offset: 0x001A7910
	public void AnimateSpirit(float delay, float duration, AnimationCurve curve)
	{
		base.StartCoroutine(this.AnimationCoroutine(delay, duration, curve));
	}

	// Token: 0x0600529E RID: 21150 RVA: 0x001A9724 File Offset: 0x001A7924
	public void OnDestroy()
	{
		this.ClearVFX();
		Assets.Unload("UIPrefabs/General/" + base.name);
		UnityEngine.Object.Destroy(this.scene.gameObject);
	}

	// Token: 0x0600529F RID: 21151 RVA: 0x001A9760 File Offset: 0x001A7960
	protected void SetGear(GearInstance gear)
	{
		if (this._gear == gear)
		{
			return;
		}
		this.ClearVFX();
		this._gear = gear;
		this.scene.modelCamera = this.cam;
		this.scene.InitializeGear(gear);
		this.scene.modelCamera.fieldOfView = 50f;
		this.LoadVFX();
	}

	// Token: 0x060052A0 RID: 21152 RVA: 0x001A97C0 File Offset: 0x001A79C0
	private IEnumerator AnimationCoroutine(float delay, float duration, AnimationCurve curve)
	{
		yield return new WaitForSeconds(delay);
		float t = 0f;
		while (t < duration)
		{
			yield return null;
			t += UnityEngine.Time.deltaTime;
			this.cam.ResetProjectionMatrix();
			this.cam.projectionMatrix = Matrix4x4.TRS(new Vector3(Mathf.Lerp(1f, this.ViewportWidth, curve.Evaluate(t / duration)) - 1f, 0f, 0f), Quaternion.identity, Vector3.one) * this.cam.projectionMatrix;
		}
		this.cam.ResetProjectionMatrix();
		this.cam.projectionMatrix = Matrix4x4.TRS(new Vector3(this.ViewportWidth - 1f, 0f, 0f), Quaternion.identity, Vector3.one) * this.cam.projectionMatrix;
		yield break;
	}

	// Token: 0x060052A1 RID: 21153 RVA: 0x001A9808 File Offset: 0x001A7A08
	private void LoadVFX()
	{
		if (this._gear == null)
		{
			return;
		}
		if (this.foregroundVFX != null)
		{
			string foregroundVFXPath = this.GetForegroundVFXPath();
			if (!string.IsNullOrEmpty(foregroundVFXPath))
			{
				this.foregroundVFX.SetActive(true);
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Assets.Load<GameObject>(foregroundVFXPath));
				gameObject.transform.parent = this.foregroundVFX.transform;
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localRotation = Quaternion.identity;
				gameObject.transform.localScale = Vector3.one;
			}
		}
		if (this.backgroundVFX != null)
		{
			string backgroundVFXPath = this.GetBackgroundVFXPath();
			if (!string.IsNullOrEmpty(backgroundVFXPath))
			{
				this.backgroundVFX.SetActive(true);
				GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(Assets.Load<GameObject>(backgroundVFXPath));
				gameObject2.transform.parent = this.backgroundVFX.transform;
				gameObject2.transform.localPosition = Vector3.zero;
				gameObject2.transform.localRotation = Quaternion.identity;
				gameObject2.transform.localScale = Vector3.one;
			}
		}
	}

	// Token: 0x060052A2 RID: 21154 RVA: 0x001A9924 File Offset: 0x001A7B24
	private void ClearVFX()
	{
		if (this._gear == null)
		{
			return;
		}
		if (this.foregroundVFX != null)
		{
			foreach (object obj in this.foregroundVFX.transform)
			{
				Transform transform = (Transform)obj;
				UnityEngine.Object.Destroy(transform.gameObject);
			}
			this.foregroundVFX.SetActive(false);
			string foregroundVFXPath = this.GetForegroundVFXPath();
			if (!string.IsNullOrEmpty(foregroundVFXPath))
			{
				Assets.Unload(foregroundVFXPath);
			}
		}
		if (this.backgroundVFX != null)
		{
			foreach (object obj2 in this.backgroundVFX.transform)
			{
				Transform transform2 = (Transform)obj2;
				UnityEngine.Object.Destroy(transform2.gameObject);
			}
			this.backgroundVFX.SetActive(false);
			string backgroundVFXPath = this.GetBackgroundVFXPath();
			if (!string.IsNullOrEmpty(backgroundVFXPath))
			{
				Assets.Unload(backgroundVFXPath);
			}
		}
	}

	// Token: 0x060052A3 RID: 21155 RVA: 0x001A9A88 File Offset: 0x001A7C88
	private string GetForegroundVFXPath()
	{
		return string.Empty;
	}

	// Token: 0x060052A4 RID: 21156 RVA: 0x001A9A90 File Offset: 0x001A7C90
	private string GetBackgroundVFXPath()
	{
		if (this._gear is SpiritInstance)
		{
			return this.GetSWATBackgroundVFXPath((this._gear as SpiritInstance).Model.rarity);
		}
		if (this._gear is ItemInstance)
		{
			return this.GetItemBackgroundVFXPath();
		}
		return string.Empty;
	}

	// Token: 0x060052A5 RID: 21157 RVA: 0x001A9AE8 File Offset: 0x001A7CE8
	private string GetSpiritBackgroundVFXPath()
	{
		SpiritInstance spiritInstance = this._gear as SpiritInstance;
		int num = (int)spiritInstance.Model.size;
		if (!Enum.IsDefined(typeof(SpiritModel.eSize), num))
		{
			return string.Empty;
		}
		if (spiritInstance.Model.element == eElement.None)
		{
			return string.Empty;
		}
		eElement element = spiritInstance.Model.element;
		string arg;
		if (element != eElement.Omni)
		{
			arg = spiritInstance.Model.element.ToString();
		}
		else
		{
			arg = "Prismatic";
			num = 2;
		}
		return string.Format("Bundles/VFX/FX_UI_Spirits/FX_UI_Spirit_BG_{0}_0{1}", arg, num);
	}

	// Token: 0x060052A6 RID: 21158 RVA: 0x001A9B94 File Offset: 0x001A7D94
	private string GetItemBackgroundVFXPath()
	{
		ItemInstance itemInstance = this._gear as ItemInstance;
		return this.GetSWATBackgroundVFXPath(itemInstance.Model.DisplayRarity);
	}

	// Token: 0x060052A7 RID: 21159 RVA: 0x001A9BC0 File Offset: 0x001A7DC0
	private string GetSWATBackgroundVFXPath(int rarity)
	{
		return UIConstants.GetValidVisualRarityPath("Bundles/VFX/FX_SWAT_UI/FX_UI_Gacha_BG_0{0}", rarity);
	}

	// Token: 0x04005701 RID: 22273
	private const string PREFAB_PATH = "UIPrefabs/General/";

	// Token: 0x04005702 RID: 22274
	public GameObject foregroundVFX;

	// Token: 0x04005703 RID: 22275
	public GameObject backgroundVFX;

	// Token: 0x04005704 RID: 22276
	public UIScene scene;

	// Token: 0x04005705 RID: 22277
	public Camera cam;

	// Token: 0x04005706 RID: 22278
	private bool _showingPortrait;

	// Token: 0x04005707 RID: 22279
	private GearInstance _gear;
}
