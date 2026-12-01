using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200091E RID: 2334
public class AbilityButtonLogic : MonoBehaviour
{
	// Token: 0x17000BB9 RID: 3001
	// (get) Token: 0x06004653 RID: 18003 RVA: 0x0016A6EC File Offset: 0x001688EC
	// (set) Token: 0x06004654 RID: 18004 RVA: 0x0016A6F4 File Offset: 0x001688F4
	public int Index
	{
		get
		{
			return this._index;
		}
		set
		{
			this._index = value;
			if (this._index >= 0 && this._index < AbilityButtonLogic.sKeyCodes.Length)
			{
				this._keyCode = AbilityButtonLogic.sKeyCodes[this._index];
			}
		}
	}

	// Token: 0x17000BBA RID: 3002
	// (get) Token: 0x06004655 RID: 18005 RVA: 0x0016A730 File Offset: 0x00168930
	// (set) Token: 0x06004656 RID: 18006 RVA: 0x0016A738 File Offset: 0x00168938
	public AbilityButtonLogic.eHighlightType Highlight
	{
		get
		{
			return this._highlight;
		}
		set
		{
			this._highlight = value;
		}
	}

	// Token: 0x17000BBB RID: 3003
	// (get) Token: 0x06004657 RID: 18007 RVA: 0x0016A744 File Offset: 0x00168944
	// (set) Token: 0x06004658 RID: 18008 RVA: 0x0016A74C File Offset: 0x0016894C
	public bool Selected
	{
		get
		{
			return this._selected;
		}
		set
		{
			this._selected = value;
		}
	}

	// Token: 0x17000BBC RID: 3004
	// (get) Token: 0x06004659 RID: 18009 RVA: 0x0016A758 File Offset: 0x00168958
	// (set) Token: 0x0600465A RID: 18010 RVA: 0x0016A760 File Offset: 0x00168960
	public bool LabelVisible
	{
		get
		{
			return this._labelVisible;
		}
		set
		{
			this._labelVisible = value;
			if (this.label != null)
			{
				this.label.gameObject.SetActive(this._labelVisible);
			}
		}
	}

	// Token: 0x17000BBD RID: 3005
	// (get) Token: 0x0600465B RID: 18011 RVA: 0x0016A79C File Offset: 0x0016899C
	// (set) Token: 0x0600465C RID: 18012 RVA: 0x0016A7D0 File Offset: 0x001689D0
	public string LabelText
	{
		get
		{
			return (!(this.label == null)) ? this.label.text : string.Empty;
		}
		set
		{
			if (this.label != null)
			{
				this.label.text = value;
			}
		}
	}

	// Token: 0x17000BBE RID: 3006
	// (get) Token: 0x0600465D RID: 18013 RVA: 0x0016A7F0 File Offset: 0x001689F0
	// (set) Token: 0x0600465E RID: 18014 RVA: 0x0016A7F8 File Offset: 0x001689F8
	public bool MeetsRequirements
	{
		get
		{
			return this._meetsRequirements;
		}
		set
		{
			this._meetsRequirements = value;
			this.RenderState();
		}
	}

	// Token: 0x17000BBF RID: 3007
	// (get) Token: 0x0600465F RID: 18015 RVA: 0x0016A808 File Offset: 0x00168A08
	// (set) Token: 0x06004660 RID: 18016 RVA: 0x0016A810 File Offset: 0x00168A10
	public static Dictionary<eSlotNumber, AbilityButtonLogic> SlotToButton { get; private set; }

	// Token: 0x06004661 RID: 18017 RVA: 0x0016A818 File Offset: 0x00168A18
	private void Awake()
	{
		if (AbilityButtonLogic.SlotToButton == null)
		{
			AbilityButtonLogic.SlotToButton = new Dictionary<eSlotNumber, AbilityButtonLogic>();
		}
	}

	// Token: 0x06004662 RID: 18018 RVA: 0x0016A830 File Offset: 0x00168A30
	public static void Preload()
	{
		Assets.Load<Material>("Materials/DesaturationTextureMaterial");
		Assets.Load<GameObject>("Bundles/VFX/FX_ultimateButton_Full");
	}

	// Token: 0x06004663 RID: 18019 RVA: 0x0016A848 File Offset: 0x00168A48
	private void Start()
	{
		AbilityButtonLogic.SlotToButton.Add(this.slotNumber, this);
		this._desaturationMaterial = Assets.Load<Material>("Materials/DesaturationTextureMaterial");
		if (this._desaturationMaterial == null)
		{
			DebugSystem.Log("Couldn't load desaturation material", LogType.Error);
		}
	}

