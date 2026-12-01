using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000200 RID: 512
public class LightsaberController : WeaponController
{
	// Token: 0x17000275 RID: 629
	// (get) Token: 0x060011C2 RID: 4546 RVA: 0x0008A3A4 File Offset: 0x000885A4
	private float width
	{
		get
		{
			if (this.isInventory)
			{
				return 1.1f;
			}
			return 1.2f;
		}
	}

	// Token: 0x17000276 RID: 630
	// (get) Token: 0x060011C3 RID: 4547 RVA: 0x0008A3BC File Offset: 0x000885BC
	private float _lossyScale
	{
		get
		{
			return base.transform.lossyScale.x;
		}
	}

	// Token: 0x060011C4 RID: 4548 RVA: 0x0008A3DC File Offset: 0x000885DC
	public static void SetTrail(bool trails)
	{
		LightsaberController._trailsEnabled = trails;
	}

	// Token: 0x060011C5 RID: 4549 RVA: 0x0008A3E4 File Offset: 0x000885E4
	public override bool IsReady()
	{
		return this._isReadyLightsaber;
	}

	// Token: 0x060011C6 RID: 4550 RVA: 0x0008A3EC File Offset: 0x000885EC
	private bool IsReadyInternal()
	{
		return this._isReadyLightsaber && !(this.saberRoot == null) && this.saberRoot.activeInHierarchy;
	}

	// Token: 0x060011C7 RID: 4551 RVA: 0x0008A418 File Offset: 0x00088618
	private bool CheckNulls()
	{
		return !(this.saberRoot == null) && !(this.endBone == null) && !(this.trailBone == null);
	}

	// Token: 0x17000277 RID: 631
	// (get) Token: 0x060011C8 RID: 4552 RVA: 0x0008A45C File Offset: 0x0008865C
	private FusionAudio.eEvent _onSound
	{
		get
		{
			if (this.isInventory)
			{
				return FusionAudio.eEvent.SFX_Inventory_Lightsaber_Activate;
			}
			return FusionAudio.eEvent.SFX_Ability_Lightsaber_Activate;
		}
	}

	// Token: 0x17000278 RID: 632
	// (get) Token: 0x060011C9 RID: 4553 RVA: 0x0008A474 File Offset: 0x00088674
	private FusionAudio.eEvent _offSound
	{
		get
		{
			if (this.isInventory)
			{
				return FusionAudio.eEvent.SFX_Inventory_Lightsaber_Deactivate;
			}
			return FusionAudio.eEvent.SFX_Ability_Lightsaber_Deactivate;
		}
	}

	// Token: 0x17000279 RID: 633
	// (get) Token: 0x060011CA RID: 4554 RVA: 0x0008A48C File Offset: 0x0008868C
	private FusionAudio.eEvent _idleSound
	{
		get
		{
			if (this.isInventory)
			{
				return FusionAudio.eEvent.SFX_Inventory_Lightsaber_Idle;
			}
			return FusionAudio.eEvent.SFX_Ability_Lightsaber_Idle;
		}
	}

	// Token: 0x060011CB RID: 4555 RVA: 0x0008A4A4 File Offset: 0x000886A4
	public override void Initialize()
	{
		this._isReadyLightsaber = this.CheckNulls();
		if (!this._isReadyLightsaber)
		{
			return;
		}
		if (this.saberRoot != null)
		{
			this.saberRoot.SetActive(true);
		}
		this._offsetBone = this.endBone.localPosition.z;
		this._updatingSaberLength = false;
		this.endBone.localScale = new Vector3(this.width, this.width, 0f);
		this.trailBone.localScale = this.endBone.localScale;
		this.trailBone.rotation = this.endBone.rotation;
		this.trailBone.position = this.endBone.position;
		if (this.saberRoot != null)
		{
			this.saberRoot.SetActive(false);
		}
		if (PerformanceManager.BloomEnabled)
		{
			this.bladeMeshObject.GetComponent<Renderer>().material.shader = Shader.Find("Hidden/Fusion/Weapon/Lightsaber - Bloom");
		}
		if (this._weaponRenderer == null)
		{
			this._weaponRenderer = base.gameObject.GetComponent<Renderer>();
			this._rendererToggeled = false;
		}
	}

