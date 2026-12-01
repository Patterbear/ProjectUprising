using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020007D7 RID: 2007
public class WipeTransitionUIController : TransitionUIController
{
	// Token: 0x170007C1 RID: 1985
	// (get) Token: 0x06003A0E RID: 14862 RVA: 0x00146668 File Offset: 0x00144868
	// (set) Token: 0x06003A0F RID: 14863 RVA: 0x00146670 File Offset: 0x00144870
	public static bool IsInTransition { get; private set; }

	// Token: 0x170007C2 RID: 1986
	// (get) Token: 0x06003A10 RID: 14864 RVA: 0x00146678 File Offset: 0x00144878
	private WipeTransitionModel Model
	{
		get
		{
			return this._model as WipeTransitionModel;
		}
	}

	// Token: 0x06003A11 RID: 14865 RVA: 0x00146688 File Offset: 0x00144888
	public void Awake()
	{
		this._renderTexture = Assets.Load<RenderTexture>("Bundles/VFX/FX_SWAT_UI/SW_Wipe_RenderTexture_" + ((!GameEngine.UseHDAssets) ? "SD" : "HD"));
	}

	// Token: 0x06003A12 RID: 14866 RVA: 0x001466C4 File Offset: 0x001448C4
	protected override void OnDestroy()
	{
		base.OnDestroy();
		Assets.Unload(this._renderTexture);
		WipeTransitionUIController.IsInTransition = false;
	}

	// Token: 0x06003A13 RID: 14867 RVA: 0x001466E0 File Offset: 0x001448E0
	protected override IEnumerator StartTransition(bool shouldPlace)
	{
		WipeTransitionUIController.IsInTransition = true;
		if (UIHierarchyHelper.Instance != null)
		{
			Camera mainCamera = (!(GameVars.MainCamera != null)) ? null : GameVars.MainCamera.GetComponent<Camera>();
			Camera uiCamera = (!(UIHierarchyHelper.Instance.MainUICamera != null)) ? null : UIHierarchyHelper.Instance.MainUICamera.GetComponent<Camera>();
			List<Camera> cameras = null;
			if (UIWindowingSystem.Instance.IsUIBlockingScreen)
			{
				Camera vfxCamera = null;
				if (this._topmostAtStart != null)
				{
					vfxCamera = this._topmostAtStart.GetComponentInChildren<Camera>();
				}
				cameras = new List<Camera>
				{
					vfxCamera,
					uiCamera
				};
			}
			else
			{
				cameras = new List<Camera>
				{
					mainCamera,
					uiCamera
				};
			}
			if (WipeTransitionUIController.extraCameras.Count > 0)
			{
				cameras.InsertRange(0, WipeTransitionUIController.extraCameras);
			}
			for (int i = 0; i < cameras.Count; i++)
			{
				Camera c = cameras[i];
				if (c != null)
				{
					c.targetTexture = this._renderTexture;
					c.Render();
					c.targetTexture = null;
				}
			}
			UIRoot root = UIHierarchyHelper.Instance.GetComponent<UIRoot>();
			this.wipeTexture.mainTexture = this._renderTexture;
			if (root != null)
			{
				this.wipeTexture.width = root.activeHeight * 2;
			}
			this._baseClip = this.wipePanel.baseClipRegion;
		}
		yield return base.StartCoroutine(base.StartTransition(shouldPlace));
		yield break;
	}

	// Token: 0x06003A14 RID: 14868 RVA: 0x0014670C File Offset: 0x0014490C
	protected override void UpdateTransition(float progress)
	{
		Vector4 baseClipRegion = new Vector4(0f, this._baseClip.y, Mathf.Max(this._baseClip.z * (1f - progress), 1f), this._baseClip.w);
		switch (this.Model.direction)
		{
		case WipeTransitionUIController.eDirection.LeftToRight:
			baseClipRegion.x = this._baseClip.x + this._baseClip.z / 2f;
			baseClipRegion.z *= 2f;
			break;
		case WipeTransitionUIController.eDirection.RightToLeft:
			baseClipRegion.x = this._baseClip.x - this._baseClip.z / 2f;
			baseClipRegion.z *= 2f;
			break;
		case WipeTransitionUIController.eDirection.Center:
			baseClipRegion.x = this._baseClip.x;
			break;
		}
		this.wipePanel.baseClipRegion = baseClipRegion;
	}

	// Token: 0x06003A15 RID: 14869 RVA: 0x00146818 File Offset: 0x00144A18
	public static void AddExtraCamera(Camera cam)
	{
		if (cam != null)
		{
			WipeTransitionUIController.extraCameras.Add(cam);
		}
	}

	// Token: 0x06003A16 RID: 14870 RVA: 0x00146834 File Offset: 0x00144A34
	public static void RemoveExtraCamera(Camera cam)
	{
		if (cam != null)
		{
			WipeTransitionUIController.extraCameras.Remove(cam);
		}
	}

	// Token: 0x04004315 RID: 17173
	public UIPanel wipePanel;

	// Token: 0x04004316 RID: 17174
	public UITexture wipeTexture;

	// Token: 0x04004317 RID: 17175
	public static List<Camera> extraCameras = new List<Camera>();

	// Token: 0x04004318 RID: 17176
	private RenderTexture _renderTexture;

	// Token: 0x04004319 RID: 17177
	private Vector4 _baseClip;

	// Token: 0x020007D8 RID: 2008
	public enum eDirection
	{
		// Token: 0x0400431C RID: 17180
		LeftToRight,
		// Token: 0x0400431D RID: 17181
		RightToLeft,
		// Token: 0x0400431E RID: 17182
		Center
	}
}