	// Token: 0x06004664 RID: 18020 RVA: 0x0016A888 File Offset: 0x00168A88
	private void OnDestroy()
	{
		Assets.Unload(this._desaturationMaterial);
		Assets.Unload("Bundles/VFX/FX_ultimateButton_Full");
		if (AbilityButtonLogic.SlotToButton[this.slotNumber] == this)
		{
			AbilityButtonLogic.SlotToButton.Remove(this.slotNumber);
		}
	}

	// Token: 0x06004665 RID: 18021 RVA: 0x0016A8D8 File Offset: 0x00168AD8
	public void Update()
	{
		if (Input.GetKeyDown(this._keyCode))
		{
			if (Input.GetKey(KeyCode.LeftAlt))
			{
				PlayerManager.LocalPlayerController().AbilityComponent.TeachGesture(this._index + eSlotNumber.Mobility, null);
			}
			else
			{
				this.AbilityButtonPressed();
			}
		}
		if (Input.GetKeyUp(this._keyCode))
		{
			this.AbilityButtonReleased();
		}
		this.RenderState();
	}

	// Token: 0x06004666 RID: 18022 RVA: 0x0016A944 File Offset: 0x00168B44
	private void RenderState()
	{
		if (this.cooldownSprite != null)
		{
			if ((this.cooldownSprite.gameObject.activeSelf || this.abilityTexture.mainTexture == null) && this._ultimateActiveFx != null)
			{
				UnityEngine.Object.Destroy(this._ultimateActiveFx);
			}
			this.abilityTexture.material = null;
			if (!this._meetsRequirements)
			{
				this.abilityTexture.material = this._desaturationMaterial;
				this.cooldownSprite.gameObject.SetActive(false);
			}
			else if (this._highlight == AbilityButtonLogic.eHighlightType.Unusable)
			{
				this.abilityTexture.material = this._desaturationMaterial;
			}
			else if (this._highlight == AbilityButtonLogic.eHighlightType.None)
			{
				if (this._fill > 0f && !this.cooldownSprite.gameObject.activeSelf)
				{
					this.abilityTexture.material = this._desaturationMaterial;
					this.cooldownSprite.gameObject.SetActive(true);
				}
				else if (this._fill == 0f && this.cooldownSprite.gameObject.activeSelf)
				{
					this.cooldownSprite.gameObject.SetActive(false);
					this.CreateAbilityActiveFX();
				}
			}
			else if (!this.cooldownSprite.gameObject.activeSelf)
			{
				this.cooldownSprite.gameObject.SetActive(true);
				this.abilityTexture.material = this._desaturationMaterial;
			}
			else if (this._highlight == AbilityButtonLogic.eHighlightType.Disabled)
			{
				this.abilityTexture.material = this._desaturationMaterial;
			}
		}
	}

	// Token: 0x06004667 RID: 18023 RVA: 0x0016AAFC File Offset: 0x00168CFC
	public void HighlightCooldown()
	{
		if (this.cooldownScaleTweener)
		{
			this.cooldownScaleTweener.tweenFactor = 0f;
			this.cooldownScaleTweener.PlayForward();
		}
		if (this.cooldownColorTweener)
		{
			this.cooldownColorTweener.tweenFactor = 0f;
			this.cooldownColorTweener.PlayForward();
		}
	}

