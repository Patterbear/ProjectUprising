using System;
using UnityEngine;

// Token: 0x02000A36 RID: 2614
public class OpaqueScreenHUDLogic : MonoBehaviour
{
	// Token: 0x06004F95 RID: 20373 RVA: 0x00199584 File Offset: 0x00197784
	public static OpaqueScreenHUDLogic Instance()
	{
		return OpaqueScreenHUDLogic._instance;
	}

	// Token: 0x06004F96 RID: 20374 RVA: 0x0019958C File Offset: 0x0019778C
	public void FadeToOpaque(float time, bool turnOffHUD)
	{
		this._fader.FadeToOpaque(time);
		if (turnOffHUD && UIHierarchyHelper.Instance)
		{
			UIHierarchyHelper.Instance.ShowRegularHUD(false, this._fader.CalculateFadeTimeRemaining());
		}
	}

	// Token: 0x06004F97 RID: 20375 RVA: 0x001995D0 File Offset: 0x001977D0
	public void FadeToTransparent(float time, bool turnOnHUD)
	{
		this._fader.FadeToTransparent(time);
		if (turnOnHUD && UIHierarchyHelper.Instance)
		{
			UIHierarchyHelper.Instance.ShowRegularHUD(true, this._fader.CalculateFadeTimeRemaining());
		}
	}

	// Token: 0x06004F98 RID: 20376 RVA: 0x00199614 File Offset: 0x00197814
	private void Start()
	{
		OpaqueScreenHUDLogic._instance = this;
	}

	// Token: 0x06004F99 RID: 20377 RVA: 0x0019961C File Offset: 0x0019781C
	private void OnDestroy()
	{
		OpaqueScreenHUDLogic._instance = null;
	}

	// Token: 0x06004F9A RID: 20378 RVA: 0x00199624 File Offset: 0x00197824
	private void OnEnable()
	{
		this._fader = new OpaqueScreenHUDLogic.SpriteFader<UISprite>(this.screenBlocker);
	}

	// Token: 0x06004F9B RID: 20379 RVA: 0x00199638 File Offset: 0x00197838
	private void Update()
	{
		this._fader.Update();
	}

	// Token: 0x04005442 RID: 21570
	public GameObject screenBlocker;

	// Token: 0x04005443 RID: 21571
	private OpaqueScreenHUDLogic.SpriteFader<UISprite> _fader;

	// Token: 0x04005444 RID: 21572
	private static OpaqueScreenHUDLogic _instance;

	// Token: 0x02000A37 RID: 2615
	public class SpriteFader<T> where T : UIWidget
	{
		// Token: 0x06004F9C RID: 20380 RVA: 0x00199648 File Offset: 0x00197848
		public SpriteFader(GameObject obj)
		{
			if (obj)
			{
				this._sprite = obj.GetComponent<T>();
			}
			this.SetActive(false);
		}

		// Token: 0x06004F9D RID: 20381 RVA: 0x0019968C File Offset: 0x0019788C
		public SpriteFader(T obj)
		{
			this._sprite = obj;
			this.SetActive(false);
		}

		// Token: 0x06004F9E RID: 20382 RVA: 0x001996C0 File Offset: 0x001978C0
		public void FadeToOpaque(float time)
		{
			if (time <= 1E-45f)
			{
				this.SetActive(true);
				this._alphaMode = OpaqueScreenHUDLogic.SpriteFader<T>.eAlphaMode.opaque;
				this._sprite.alpha = 1f;
				return;
			}
			switch (this._alphaMode)
			{
			case OpaqueScreenHUDLogic.SpriteFader<T>.eAlphaMode.fadingToTransparent:
				this._alphaMode = OpaqueScreenHUDLogic.SpriteFader<T>.eAlphaMode.fadingToOpaque;
				this._startingFadeTime = this.CalculateFakeStartTimeForDirectionChange(this._fadeLength, time);
				break;
			case OpaqueScreenHUDLogic.SpriteFader<T>.eAlphaMode.fadingToOpaque:
				this._startingFadeTime = this.CalculateFakeStartTime(this._fadeLength, time);
				break;
			case OpaqueScreenHUDLogic.SpriteFader<T>.eAlphaMode.transparent:
				this.SetActive(true);
				if (null != this._sprite)
				{
					this._sprite.alpha = 0f;
				}
				this._alphaMode = OpaqueScreenHUDLogic.SpriteFader<T>.eAlphaMode.fadingToOpaque;
				this._startingFadeTime = Time.time;
				break;
			}
			this._fadeLength = time;
		}

