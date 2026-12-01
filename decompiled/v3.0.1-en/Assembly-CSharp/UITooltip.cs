using System;
using UnityEngine;

// Token: 0x0200018F RID: 399
[AddComponentMenu("NGUI/UI/Tooltip")]
public class UITooltip : MonoBehaviour
{
	// Token: 0x1700022F RID: 559
	// (get) Token: 0x06000EF7 RID: 3831 RVA: 0x0007EAC8 File Offset: 0x0007CCC8
	public static bool isVisible
	{
		get
		{
			return UITooltip.mInstance != null && UITooltip.mInstance.mTarget == 1f;
		}
	}

	// Token: 0x06000EF8 RID: 3832 RVA: 0x0007EAFC File Offset: 0x0007CCFC
	private void Awake()
	{
		UITooltip.mInstance = this;
	}

	// Token: 0x06000EF9 RID: 3833 RVA: 0x0007EB04 File Offset: 0x0007CD04
	private void OnDestroy()
	{
		UITooltip.mInstance = null;
	}

	// Token: 0x06000EFA RID: 3834 RVA: 0x0007EB0C File Offset: 0x0007CD0C
	protected virtual void Start()
	{
		this.mTrans = base.transform;
		this.mWidgets = base.GetComponentsInChildren<UIWidget>();
		this.mPos = this.mTrans.localPosition;
		if (this.uiCamera == null)
		{
			this.uiCamera = NGUITools.FindCameraForLayer(base.gameObject.layer);
		}
		this.SetAlpha(0f);
	}

	// Token: 0x06000EFB RID: 3835 RVA: 0x0007EB74 File Offset: 0x0007CD74
	protected virtual void Update()
	{
		if (this.mCurrent != this.mTarget)
		{
			this.mCurrent = Mathf.Lerp(this.mCurrent, this.mTarget, RealTime.deltaTime * this.appearSpeed);
			if (Mathf.Abs(this.mCurrent - this.mTarget) < 0.001f)
			{
				this.mCurrent = this.mTarget;
			}
			this.SetAlpha(this.mCurrent * this.mCurrent);
			if (this.scalingTransitions)
			{
				Vector3 b = this.mSize * 0.25f;
				b.y = -b.y;
				Vector3 localScale = Vector3.one * (1.5f - this.mCurrent * 0.5f);
				Vector3 localPosition = Vector3.Lerp(this.mPos - b, this.mPos, this.mCurrent);
				this.mTrans.localPosition = localPosition;
				this.mTrans.localScale = localScale;
			}
		}
	}

	// Token: 0x06000EFC RID: 3836 RVA: 0x0007EC70 File Offset: 0x0007CE70
	protected virtual void SetAlpha(float val)
	{
		int i = 0;
		int num = this.mWidgets.Length;
		while (i < num)
		{
			UIWidget uiwidget = this.mWidgets[i];
			Color color = uiwidget.color;
			color.a = val;
			uiwidget.color = color;
			i++;
		}
	}

	// Token: 0x06000EFD RID: 3837 RVA: 0x0007ECB8 File Offset: 0x0007CEB8
	protected virtual void SetText(string tooltipText)
	{
		if (this.text != null && !string.IsNullOrEmpty(tooltipText))
		{
			this.mTarget = 1f;
			this.text.text = tooltipText;
			this.mPos = Input.mousePosition;
			Transform transform = this.text.transform;
			Vector3 localPosition = transform.localPosition;
			Vector3 localScale = transform.localScale;
			this.mSize = this.text.printedSize;
			this.mSize.x = this.mSize.x * localScale.x;
			this.mSize.y = this.mSize.y * localScale.y;
			if (this.background != null)
			{
				Vector4 border = this.background.border;
				this.mSize.x = this.mSize.x + (border.x + border.z + (localPosition.x - border.x) * 2f);
				this.mSize.y = this.mSize.y + (border.y + border.w + (-localPosition.y - border.y) * 2f);
				this.background.width = Mathf.RoundToInt(this.mSize.x);
				this.background.height = Mathf.RoundToInt(this.mSize.y);
			}
			if (this.uiCamera != null)
			{
				this.mPos.x = Mathf.Clamp01(this.mPos.x / (float)Screen.width);
				this.mPos.y = Mathf.Clamp01(this.mPos.y / (float)Screen.height);
				float num = this.uiCamera.orthographicSize / this.mTrans.parent.lossyScale.y;
				float num2 = (float)Screen.height * 0.5f / num;
				Vector2 vector = new Vector2(num2 * this.mSize.x / (float)Screen.width, num2 * this.mSize.y / (float)Screen.height);
				this.mPos.x = Mathf.Min(this.mPos.x, 1f - vector.x);
				this.mPos.y = Mathf.Max(this.mPos.y, vector.y);
				this.mTrans.position = this.uiCamera.ViewportToWorldPoint(this.mPos);
				this.mPos = this.mTrans.localPosition;
				this.mPos.x = Mathf.Round(this.mPos.x);
				this.mPos.y = Mathf.Round(this.mPos.y);
				this.mTrans.localPosition = this.mPos;
			}
			else
			{
				if (this.mPos.x + this.mSize.x > (float)Screen.width)
				{
					this.mPos.x = (float)Screen.width - this.mSize.x;
				}
				if (this.mPos.y - this.mSize.y < 0f)
				{
					this.mPos.y = this.mSize.y;
				}
				this.mPos.x = this.mPos.x - (float)Screen.width * 0.5f;
				this.mPos.y = this.mPos.y - (float)Screen.height * 0.5f;
			}
		}
		else
		{
			this.mTarget = 0f;
		}
	}

	// Token: 0x06000EFE RID: 3838 RVA: 0x0007F06C File Offset: 0x0007D26C
	public static void ShowText(string tooltipText)
	{
		if (UITooltip.mInstance != null)
		{
			UITooltip.mInstance.SetText(tooltipText);
		}
	}

	// Token: 0x04000BE4 RID: 3044
	protected static UITooltip mInstance;

	// Token: 0x04000BE5 RID: 3045
	public Camera uiCamera;

	// Token: 0x04000BE6 RID: 3046
	public UILabel text;

	// Token: 0x04000BE7 RID: 3047
	public UISprite background;

	// Token: 0x04000BE8 RID: 3048
	public float appearSpeed = 10f;

	// Token: 0x04000BE9 RID: 3049
	public bool scalingTransitions = true;

	// Token: 0x04000BEA RID: 3050
	protected Transform mTrans;

	// Token: 0x04000BEB RID: 3051
	protected float mTarget;

	// Token: 0x04000BEC RID: 3052
	protected float mCurrent;

	// Token: 0x04000BED RID: 3053
	protected Vector3 mPos;

	// Token: 0x04000BEE RID: 3054
	protected Vector3 mSize = Vector3.zero;

	// Token: 0x04000BEF RID: 3055
	protected UIWidget[] mWidgets;
}