	// Token: 0x060011CC RID: 4556 RVA: 0x0008A5D8 File Offset: 0x000887D8
	private void Awake()
	{
		this.Initialize();
	}

	// Token: 0x060011CD RID: 4557 RVA: 0x0008A5E0 File Offset: 0x000887E0
	private void OnEnable()
	{
		if (this.isInventory)
		{
			this.Initialize();
		}
		if (this._saberTargetOn && this.IsReadyInternal())
		{
			this.StartLightsaberIdleSound(true, true);
		}
	}

	// Token: 0x060011CE RID: 4558 RVA: 0x0008A614 File Offset: 0x00088814
	private void OnDisable()
	{
		this.StartLightsaberIdleSound(false, true);
	}

	// Token: 0x060011CF RID: 4559 RVA: 0x0008A620 File Offset: 0x00088820
	public override void WeaponSpecialOn(bool forceAction = false)
	{
		if (this._rendererToggeled)
		{
			return;
		}
		if (forceAction)
		{
			this.SetQuickOn(true);
		}
		else
		{
			this.ExtendSaber();
		}
	}

	// Token: 0x060011D0 RID: 4560 RVA: 0x0008A654 File Offset: 0x00088854
	public override void WeaponSpecialOff(bool forceAction = false)
	{
		if (this._rendererToggeled)
		{
			return;
		}
		if (forceAction)
		{
			this.SetQuickOn(false);
		}
		else
		{
			this.CloseSaber();
		}
	}

	// Token: 0x060011D1 RID: 4561 RVA: 0x0008A688 File Offset: 0x00088888
	private void LateUpdate()
	{
		if (this._saberTargetOn && !this._updatingSaberLength && LightsaberController._trailsEnabled)
		{
			this.TrailUpdate();
		}
		this.CheckWeaponRenderer();
	}

	// Token: 0x060011D2 RID: 4562 RVA: 0x0008A6C4 File Offset: 0x000888C4
	private void CheckWeaponRenderer()
	{
		if (this._weaponRenderer.isVisible && this._rendererToggeled)
		{
			this._rendererToggeled = false;
			this.StartSaber();
			this.SetQuickOn(true);
		}
		if (this._saberTargetOn && !this._weaponRenderer.isVisible && !this._rendererToggeled)
		{
			this._rendererToggeled = true;
			this.SetQuickOn(false);
		}
	}

	// Token: 0x060011D3 RID: 4563 RVA: 0x0008A738 File Offset: 0x00088938
	private void TrailUpdate()
	{
		if (!this.IsReadyInternal())
		{
			return;
		}
		this._endExtended = this.endBone.TransformPoint(new Vector3(0f, 0f, 1f));
		this._trailExtended = Vector3.zero;
		float num = Vector3.Distance(this._trailLastFrame, this._endExtended);
		float num2 = 25f * Time.deltaTime * this._lossyScale;
		float num3 = 20f * Time.deltaTime * this._lossyScale;
		if (num > num3)
		{
			if (num > num2)
			{
				this._trailExtended = Vector3.MoveTowards(this._endExtended, this._trailLastFrame, num2);
			}
			else
			{
				this._trailExtended = Vector3.MoveTowards(this._trailLastFrame, this._endExtended, num3);
			}
			if (this.saberRoot != null)
			{
				this.trailBone.position = Vector3.MoveTowards(this.saberRoot.transform.position, this._trailExtended, this._offsetBone);
			}
			this.trailBone.rotation = Quaternion.LookRotation(this._trailExtended - this.trailBone.position);
			this._trailExtended = this.trailBone.TransformPoint(new Vector3(0f, 0f, 1f));
		}
		else
		{
			this._trailExtended = this._endExtended;
			this.trailBone.position = this.endBone.position;
			this.trailBone.rotation = this.endBone.rotation;
		}
		this._trailLastFrame = this._trailExtended;
	}