		// Token: 0x06004F9F RID: 20383 RVA: 0x001997AC File Offset: 0x001979AC
		public void FadeToTransparent(float time)
		{
			if (time <= 1E-45f)
			{
				this.SetActive(false);
				this._alphaMode = OpaqueScreenHUDLogic.SpriteFader<T>.eAlphaMode.transparent;
				return;
			}
			switch (this._alphaMode)
			{
			case OpaqueScreenHUDLogic.SpriteFader<T>.eAlphaMode.fadingToTransparent:
				this._startingFadeTime = this.CalculateFakeStartTime(this._fadeLength, time);
				break;
			case OpaqueScreenHUDLogic.SpriteFader<T>.eAlphaMode.fadingToOpaque:
				this._alphaMode = OpaqueScreenHUDLogic.SpriteFader<T>.eAlphaMode.fadingToTransparent;
				this._startingFadeTime = this.CalculateFakeStartTimeForDirectionChange(this._fadeLength, time);
				break;
			case OpaqueScreenHUDLogic.SpriteFader<T>.eAlphaMode.opaque:
				this._alphaMode = OpaqueScreenHUDLogic.SpriteFader<T>.eAlphaMode.fadingToTransparent;
				this._startingFadeTime = Time.time;
				break;
			}
			this._fadeLength = time;
		}

		// Token: 0x06004FA0 RID: 20384 RVA: 0x0019984C File Offset: 0x00197A4C
		public float CalculateFadeTimeRemaining()
		{
			OpaqueScreenHUDLogic.SpriteFader<T>.eAlphaMode alphaMode = this._alphaMode;
			if (alphaMode != OpaqueScreenHUDLogic.SpriteFader<T>.eAlphaMode.fadingToTransparent && alphaMode != OpaqueScreenHUDLogic.SpriteFader<T>.eAlphaMode.fadingToOpaque)
			{
				return 0f;
			}
			return Mathf.Clamp(this._fadeLength - (Time.time - this._startingFadeTime), 0f, this._fadeLength);
		}

		// Token: 0x06004FA1 RID: 20385 RVA: 0x001998A0 File Offset: 0x00197AA0
		public bool IsActive()
		{
			return null != this._sprite && this._sprite.gameObject.activeSelf;
		}

		// Token: 0x06004FA2 RID: 20386 RVA: 0x001998D4 File Offset: 0x00197AD4
		public void Update()
		{
			if (this.IsActive())
			{
				float num = (Time.time - this._startingFadeTime) / this._fadeLength;
				OpaqueScreenHUDLogic.SpriteFader<T>.eAlphaMode alphaMode = this._alphaMode;
				if (alphaMode != OpaqueScreenHUDLogic.SpriteFader<T>.eAlphaMode.fadingToTransparent)
				{
					if (alphaMode == OpaqueScreenHUDLogic.SpriteFader<T>.eAlphaMode.fadingToOpaque)
					{
						if (num > 1f)
						{
							num = 1f;
							this._alphaMode = OpaqueScreenHUDLogic.SpriteFader<T>.eAlphaMode.opaque;
						}
						this._sprite.alpha = num;
					}
				}
				else
				{
					num = 1f - num;
					if (num <= 0f)
					{
						this.SetActive(false);
						this._alphaMode = OpaqueScreenHUDLogic.SpriteFader<T>.eAlphaMode.transparent;
					}
					else
					{
						this._sprite.alpha = num;
					}
				}
			}
		}

		// Token: 0x06004FA3 RID: 20387 RVA: 0x0019998C File Offset: 0x00197B8C
		private float CalculateFakeStartTimeForDirectionChange(float currentFadeTime, float newFadeTime)
		{
			float num = Mathf.Min((Time.time - this._startingFadeTime) / currentFadeTime, 1f);
			float num2 = 1f - num;
			return Time.time - num2 * newFadeTime;
		}

		// Token: 0x06004FA4 RID: 20388 RVA: 0x001999C4 File Offset: 0x00197BC4
		private float CalculateFakeStartTime(float currentFadeTime, float newFadeTime)
		{
			float num = (Time.time - this._startingFadeTime) / currentFadeTime;
			return Time.time - num * newFadeTime;
		}

		// Token: 0x06004FA5 RID: 20389 RVA: 0x001999EC File Offset: 0x00197BEC
		private void SetActive(bool active)
		{
			if (null != this._sprite && this._sprite.gameObject.activeSelf != active)
			{
				NGUITools.SetActive(this._sprite.gameObject, active);
			}
		}

		// Token: 0x04005445 RID: 21573
		private T _sprite;

		// Token: 0x04005446 RID: 21574
		private OpaqueScreenHUDLogic.SpriteFader<T>.eAlphaMode _alphaMode = OpaqueScreenHUDLogic.SpriteFader<T>.eAlphaMode.transparent;

		// Token: 0x04005447 RID: 21575
		private float _startingFadeTime;

		// Token: 0x04005448 RID: 21576
		private float _fadeLength = 0.5f;

		// Token: 0x02000A38 RID: 2616
		private enum eAlphaMode
		{
			// Token: 0x0400544A RID: 21578
			fadingToTransparent,
			// Token: 0x0400544B RID: 21579
			fadingToOpaque,
			// Token: 0x0400544C RID: 21580
			opaque,
			// Token: 0x0400544D RID: 21581
			transparent
		}
	}
}
