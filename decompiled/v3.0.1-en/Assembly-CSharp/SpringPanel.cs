using System;
using UnityEngine;

// Token: 0x02000146 RID: 326
[RequireComponent(typeof(UIPanel))]
[AddComponentMenu("NGUI/Internal/Spring Panel")]
public class SpringPanel : MonoBehaviour
{
	// Token: 0x06000B9C RID: 2972 RVA: 0x000667C8 File Offset: 0x000649C8
	private void Start()
	{
		this.mPanel = base.GetComponent<UIPanel>();
		this.mDrag = base.GetComponent<UIScrollView>();
		this.mTrans = base.transform;
	}

	// Token: 0x06000B9D RID: 2973 RVA: 0x000667FC File Offset: 0x000649FC
	private void Update()
	{
		this.AdvanceTowardsPosition();
	}

	// Token: 0x06000B9E RID: 2974 RVA: 0x00066804 File Offset: 0x00064A04
	protected virtual void AdvanceTowardsPosition()
	{
		float deltaTime = RealTime.deltaTime;
		bool flag = false;
		Vector3 localPosition = this.mTrans.localPosition;
		Vector3 vector = NGUIMath.SpringLerp(this.mTrans.localPosition, this.target, this.strength, deltaTime);
		if ((vector - this.target).sqrMagnitude < 0.01f)
		{
			vector = this.target;
			base.enabled = false;
			flag = true;
		}
		this.mTrans.localPosition = vector;
		Vector3 vector2 = vector - localPosition;
		Vector2 clipOffset = this.mPanel.clipOffset;
		clipOffset.x -= vector2.x;
		clipOffset.y -= vector2.y;
		this.mPanel.clipOffset = clipOffset;
		if (this.mDrag != null)
		{
			this.mDrag.UpdateScrollbars(false);
		}
		if (flag && this.onFinished != null)
		{
			SpringPanel.current = this;
			this.onFinished();
			SpringPanel.current = null;
		}
	}

	// Token: 0x06000B9F RID: 2975 RVA: 0x00066910 File Offset: 0x00064B10
	public static SpringPanel Begin(GameObject go, Vector3 pos, float strength)
	{
		SpringPanel springPanel = go.GetComponent<SpringPanel>();
		if (springPanel == null)
		{
			springPanel = go.AddComponent<SpringPanel>();
		}
		springPanel.target = pos;
		springPanel.strength = strength;
		springPanel.onFinished = null;
		springPanel.enabled = true;
		return springPanel;
	}

	// Token: 0x0400092E RID: 2350
	public static SpringPanel current;

	// Token: 0x0400092F RID: 2351
	public Vector3 target = Vector3.zero;

	// Token: 0x04000930 RID: 2352
	public float strength = 10f;

	// Token: 0x04000931 RID: 2353
	public SpringPanel.OnFinished onFinished;

	// Token: 0x04000932 RID: 2354
	private UIPanel mPanel;

	// Token: 0x04000933 RID: 2355
	private Transform mTrans;

	// Token: 0x04000934 RID: 2356
	private UIScrollView mDrag;

	// Token: 0x02000B3C RID: 2876
	// (Invoke) Token: 0x0600582C RID: 22572
	public delegate void OnFinished();
}