	// Token: 0x060011D4 RID: 4564 RVA: 0x0008A8D0 File Offset: 0x00088AD0
	private bool StartSaber()
	{
		if (!this.IsReadyInternal() && this._isReadyLightsaber && this.saberRoot != null)
		{
			if (this.saberRoot != null)
			{
				this.saberRoot.SetActive(true);
			}
			this._offsetBone = this.endBone.localPosition.z;
			this._updatingSaberLength = false;
			if (this.bladeMeshObject != null)
			{
				this.bladeMeshObject.layer = LayerMask.NameToLayer("Lightsaber");
			}
			this.StartLightsaberIdleSound(true, true);
			return true;
		}
		return false;
	}

	// Token: 0x060011D5 RID: 4565 RVA: 0x0008A978 File Offset: 0x00088B78
	private bool StopSaber()
	{
		if (this.IsReadyInternal())
		{
			if (this.saberRoot != null)
			{
				this.saberRoot.SetActive(false);
			}
			this._offsetBone = this.endBone.localPosition.z;
			this._updatingSaberLength = false;
			this._saberTargetOn = false;
			this.StartLightsaberIdleSound(false, true);
			return true;
		}
		return false;
	}

	// Token: 0x060011D6 RID: 4566 RVA: 0x0008A9E4 File Offset: 0x00088BE4
	private void ExtendSaber()
	{
		if (!this.IsReadyInternal())
		{
			this.StartSaber();
		}
		if (this.IsReadyInternal() && !this._updatingSaberLength && !this._saberTargetOn)
		{
			bool turnOn = true;
			if (this._saberCO != null)
			{
				base.StopCoroutine(this._saberCO);
			}
			this._saberCO = base.StartCoroutine(this.ExtendSaberCoroutine(turnOn));
		}
	}

	// Token: 0x060011D7 RID: 4567 RVA: 0x0008AA50 File Offset: 0x00088C50
	private void CloseSaber()
	{
		if (this.IsReadyInternal() && this._saberTargetOn)
		{
			if (this._updatingSaberLength)
			{
				return;
			}
			bool turnOn = false;
			if (this._saberCO != null)
			{
				base.StopCoroutine(this._saberCO);
			}
			this._saberCO = base.StartCoroutine(this.ExtendSaberCoroutine(turnOn));
		}
	}

	// Token: 0x060011D8 RID: 4568 RVA: 0x0008AAAC File Offset: 0x00088CAC
	private void StartLightsaberIdleSound(bool turnOn, bool ignoreOnOff = false)
	{
		if (turnOn)
		{
			if (!ignoreOnOff)
			{
				FusionAudio.PostEvent(this._onSound, base.gameObject, true);
			}
			FusionAudio.PostEvent(this._idleSound, base.gameObject, true);
		}
		else
		{
			if (!ignoreOnOff)
			{
				FusionAudio.PostEvent(this._offSound, base.gameObject, true);
			}
			FusionAudio.PostEvent(this._idleSound, base.gameObject, false);
		}
	}

	// Token: 0x060011D9 RID: 4569 RVA: 0x0008AB1C File Offset: 0x00088D1C
	private void SetQuickOn(bool turnOn = true)
	{
		if (!this._isReadyLightsaber)
		{
			return;
		}
		if (this._saberCO != null)
		{
			base.StopCoroutine(this._saberCO);
			this._updatingSaberLength = false;
		}
		if (!this.IsReadyInternal() && turnOn)
		{
			this.StartSaber();
		}
		this._saberTargetOn = turnOn;
		float z;
		if (turnOn)
		{
			z = 1.5f;
		}
		else
		{
			z = 0f;
		}
		this.endBone.localScale = new Vector3(this.width, this.width, z);
		this.trailBone.localScale = this.endBone.localScale;
		this.trailBone.localRotation = this.endBone.localRotation;
		this.trailBone.position = this.endBone.position;
		if (turnOn)
		{
			this._trailLastFrame = this._endExtended;
			this._endExtended = this.endBone.TransformPoint(new Vector3(0f, 0f, 1f));
			this._trailExtended = this._endExtended;
		}
		else
		{
			this.StopSaber();
		}
	}

