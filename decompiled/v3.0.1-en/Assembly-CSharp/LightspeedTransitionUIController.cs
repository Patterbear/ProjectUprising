using System;
using System.Collections;
using EB.Sparx;
using UnityEngine;

// Token: 0x020007D1 RID: 2001
public class LightspeedTransitionUIController : TransitionUIController
{
	// Token: 0x170007BA RID: 1978
	// (get) Token: 0x060039E4 RID: 14820 RVA: 0x00146140 File Offset: 0x00144340
	private LightspeedTransitionModel Model
	{
		get
		{
			return this._model as LightspeedTransitionModel;
		}
	}

	// Token: 0x060039E5 RID: 14821 RVA: 0x00146150 File Offset: 0x00144350
	protected override void OnDestroy()
	{
		base.OnDestroy();
		Camera mainCamera = UICamera.mainCamera;
		if (mainCamera != null)
		{
			mainCamera.enabled = true;
		}
		if (this._vfx != null)
		{
			WipeTransitionUIController.RemoveExtraCamera(this._vfx.GetComponentInChildren<Camera>());
		}
		UnityEngine.Object.Destroy(this._vfx);
		GameEngine.Instance.LoginListener.LogoffEvent -= this.OnLogOff;
	}

	// Token: 0x060039E6 RID: 14822 RVA: 0x001461C4 File Offset: 0x001443C4
	protected override IEnumerator StartTransition(bool shouldPlace)
	{
		GameEngine.Instance.LoginListener.LogoffEvent += this.OnLogOff;
		Camera uiCam = UICamera.mainCamera;
		if (uiCam != null)
		{
			uiCam.enabled = false;
		}
		this._vfx = (GameObject)UnityEngine.Object.Instantiate(this.inPrefab.Value);
		if (this._vfx != null && this.Model.world != null)
		{
			this._vfxAnimator = this._vfx.GetComponent<Animator>();
			HyperspaceVFX hyperspace = this._vfx.GetComponent<HyperspaceVFX>();
			GameUtils.LoadChild(hyperspace.worldParent, SectorMapBaseUIController<FusionSector>.GetVFXPath(this.Model.world.WorldIconPrefab));
			UnityEngine.Object.DontDestroyOnLoad(this._vfx);
			WipeTransitionUIController.AddExtraCamera(this._vfx.GetComponentInChildren<Camera>());
		}
		yield return base.StartCoroutine(base.StartTransition(shouldPlace));
		yield break;
	}

	// Token: 0x060039E7 RID: 14823 RVA: 0x001461F0 File Offset: 0x001443F0
	protected override void UpdateTransition(float progress)
	{
		base.UpdateTransition(progress);
	}

	// Token: 0x060039E8 RID: 14824 RVA: 0x001461FC File Offset: 0x001443FC
	protected override void CloseTransition()
	{
		base.Finish();
		Camera mainCamera = UICamera.mainCamera;
		if (mainCamera != null)
		{
			mainCamera.enabled = true;
		}
	}

	// Token: 0x060039E9 RID: 14825 RVA: 0x00146228 File Offset: 0x00144428
	protected override bool IsComplete(float time)
	{
		bool flag = true;
		if (null != this._vfxAnimator)
		{
			flag = (this._vfxAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f);
		}
		return base.IsComplete(time) && flag;
	}

	// Token: 0x060039EA RID: 14826 RVA: 0x00146278 File Offset: 0x00144478
	private void OnLogOff(string error, Response response)
	{
		LoadingLogic loadingScreenInstance = UIUtils.GetLoadingScreenInstance();
		if (loadingScreenInstance != null)
		{
			loadingScreenInstance.ShowNewLoadingScreen();
		}
	}

	// Token: 0x060039EB RID: 14827 RVA: 0x001462A0 File Offset: 0x001444A0
	public override IEnumerator OnClosed()
	{
		yield return null;
		yield return base.StartCoroutine(base.OnClosed());
		yield break;
	}

	// Token: 0x04004304 RID: 17156
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference inPrefab;

	// Token: 0x04004305 RID: 17157
	private GameObject _vfx;

	// Token: 0x04004306 RID: 17158
	private Animator _vfxAnimator;
}
