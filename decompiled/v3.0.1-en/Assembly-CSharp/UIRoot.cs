using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000184 RID: 388
[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/Root")]
public class UIRoot : MonoBehaviour
{
	// Token: 0x1700020E RID: 526
	// (get) Token: 0x06000E95 RID: 3733 RVA: 0x0007C198 File Offset: 0x0007A398
	public int activeHeight
	{
		get
		{
			if (this.scalingStyle == UIRoot.Scaling.FixedSize)
			{
				return this.manualHeight;
			}
			if (this.scalingStyle == UIRoot.Scaling.FixedSizeOnMobiles)
			{
				return this.manualHeight;
			}
			Vector2 screenSize = NGUITools.screenSize;
			float num = screenSize.x / screenSize.y;
			if (screenSize.y < (float)this.minimumHeight)
			{
				screenSize.y = (float)this.minimumHeight;
				screenSize.x = screenSize.y * num;
			}
			else if (screenSize.y > (float)this.maximumHeight)
			{
				screenSize.y = (float)this.maximumHeight;
				screenSize.x = screenSize.y * num;
			}
			int num2 = Mathf.RoundToInt((!this.shrinkPortraitUI || screenSize.y <= screenSize.x) ? screenSize.y : (screenSize.y / num));
			return (!this.adjustByDPI) ? num2 : NGUIMath.AdjustByDPI((float)num2);
		}
	}

	// Token: 0x1700020F RID: 527
	// (get) Token: 0x06000E96 RID: 3734 RVA: 0x0007C29C File Offset: 0x0007A49C
	public float pixelSizeAdjustment
	{
		get
		{
			return this.GetPixelSizeAdjustment(Mathf.RoundToInt(NGUITools.screenSize.y));
		}
	}

	// Token: 0x06000E97 RID: 3735 RVA: 0x0007C2C4 File Offset: 0x0007A4C4
	public static float GetPixelSizeAdjustment(GameObject go)
	{
		UIRoot uiroot = NGUITools.FindInParents<UIRoot>(go);
		return (!(uiroot != null)) ? 1f : uiroot.pixelSizeAdjustment;
	}

	// Token: 0x06000E98 RID: 3736 RVA: 0x0007C2F4 File Offset: 0x0007A4F4
	public float GetPixelSizeAdjustment(int height)
	{
		height = Mathf.Max(2, height);
		if (this.scalingStyle == UIRoot.Scaling.FixedSize)
		{
			return (float)this.manualHeight / (float)height;
		}
		if (this.scalingStyle == UIRoot.Scaling.FixedSizeOnMobiles)
		{
			return (float)this.manualHeight / (float)height;
		}
		if (height < this.minimumHeight)
		{
			return (float)this.minimumHeight / (float)height;
		}
		if (height > this.maximumHeight)
		{
			return (float)this.maximumHeight / (float)height;
		}
		return 1f;
	}

	// Token: 0x06000E99 RID: 3737 RVA: 0x0007C36C File Offset: 0x0007A56C
	protected virtual void Awake()
	{
		this.mTrans = base.transform;
	}

	// Token: 0x06000E9A RID: 3738 RVA: 0x0007C37C File Offset: 0x0007A57C
	protected virtual void OnEnable()
	{
		UIRoot.list.Add(this);
	}

	// Token: 0x06000E9B RID: 3739 RVA: 0x0007C38C File Offset: 0x0007A58C
	protected virtual void OnDisable()
	{
		UIRoot.list.Remove(this);
	}

	// Token: 0x06000E9C RID: 3740 RVA: 0x0007C39C File Offset: 0x0007A59C
	protected virtual void Start()
	{
		UIOrthoCamera componentInChildren = base.GetComponentInChildren<UIOrthoCamera>();
		if (componentInChildren != null)
		{
			Debug.LogWarning("UIRoot should not be active at the same time as UIOrthoCamera. Disabling UIOrthoCamera.", componentInChildren);
			Camera component = componentInChildren.gameObject.GetComponent<Camera>();
			componentInChildren.enabled = false;
			if (component != null)
			{
				component.orthographicSize = 1f;
			}
		}
		else
		{
			this.Update();
		}
	}

	// Token: 0x06000E9D RID: 3741 RVA: 0x0007C3FC File Offset: 0x0007A5FC
	private void Update()
	{
		if (this.mTrans != null)
		{
			float num = (float)this.activeHeight;
			if (num > 0f)
			{
				float num2 = 2f / num;
				Vector3 localScale = this.mTrans.localScale;
				if (Mathf.Abs(localScale.x - num2) > 1E-45f || Mathf.Abs(localScale.y - num2) > 1E-45f || Mathf.Abs(localScale.z - num2) > 1E-45f)
				{
					this.mTrans.localScale = new Vector3(num2, num2, num2);
				}
			}
		}
	}

	// Token: 0x06000E9E RID: 3742 RVA: 0x0007C49C File Offset: 0x0007A69C
	public static void Broadcast(string funcName)
	{
		int i = 0;
		int count = UIRoot.list.Count;
		while (i < count)
		{
			UIRoot uiroot = UIRoot.list[i];
			if (uiroot != null)
			{
				uiroot.BroadcastMessage(funcName, SendMessageOptions.DontRequireReceiver);
			}
			i++;
		}
	}

	// Token: 0x06000E9F RID: 3743 RVA: 0x0007C4E8 File Offset: 0x0007A6E8
	public static void Broadcast(string funcName, object param)
	{
		if (param == null)
		{
			Debug.LogError("SendMessage is bugged when you try to pass 'null' in the parameter field. It behaves as if no parameter was specified.");
		}
		else
		{
			int i = 0;
			int count = UIRoot.list.Count;
			while (i < count)
			{
				UIRoot uiroot = UIRoot.list[i];
				if (uiroot != null)
				{
					uiroot.BroadcastMessage(funcName, param, SendMessageOptions.DontRequireReceiver);
				}
				i++;
			}
		}
	}

	// Token: 0x04000B8D RID: 2957
	public static List<UIRoot> list = new List<UIRoot>();

	// Token: 0x04000B8E RID: 2958
	public UIRoot.Scaling scalingStyle;

	// Token: 0x04000B8F RID: 2959
	public int manualHeight = 720;

	// Token: 0x04000B90 RID: 2960
	public int minimumHeight = 320;

	// Token: 0x04000B91 RID: 2961
	public int maximumHeight = 1536;

	// Token: 0x04000B92 RID: 2962
	public bool adjustByDPI;

	// Token: 0x04000B93 RID: 2963
	public bool shrinkPortraitUI;

	// Token: 0x04000B94 RID: 2964
	private Transform mTrans;

	// Token: 0x02000185 RID: 389
	public enum Scaling
	{
		// Token: 0x04000B96 RID: 2966
		PixelPerfect,
		// Token: 0x04000B97 RID: 2967
		FixedSize,
		// Token: 0x04000B98 RID: 2968
		FixedSizeOnMobiles
	}
}