	// Token: 0x06004668 RID: 18024 RVA: 0x0016AB60 File Offset: 0x00168D60
	private void CreateAbilityActiveFX()
	{
		if (this.ultimateActiveFxTarget != null)
		{
			this._ultimateActiveFx = UIUtils.Insert(this.abilityTexture, "Bundles/VFX/FX_ultimateButton_Full");
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_EnergyFull, true);
		}
	}

	// Token: 0x06004669 RID: 18025 RVA: 0x0016AB98 File Offset: 0x00168D98
	public void AbilityButtonPressed()
	{
		if (GameVars.paused || !this._meetsRequirements)
		{
			return;
		}
		if (this.ultimateActiveFxTarget != null && this._ultimateActiveFx != null)
		{
			UnityEngine.Object.Destroy(this._ultimateActiveFx);
		}
		EventManager.instance.Raise(new AbilityButtonEvent(this._index, AbilityButtonEvent.eType.Press));
	}

	// Token: 0x0600466A RID: 18026 RVA: 0x0016AC00 File Offset: 0x00168E00
	public void AbilityButtonReleased()
	{
		if (GameVars.paused || !this._meetsRequirements)
		{
			return;
		}
		EventManager.instance.Raise(new AbilityButtonEvent(this._index, AbilityButtonEvent.eType.Release));
	}

	// Token: 0x0600466B RID: 18027 RVA: 0x0016AC3C File Offset: 0x00168E3C
	public void SetCooldown(float percentage)
	{
		this._fill = Mathf.Clamp01(1f - percentage);
		if (this.cooldownSprite && this.applyRadialFillCooldown)
		{
			this.cooldownSprite.fillAmount = this._fill;
		}
	}

	// Token: 0x0600466C RID: 18028 RVA: 0x0016AC88 File Offset: 0x00168E88
	public void SetSprite(string iconPath)
	{
		if (this.abilityTexture != null)
		{
			if (string.IsNullOrEmpty(iconPath))
			{
				this.abilityTexture.mainTexture = null;
			}
			else
			{
				this.abilityTexture.LoadMainTexture(iconPath);
			}
		}
	}

	// Token: 0x0600466D RID: 18029 RVA: 0x0016ACC4 File Offset: 0x00168EC4
	public void SetUnequipped(bool isShow)
	{
		base.GetComponent<UIWidget>().alpha = ((!isShow) ? 0.4f : 1f);
		Collider component = this.abilityTexture.GetComponent<Collider>();
		if (component != null)
		{
			component.enabled = isShow;
		}
		if (!isShow)
		{
			this.SetSprite(null);
		}
	}

	// Token: 0x0600466E RID: 18030 RVA: 0x0016AD20 File Offset: 0x00168F20
	public void Flourish()
	{
		if (!this._flourishing)
		{
			base.StartCoroutine(this.FlourishCoroutine());
		}
	}

	// Token: 0x0600466F RID: 18031 RVA: 0x0016AD3C File Offset: 0x00168F3C
	private IEnumerator FlourishCoroutine()
	{
		this._flourishing = true;
		Vector3 startScale = base.transform.localScale;
		Vector3 largerScale = startScale * 1.2f;
		largerScale.z = startScale.z;
		WaitForSeconds wait = new WaitForSeconds(0.15f);
		for (int i = 0; i < 4; i++)
		{
			LeanTween.scale(base.gameObject, largerScale, 0.15f);
			yield return wait;
			LeanTween.scale(base.gameObject, startScale, 0.15f);
			yield return wait;
		}
		base.transform.localScale = startScale;
		this._flourishing = false;
		yield break;
	}

	// Token: 0x04004BCE RID: 19406
	private static KeyCode[] sKeyCodes = new KeyCode[]
	{
		KeyCode.Alpha1,
		KeyCode.Alpha2,
		KeyCode.Alpha3,
		KeyCode.Alpha4,
		KeyCode.Alpha5,
		KeyCode.Alpha6,
		KeyCode.Alpha7,
		KeyCode.Alpha8,
		KeyCode.Alpha9,
		KeyCode.Alpha0
	};

	// Token: 0x04004BCF RID: 19407
	public eSlotNumber slotNumber;

	// Token: 0x04004BD0 RID: 19408
	public UITextureAsync abilityTexture;

	// Token: 0x04004BD1 RID: 19409
	public UILabel label;

	// Token: 0x04004BD2 RID: 19410
	public GameObject ultimateActiveFxTarget;

	// Token: 0x04004BD3 RID: 19411
	public UISprite abilityFrame;

	// Token: 0x04004BD4 RID: 19412
	public UISprite gestureIcon;

	// Token: 0x04004BD5 RID: 19413
	public UISprite cooldownSprite;

	// Token: 0x04004BD6 RID: 19414
	public UITweener cooldownSpriteTween;

	// Token: 0x04004BD7 RID: 19415
	public TweenScale cooldownScaleTweener;

	// Token: 0x04004BD8 RID: 19416
	public TweenColor cooldownColorTweener;

	// Token: 0x04004BD9 RID: 19417
	public bool applyRadialFillCooldown;

	// Token: 0x04004BDA RID: 19418
	private GameObject _ultimateActiveFx;

	// Token: 0x04004BDB RID: 19419
	private AbilityButtonLogic.eHighlightType _highlight;

	// Token: 0x04004BDC RID: 19420
	private float _fill;

	// Token: 0x04004BDD RID: 19421
	private bool _selected;

	// Token: 0x04004BDE RID: 19422
	private bool _meetsRequirements = true;

	// Token: 0x04004BDF RID: 19423
	private bool _labelVisible;

	// Token: 0x04004BE0 RID: 19424
	private bool _flourishing;

	// Token: 0x04004BE1 RID: 19425
	private int _index;

	// Token: 0x04004BE2 RID: 19426
	private KeyCode _keyCode;

	// Token: 0x04004BE3 RID: 19427
	private StatsComponent _statsComponent;

	// Token: 0x04004BE4 RID: 19428
	private Material _desaturationMaterial;

	// Token: 0x0200091F RID: 2335
	public enum eHighlightType
	{
		// Token: 0x04004BE7 RID: 19431
		None,
		// Token: 0x04004BE8 RID: 19432
		Unusable,
		// Token: 0x04004BE9 RID: 19433
		Disabled
	}
}