	// Token: 0x060011DA RID: 4570 RVA: 0x0008AC38 File Offset: 0x00088E38
	private IEnumerator ExtendSaberCoroutine(bool turnOn = true)
	{
		if (!this.IsReadyInternal())
		{
			this._updatingSaberLength = false;
			base.StopCoroutine(this._saberCO);
		}
		if (!this.IsReadyInternal() && !turnOn)
		{
			base.StopCoroutine(this._saberCO);
			yield return null;
		}
		this.StartLightsaberIdleSound(turnOn, false);
		this._updatingSaberLength = true;
		this._saberTargetOn = turnOn;
		float timeExtend = 0f;
		this.trailBone.localScale = this.endBone.localScale;
		this.trailBone.localRotation = this.endBone.localRotation;
		while (timeExtend <= 0.5f)
		{
			timeExtend += Time.deltaTime;
			float amount = Mathf.Clamp01(timeExtend / 0.5f);
			float offset;
			if (turnOn)
			{
				offset = Mathf.Lerp(0f, 1.5f, amount);
			}
			else
			{
				offset = Mathf.Lerp(1.5f, 0f, amount);
			}
			this.endBone.localScale = new Vector3(this.width, this.width, offset);
			this.trailBone.localScale = this.endBone.localScale;
			this._endExtended = this.endBone.TransformPoint(new Vector3(0f, 0f, 1f));
			this._trailExtended = this._endExtended;
			yield return null;
		}
		this.trailBone.position = this.endBone.position;
		if (turnOn)
		{
			this._trailLastFrame = this._endExtended;
		}
		else
		{
			this.StopSaber();
		}
		if (this._saberCO != null)
		{
			this._updatingSaberLength = false;
			base.StopCoroutine(this._saberCO);
		}
		else
		{
			this._updatingSaberLength = false;
			yield return null;
		}
		yield break;
	}

	// Token: 0x04000DE9 RID: 3561
	private const float length = 1.5f;

	// Token: 0x04000DEA RID: 3562
	private const float extendTime = 0.5f;

	// Token: 0x04000DEB RID: 3563
	private const float trailSpeed = 20f;

	// Token: 0x04000DEC RID: 3564
	private const float trailMaxDistance = 25f;

	// Token: 0x04000DED RID: 3565
	public GameObject saberRoot;

	// Token: 0x04000DEE RID: 3566
	public Transform endBone;

	// Token: 0x04000DEF RID: 3567
	public Transform trailBone;

	// Token: 0x04000DF0 RID: 3568
	public GameObject bladeMeshObject;

	// Token: 0x04000DF1 RID: 3569
	private Renderer _weaponRenderer;

	// Token: 0x04000DF2 RID: 3570
	private bool _rendererToggeled;

	// Token: 0x04000DF3 RID: 3571
	private bool _saberTargetOn;

	// Token: 0x04000DF4 RID: 3572
	private Coroutine _saberCO;

	// Token: 0x04000DF5 RID: 3573
	private Vector3 _trailLastFrame;

	// Token: 0x04000DF6 RID: 3574
	private float _offsetBone;

	// Token: 0x04000DF7 RID: 3575
	private Vector3 _endLastFrame;

	// Token: 0x04000DF8 RID: 3576
	private bool _updatingSaberLength;

	// Token: 0x04000DF9 RID: 3577
	private Vector3 _endExtended;

	// Token: 0x04000DFA RID: 3578
	private Vector3 _trailExtended;

	// Token: 0x04000DFB RID: 3579
	private static bool _trailsEnabled;

	// Token: 0x04000DFC RID: 3580
	private bool _isReadyLightsaber;
}
