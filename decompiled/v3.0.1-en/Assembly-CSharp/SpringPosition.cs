using System;
using UnityEngine;

// Token: 0x02000159 RID: 345
[AddComponentMenu("NGUI/Tween/Spring Position")]
public class SpringPosition : MonoBehaviour
{
	// Token: 0x06000C76 RID: 3190 RVA: 0x0006D990 File Offset: 0x0006BB90
	private void Start()
	{
		this.mTrans = base.transform;
		if (this.updateScrollView)
		{
			this.mSv = NGUITools.FindInParents<UIScrollView>(base.gameObject);
		}
	}

	// Token: 0x06000C77 RID: 3191 RVA: 0x0006D9C8 File Offset: 0x0006BBC8
	private void Update()
	{
		float deltaTime = (!this.ignoreTimeScale) ? Time.deltaTime : RealTime.deltaTime;
		if (this.worldSpace)
		{
			if (this.mThreshold == 0f)
			{
				this.mThreshold = (this.target - this.mTrans.position).sqrMagnitude * 0.001f;
			}
			this.mTrans.position = NGUIMath.SpringLerp(this.mTrans.position, this.target, this.strength, deltaTime);
			if (this.mThreshold >= (this.target - this.mTrans.position).sqrMagnitude)
			{
				this.mTrans.position = this.target;
				this.NotifyListeners();
				base.enabled = false;
			}
		}
		else
		{
			if (this.mThreshold == 0f)
			{
				this.mThreshold = (this.target - this.mTrans.localPosition).sqrMagnitude * 1E-05f;
			}
			this.mTrans.localPosition = NGUIMath.SpringLerp(this.mTrans.localPosition, this.target, this.strength, deltaTime);
			if (this.mThreshold >= (this.target - this.mTrans.localPosition).sqrMagnitude)
			{
				this.mTrans.localPosition = this.target;
				this.NotifyListeners();
				base.enabled = false;
			}
		}
		if (this.mSv != null)
		{
			this.mSv.UpdateScrollbars(true);
		}
	}

	// Token: 0x06000C78 RID: 3192 RVA: 0x0006DB70 File Offset: 0x0006BD70
	private void NotifyListeners()
	{
		SpringPosition.current = this;
		if (this.onFinished != null)
		{
			this.onFinished();
		}
		if (this.eventReceiver != null && !string.IsNullOrEmpty(this.callWhenFinished))
		{
			this.eventReceiver.SendMessage(this.callWhenFinished, this, SendMessageOptions.DontRequireReceiver);
		}
		SpringPosition.current = null;
	}

	// Token: 0x06000C79 RID: 3193 RVA: 0x0006DBD4 File Offset: 0x0006BDD4
	public static SpringPosition Begin(GameObject go, Vector3 pos, float strength)
	{
		SpringPosition springPosition = go.GetComponent<SpringPosition>();
		if (springPosition == null)
		{
			springPosition = go.AddComponent<SpringPosition>();
		}
		springPosition.target = pos;
		springPosition.strength = strength;
		springPosition.onFinished = null;
		if (!springPosition.enabled)
		{
			springPosition.mThreshold = 0f;
			springPosition.enabled = true;
		}
		return springPosition;
	}

	// Token: 0x040009E2 RID: 2530
	public static SpringPosition current;

	// Token: 0x040009E3 RID: 2531
	public Vector3 target = Vector3.zero;

	// Token: 0x040009E4 RID: 2532
	public float strength = 10f;

	// Token: 0x040009E5 RID: 2533
	public bool worldSpace;

	// Token: 0x040009E6 RID: 2534
	public bool ignoreTimeScale;

	// Token: 0x040009E7 RID: 2535
	public bool updateScrollView;

	// Token: 0x040009E8 RID: 2536
	public SpringPosition.OnFinished onFinished;

	// Token: 0x040009E9 RID: 2537
	[HideInInspector]
	[SerializeField]
	private GameObject eventReceiver;

	// Token: 0x040009EA RID: 2538
	[SerializeField]
	[HideInInspector]
	public string callWhenFinished;

	// Token: 0x040009EB RID: 2539
	private Transform mTrans;

	// Token: 0x040009EC RID: 2540
	private float mThreshold;

	// Token: 0x040009ED RID: 2541
	private UIScrollView mSv;

	// Token: 0x02000B46 RID: 2886
	// (Invoke) Token: 0x06005854 RID: 22612
	public delegate void OnFinished();
}
