using System;
using UnityEngine;

// Token: 0x02000B13 RID: 2835
[ExecuteInEditMode]
public class UIFXCameraHelper : MonoBehaviour
{
	// Token: 0x060056D3 RID: 22227 RVA: 0x001BF6DC File Offset: 0x001BD8DC
	private void Awake()
	{
		if (Application.isPlaying)
		{
			UIWindowingSystem.Instance.onWindowOpens += this.OnWindowOpened;
			UIWindowingSystem.Instance.onWindowCloses += this.OnWindowClosed;
		}
	}

	// Token: 0x060056D4 RID: 22228 RVA: 0x001BF720 File Offset: 0x001BD920
	private void OnDestroy()
	{
		if (UIWindowingSystem.Instance != null)
		{
			UIWindowingSystem.Instance.onWindowOpens -= this.OnWindowOpened;
			UIWindowingSystem.Instance.onWindowCloses -= this.OnWindowClosed;
		}
	}

	// Token: 0x060056D5 RID: 22229 RVA: 0x001BF76C File Offset: 0x001BD96C
	private void OnWindowOpened(Window window)
	{
		if (window.windowable != null && window.windowable is RelicRevealUI && base.GetComponent<Camera>() != null)
		{
			this._previousParams = UIFXCameraHelper.GetCameraParams(base.GetComponent<Camera>());
			if (this.relicRevealCameraParams != null)
			{
				UIFXCameraHelper.SetCameraParams(base.GetComponent<Camera>(), this.relicRevealCameraParams);
			}
		}
	}

	// Token: 0x060056D6 RID: 22230 RVA: 0x001BF7D4 File Offset: 0x001BD9D4
	private void OnWindowClosed(Window window)
	{
		if (window.windowable != null && window.windowable is RelicRevealUI && base.GetComponent<Camera>() != null)
		{
			UIFXCameraHelper.SetCameraParams(base.GetComponent<Camera>(), this._previousParams);
		}
	}

	// Token: 0x060056D7 RID: 22231 RVA: 0x001BF814 File Offset: 0x001BDA14
	public static UIFXCameraHelper.UICameraParams GetCameraParams(Camera camera)
	{
		return new UIFXCameraHelper.UICameraParams
		{
			size = camera.orthographicSize,
			localPosition = camera.transform.localPosition,
			localRotation = camera.transform.localEulerAngles,
			localScale = camera.transform.localScale
		};
	}

	// Token: 0x060056D8 RID: 22232 RVA: 0x001BF868 File Offset: 0x001BDA68
	public static void SetCameraParams(Camera camera, UIFXCameraHelper.UICameraParams cameraParams)
	{
		camera.orthographicSize = cameraParams.size;
		camera.transform.localPosition = cameraParams.localPosition;
		camera.transform.localEulerAngles = cameraParams.localRotation;
		camera.transform.localScale = cameraParams.localScale;
	}

	// Token: 0x04005B8F RID: 23439
	private UIFXCameraHelper.UICameraParams _previousParams;

	// Token: 0x04005B90 RID: 23440
	[HideInInspector]
	[SerializeField]
	public UIFXCameraHelper.UICameraParams relicRevealCameraParams;

	// Token: 0x02000B14 RID: 2836
	[Serializable]
	public class UICameraParams
	{
		// Token: 0x04005B91 RID: 23441
		public float size;

		// Token: 0x04005B92 RID: 23442
		public Vector3 localPosition;

		// Token: 0x04005B93 RID: 23443
		public Vector3 localRotation;

		// Token: 0x04005B94 RID: 23444
		public Vector3 localScale;
	}
}
