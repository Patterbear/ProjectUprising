using System;
using UnityEngine;

// Token: 0x020000FC RID: 252
[AddComponentMenu("NGUI/Interaction/Center Scroll View on Child")]
public class UICenterOnChild : MonoBehaviour
{
	// Token: 0x170000DC RID: 220
	// (get) Token: 0x060008F6 RID: 2294 RVA: 0x00051B50 File Offset: 0x0004FD50
	public GameObject centeredObject
	{
		get
		{
			return this.mCenteredObject;
		}
	}

	// Token: 0x060008F7 RID: 2295 RVA: 0x00051B58 File Offset: 0x0004FD58
	private void OnEnable()
	{
		this.Recenter();
		if (this.mScrollView)
		{
			if (this.mScrollView.centerOnChild != null)
			{
				Debug.LogWarning(this.mScrollView.name + " already has a centerOnChild.");
				return;
			}
			this.mScrollView.centerOnChild = this;
		}
	}

	// Token: 0x060008F8 RID: 2296 RVA: 0x00051BB8 File Offset: 0x0004FDB8
	private void OnDisable()
	{
		if (this.mScrollView && this.mScrollView.centerOnChild == this)
		{
			this.mScrollView.centerOnChild = null;
		}
	}

	// Token: 0x060008F9 RID: 2297 RVA: 0x00051BF8 File Offset: 0x0004FDF8
	private void OnDragFinished()
	{
		if (base.enabled)
		{
			this.Recenter();
		}
	}

	// Token: 0x060008FA RID: 2298 RVA: 0x00051C0C File Offset: 0x0004FE0C
	private void OnValidate()
	{
		this.nextPageThreshold = Mathf.Abs(this.nextPageThreshold);
	}

	// Token: 0x060008FB RID: 2299 RVA: 0x00051C20 File Offset: 0x0004FE20
	[ContextMenu("Execute")]
	public void Recenter()
	{
		if (this.mScrollView == null)
		{
			this.mScrollView = NGUITools.FindInParents<UIScrollView>(base.gameObject);
			if (this.mScrollView == null)
			{
				Debug.LogWarning(string.Concat(new object[]
				{
					base.GetType(),
					" requires ",
					typeof(UIScrollView),
					" on a parent object in order to work"
				}), this);
				base.enabled = false;
				return;
			}
			if (this.mScrollView.horizontalScrollBar != null)
			{
				this.mScrollView.horizontalScrollBar.onDragFinished = new UIProgressBar.OnDragFinished(this.OnDragFinished);
			}
			if (this.mScrollView.verticalScrollBar != null)
			{
				this.mScrollView.verticalScrollBar.onDragFinished = new UIProgressBar.OnDragFinished(this.OnDragFinished);
			}
		}
		if (this.mScrollView.panel == null)
		{
			return;
		}
		Transform transform = base.transform;
		if (transform.childCount == 0)
		{
			return;
		}
		Vector3[] worldCorners = this.mScrollView.panel.worldCorners;
		Vector3 vector = (worldCorners[2] + worldCorners[0]) * 0.5f;
		Vector3 vector2 = this.mScrollView.currentMomentum * this.mScrollView.momentumAmount;
		Vector3 a = NGUIMath.SpringDampen(ref vector2, 9f, 2f);
		Vector3 b = vector - a * 0.01f;
		float num = float.MaxValue;
		Transform target = null;
		int num2 = 0;
		int i = 0;
		int childCount = transform.childCount;
		while (i < childCount)
		{
			Transform child = transform.GetChild(i);
			if (child.gameObject.activeInHierarchy)
			{
				float num3 = Vector3.SqrMagnitude(child.position - b);
				if (num3 < num)
				{
					num = num3;
					target = child;
					num2 = i;
				}
			}
			i++;
		}
		if (this.nextPageThreshold > 0f && UICamera.currentTouch != null && this.mCenteredObject != null && this.mCenteredObject.transform == transform.GetChild(num2))
		{
			Vector2 totalDelta = UICamera.currentTouch.totalDelta;
			UIScrollView.Movement movement = this.mScrollView.movement;
			float num4;
			if (movement != UIScrollView.Movement.Horizontal)
			{
				if (movement != UIScrollView.Movement.Vertical)
				{
					num4 = totalDelta.magnitude;
				}
				else
				{
					num4 = totalDelta.y;
				}
			}
			else
			{
				num4 = totalDelta.x;
			}
			if (num4 > this.nextPageThreshold)
			{
				if (num2 > 0)
				{
					target = transform.GetChild(num2 - 1);
				}
			}
			else if (num4 < -this.nextPageThreshold && num2 < transform.childCount - 1)
			{
				target = transform.GetChild(num2 + 1);
			}
		}
		this.CenterOn(target, vector);
	}

	// Token: 0x060008FC RID: 2300 RVA: 0x00051F20 File Offset: 0x00050120
	private void CenterOn(Transform target, Vector3 panelCenter)
	{
		if (target != null && this.mScrollView != null && this.mScrollView.panel != null)
		{
			Transform cachedTransform = this.mScrollView.panel.cachedTransform;
			this.mCenteredObject = target.gameObject;
			Vector3 a = cachedTransform.InverseTransformPoint(target.position);
			Vector3 b = cachedTransform.InverseTransformPoint(panelCenter);
			Vector3 b2 = a - b;
			if (!this.mScrollView.canMoveHorizontally)
			{
				b2.x = 0f;
			}
			if (!this.mScrollView.canMoveVertically)
			{
				b2.y = 0f;
			}
			b2.z = 0f;
			SpringPanel.Begin(this.mScrollView.panel.cachedGameObject, cachedTransform.localPosition - b2, this.springStrength).onFinished = this.onFinished;
		}
		else
		{
			this.mCenteredObject = null;
		}
		if (this.onCenter != null)
		{
			this.onCenter(this.mCenteredObject);
		}
	}

	// Token: 0x060008FD RID: 2301 RVA: 0x00052038 File Offset: 0x00050238
	public void CenterOn(Transform target)
	{
		if (this.mScrollView != null && this.mScrollView.panel != null)
		{
			Vector3[] worldCorners = this.mScrollView.panel.worldCorners;
			Vector3 panelCenter = (worldCorners[2] + worldCorners[0]) * 0.5f;
			this.CenterOn(target, panelCenter);
		}
	}

	// Token: 0x040006F1 RID: 1777
	public float springStrength = 8f;

	// Token: 0x040006F2 RID: 1778
	public float nextPageThreshold;

	// Token: 0x040006F3 RID: 1779
	public SpringPanel.OnFinished onFinished;

	// Token: 0x040006F4 RID: 1780
	public UICenterOnChild.OnCenterCallback onCenter;

	// Token: 0x040006F5 RID: 1781
	private UIScrollView mScrollView;

	// Token: 0x040006F6 RID: 1782
	private GameObject mCenteredObject;

	// Token: 0x02000B33 RID: 2867
	// (Invoke) Token: 0x06005808 RID: 22536
	public delegate void OnCenterCallback(GameObject centeredObject);
}
