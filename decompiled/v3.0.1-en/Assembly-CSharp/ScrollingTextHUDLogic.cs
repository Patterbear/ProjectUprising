using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000A5D RID: 2653
public class ScrollingTextHUDLogic : MonoBehaviour
{
	// Token: 0x06005130 RID: 20784 RVA: 0x001A17BC File Offset: 0x0019F9BC
	public static ScrollingTextHUDLogic Instance()
	{
		return ScrollingTextHUDLogic._instance;
	}

	// Token: 0x06005131 RID: 20785 RVA: 0x001A17C4 File Offset: 0x0019F9C4
	public bool StartScroll(string stringTableKey, float newTime, ScrollingTextHUDLogic.ScrollEndDelegate callback)
	{
		Hashtable hashtable = new Hashtable();
		hashtable["start_event"] = FusionTelemetry.eStartEvent.PrologueStarted;
		FusionTelemetry.PostEvent(FusionTelemetry.eTelemetryEvents.START_FLOW, 1, hashtable, false);
		if (null == this._root)
		{
			this._root = NGUITools.FindInParents<UIRoot>(this._textLabel.gameObject);
		}
		if (null != this._root && null != this._textLabel && !string.IsNullOrEmpty(stringTableKey))
		{
			if (this._onScrollEnd != null)
			{
				this._onScrollEnd(this.CalculateCompletion());
				this._onScrollEnd = null;
			}
			this._onScrollEnd = callback;
			this._textLabel.text = stringTableKey;
			this._textLabelFader.FadeToOpaque(0f);
			this._yScreenPosition = 0f;
			this._speedPerSecond = 1f / newTime;
			this.SetTextPosition(this._textLabel, this._yScreenPosition);
			return true;
		}
		return false;
	}

	// Token: 0x06005132 RID: 20786 RVA: 0x001A18BC File Offset: 0x0019FABC
	public void EndScroll(float fadeOutTime)
	{
		if (this._textLabelFader != null)
		{
			this._textLabelFader.FadeToTransparent(fadeOutTime);
		}
	}

	// Token: 0x06005133 RID: 20787 RVA: 0x001A18D8 File Offset: 0x0019FAD8
	public bool IsActive()
	{
		return this._textLabelFader != null && this._textLabelFader.IsActive();
	}

	// Token: 0x06005134 RID: 20788 RVA: 0x001A18F4 File Offset: 0x0019FAF4
	public float CalculateCompletionPerCent()
	{
		return this.CalculateCompletion() * 100f;
	}

	// Token: 0x06005135 RID: 20789 RVA: 0x001A1910 File Offset: 0x0019FB10
	private float CalculateCompletionDistance()
	{
		float num = (float)Screen.height / (float)this._root.minimumHeight;
		float num2 = (float)this._textLabel.height * num;
		return num2 + (float)Screen.height;
	}

	// Token: 0x06005136 RID: 20790 RVA: 0x001A194C File Offset: 0x0019FB4C
	private float CalculateCompletion()
	{
		if (this.IsActive())
		{
			return this._yScreenPosition / this.CalculateCompletionDistance();
		}
		return 0f;
	}

	// Token: 0x06005137 RID: 20791 RVA: 0x001A196C File Offset: 0x0019FB6C
	private void Scroll()
	{
		this._yScreenPosition += this._speedPerSecond * this.CalculateCompletionDistance() * Time.deltaTime;
	}

	// Token: 0x06005138 RID: 20792 RVA: 0x001A199C File Offset: 0x0019FB9C
	private void Start()
	{
		ScrollingTextHUDLogic._instance = this;
		this._UICam = UICamera.mainCamera;
	}

	// Token: 0x06005139 RID: 20793 RVA: 0x001A19B0 File Offset: 0x0019FBB0
	private void OnEnable()
	{
		if (null != this.textGameObject)
		{
			this._textLabel = this.textGameObject.GetComponent<UILabel>();
			this._textLabelFader = new OpaqueScreenHUDLogic.SpriteFader<UILabel>(this._textLabel);
		}
	}

	// Token: 0x0600513A RID: 20794 RVA: 0x001A19E8 File Offset: 0x0019FBE8
	private void Update()
	{
		if (this.IsActive())
		{
			this.Scroll();
			this.SetTextPosition(this._textLabel, this._yScreenPosition);
			float num = this.CalculateCompletion();
			if (num >= 1f)
			{
				this._textLabelFader.FadeToTransparent(0f);
			}
			this._textLabelFader.Update();
			if (!this.IsActive() && this._onScrollEnd != null)
			{
				this._onScrollEnd(num);
				this._onScrollEnd = null;
			}
		}
	}

	// Token: 0x0600513B RID: 20795 RVA: 0x001A1A70 File Offset: 0x0019FC70
	private void SetTextPosition(UILabel label, float yScreenPosition)
	{
		if (null == this._UICam)
		{
			this._UICam = UICamera.mainCamera;
			if (null == this._UICam)
			{
				return;
			}
		}
		float x = (float)Screen.width * 0.5f;
		Vector3 position = this._UICam.ScreenToWorldPoint(new Vector3(x, yScreenPosition, 0f));
		position.z = 0f;
		base.transform.position = position;
	}

	// Token: 0x040055C9 RID: 21961
	public const float YScrollTime = 20f;

	// Token: 0x040055CA RID: 21962
	public GameObject textGameObject;

	// Token: 0x040055CB RID: 21963
	private UILabel _textLabel;

	// Token: 0x040055CC RID: 21964
	private OpaqueScreenHUDLogic.SpriteFader<UILabel> _textLabelFader;

	// Token: 0x040055CD RID: 21965
	private float _yScreenPosition;

	// Token: 0x040055CE RID: 21966
	private float _speedPerSecond = 0.05f;

	// Token: 0x040055CF RID: 21967
	private Camera _UICam;

	// Token: 0x040055D0 RID: 21968
	private UIRoot _root;

	// Token: 0x040055D1 RID: 21969
	private ScrollingTextHUDLogic.ScrollEndDelegate _onScrollEnd;

	// Token: 0x040055D2 RID: 21970
	private static ScrollingTextHUDLogic _instance;

	// Token: 0x02000BAD RID: 2989
	// (Invoke) Token: 0x060059F0 RID: 23024
	public delegate void ScrollEndDelegate(float completion);
}
