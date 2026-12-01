using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000B02 RID: 2818
public class UISlidingTab : MonoBehaviour
{
	// Token: 0x17000DBA RID: 3514
	// (get) Token: 0x06005661 RID: 22113 RVA: 0x001BD630 File Offset: 0x001BB830
	// (set) Token: 0x06005662 RID: 22114 RVA: 0x001BD638 File Offset: 0x001BB838
	public bool IsOpened { get; private set; }

	// Token: 0x17000DBB RID: 3515
	// (get) Token: 0x06005663 RID: 22115 RVA: 0x001BD644 File Offset: 0x001BB844
	public static float SlideTime
	{
		get
		{
			return UISlidingTab._slideTime;
		}
	}

	// Token: 0x06005664 RID: 22116 RVA: 0x001BD64C File Offset: 0x001BB84C
	private void Awake()
	{
		this.IsOpened = false;
		this.InitTweenOptions();
	}

	// Token: 0x06005665 RID: 22117 RVA: 0x001BD65C File Offset: 0x001BB85C
	public void Toggle()
	{
		if (this.IsOpened)
		{
			UISlidingTab._slideTime = 0.15f;
			this._tweenOptions["ease"] = LeanTweenType.easeInExpo;
			this.SlideClose();
		}
		else
		{
			UISlidingTab._slideTime = 0.3f;
			this._tweenOptions["ease"] = LeanTweenType.easeOutExpo;
			this.SlideOpen();
		}
	}

	// Token: 0x06005666 RID: 22118 RVA: 0x001BD6C8 File Offset: 0x001BB8C8
	public void SlideOpen()
	{
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_PanelSlideIn, true);
		this.IsOpened = true;
		this.FlipArrow();
		this.InitTweenOptions();
		LeanTween.moveLocal(base.gameObject, new Vector3(this.endPosition.x, this.endPosition.y, base.transform.localPosition.z), UISlidingTab._slideTime, this._tweenOptions);
	}

	// Token: 0x06005667 RID: 22119 RVA: 0x001BD73C File Offset: 0x001BB93C
	public void SlideClose()
	{
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_PanelSlideOut, true);
		this.IsOpened = false;
		this.FlipArrow();
		this.InitTweenOptions();
		LeanTween.moveLocal(base.gameObject, new Vector3(this.startPosition.x, this.startPosition.y, base.transform.localPosition.z), UISlidingTab._slideTime, this._tweenOptions);
	}

	// Token: 0x06005668 RID: 22120 RVA: 0x001BD7B0 File Offset: 0x001BB9B0
	private void OnSlideEnded()
	{
		if (this.onSlideEnded != null)
		{
			this.onSlideEnded();
		}
	}

	// Token: 0x06005669 RID: 22121 RVA: 0x001BD7C8 File Offset: 0x001BB9C8
	private void FlipArrow()
	{
		if (this.arrow != null)
		{
			Vector3 localScale = this.arrow.transform.localScale;
			localScale.x *= -1f;
			this.arrow.transform.localScale = localScale;
		}
	}

	// Token: 0x0600566A RID: 22122 RVA: 0x001BD81C File Offset: 0x001BBA1C
	private void OnSlideButton(GameObject go)
	{
		if (go == null)
		{
			return;
		}
		if (this._playerCameraComponent == null)
		{
			Camera main = Camera.main;
			this._playerCameraComponent = main.GetComponent<PlayerCameraComponent>();
		}
		if (this._playerCameraComponent != null && go != null)
		{
			string name = go.name;
			if (name != null)
			{
				if (UISlidingTab.<>f__switch$map3A == null)
				{
					UISlidingTab.<>f__switch$map3A = new Dictionary<string, int>(2)
					{
						{
							"Button_HeroTab",
							0
						},
						{
							"Button_ChatTab",
							1
						}
					};
				}
				int num;
				if (UISlidingTab.<>f__switch$map3A.TryGetValue(name, out num))
				{
					if (num != 0)
					{
						if (num != 1)
						{
						}
					}
				}
			}
		}
		this.Toggle();
	}

	// Token: 0x0600566B RID: 22123 RVA: 0x001BD8EC File Offset: 0x001BBAEC
	private void InitTweenOptions()
	{
		if (this._tweenOptions == null)
		{
			this._tweenOptions = new Hashtable();
			this._tweenOptions.Add("onComplete", "OnSlideEnded");
		}
	}

	// Token: 0x04005B1D RID: 23325
	public UISlidingTab.OnSlideEndedDelegate onSlideEnded;

	// Token: 0x04005B1E RID: 23326
	public Vector2 startPosition = new Vector2(0f, 0f);

	// Token: 0x04005B1F RID: 23327
	public Vector2 endPosition;

	// Token: 0x04005B20 RID: 23328
	public GameObject arrow;

	// Token: 0x04005B21 RID: 23329
	private static float _slideTime = 0.3f;

	// Token: 0x04005B22 RID: 23330
	private PlayerCameraComponent _playerCameraComponent;

	// Token: 0x04005B23 RID: 23331
	private Hashtable _tweenOptions;

	// Token: 0x02000BB0 RID: 2992
	// (Invoke) Token: 0x060059FC RID: 23036
	public delegate void OnSlideEndedDelegate();
}
