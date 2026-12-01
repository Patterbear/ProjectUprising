using System;
using UnityEngine;

// Token: 0x0200047E RID: 1150
public class ParallaxGyroMonitor
{
	// Token: 0x1700051D RID: 1309
	// (get) Token: 0x060024EF RID: 9455 RVA: 0x000DF8FC File Offset: 0x000DDAFC
	// (set) Token: 0x060024F0 RID: 9456 RVA: 0x000DF904 File Offset: 0x000DDB04
	public float ScaleX
	{
		get
		{
			return this._scaleX;
		}
		set
		{
			this._scaleX = value;
		}
	}

	// Token: 0x1700051E RID: 1310
	// (get) Token: 0x060024F1 RID: 9457 RVA: 0x000DF910 File Offset: 0x000DDB10
	// (set) Token: 0x060024F2 RID: 9458 RVA: 0x000DF918 File Offset: 0x000DDB18
	public float ScaleY
	{
		get
		{
			return this._scaleY;
		}
		set
		{
			this._scaleY = value;
		}
	}

	// Token: 0x1700051F RID: 1311
	// (get) Token: 0x060024F3 RID: 9459 RVA: 0x000DF924 File Offset: 0x000DDB24
	public Vector3 RotationValue
	{
		get
		{
			return new Vector3(this.ValueY, this.ValueX, 0f);
		}
	}

	// Token: 0x17000520 RID: 1312
	// (get) Token: 0x060024F4 RID: 9460 RVA: 0x000DF93C File Offset: 0x000DDB3C
	public Vector3 Value
	{
		get
		{
			return new Vector3(this.ValueX, this.ValueY, 0f);
		}
	}

	// Token: 0x17000521 RID: 1313
	// (get) Token: 0x060024F5 RID: 9461 RVA: 0x000DF954 File Offset: 0x000DDB54
	public float ValueX
	{
		get
		{
			return this.ScaleX * this._normalizedX;
		}
	}

	// Token: 0x17000522 RID: 1314
	// (get) Token: 0x060024F6 RID: 9462 RVA: 0x000DF964 File Offset: 0x000DDB64
	public float ValueY
	{
		get
		{
			return this.ScaleY * this._normalizedY;
		}
	}

	// Token: 0x17000523 RID: 1315
	// (get) Token: 0x060024F7 RID: 9463 RVA: 0x000DF974 File Offset: 0x000DDB74
	// (set) Token: 0x060024F8 RID: 9464 RVA: 0x000DF97C File Offset: 0x000DDB7C
	public float InputAngleLimitX
	{
		get
		{
			return this._inputAngleLimitX;
		}
		set
		{
			this._inputAngleLimitX = value;
		}
	}

	// Token: 0x17000524 RID: 1316
	// (get) Token: 0x060024F9 RID: 9465 RVA: 0x000DF988 File Offset: 0x000DDB88
	// (set) Token: 0x060024FA RID: 9466 RVA: 0x000DF990 File Offset: 0x000DDB90
	public float InputAngleLimitY
	{
		get
		{
			return this._inputAngleLimitY;
		}
		set
		{
			this._inputAngleLimitY = value;
		}
	}

	// Token: 0x060024FB RID: 9467 RVA: 0x000DF99C File Offset: 0x000DDB9C
	public void Update()
	{
		Quaternion quaternion = Quaternion.identity;
		if (Input.gyro.enabled && UserData.MotionEnabled)
		{
			quaternion = Input.gyro.attitude;
			if (this._baseAttitude == Quaternion.identity)
			{
				this._baseAttitude = quaternion;
			}
			Vector3 eulerAngles = (Quaternion.Inverse(this._baseAttitude) * quaternion).eulerAngles;
			if (eulerAngles.x > 180f)
			{
				eulerAngles.x -= 360f;
			}
			if (eulerAngles.y > 180f)
			{
				eulerAngles.y -= 360f;
			}
			if (eulerAngles.x > 60f || eulerAngles.x < -60f || eulerAngles.y > 60f || eulerAngles.y < -60f)
			{
				this._baseAttitude = quaternion;
			}
			eulerAngles.x = Mathf.Clamp(eulerAngles.x, -this._inputAngleLimitY, this._inputAngleLimitY);
			eulerAngles.y = Mathf.Clamp(eulerAngles.y, -this._inputAngleLimitX, this._inputAngleLimitX);
			this._normalizedY = eulerAngles.x / this._inputAngleLimitY;
			this._normalizedX = eulerAngles.y / this._inputAngleLimitX;
			Quaternion identity = Quaternion.identity;
			identity.eulerAngles = new Vector3(0f, 0f, eulerAngles.z);
			this._baseAttitude *= identity;
			this._baseAttitude = Quaternion.Slerp(this._baseAttitude, quaternion, Time.deltaTime);
		}
		else
		{
			this._normalizedX = 0f;
			this._normalizedY = 0f;
		}
	}

	// Token: 0x04003074 RID: 12404
	private float _scaleX = 1f;

	// Token: 0x04003075 RID: 12405
	private float _scaleY = 1f;

	// Token: 0x04003076 RID: 12406
	private float _inputAngleLimitX = 30f;

	// Token: 0x04003077 RID: 12407
	private float _inputAngleLimitY = 30f;

	// Token: 0x04003078 RID: 12408
	private float _normalizedX;

	// Token: 0x04003079 RID: 12409
	private float _normalizedY;

	// Token: 0x0400307A RID: 12410
	private Quaternion _baseAttitude = Quaternion.identity;
}
