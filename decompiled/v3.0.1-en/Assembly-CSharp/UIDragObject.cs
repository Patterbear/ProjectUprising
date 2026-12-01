using System;
using UnityEngine;

// Token: 0x02000103 RID: 259
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Drag Object")]
public class UIDragObject : MonoBehaviour
{
	// Token: 0x170000DD RID: 221
	// (get) Token: 0x06000914 RID: 2324 RVA: 0x000529AC File Offset: 0x00050BAC
	// (set) Token: 0x06000915 RID: 2325 RVA: 0x000529B4 File Offset: 0x00050BB4
	public Vector3 dragMovement
	{
		get
		{
			return this.scale;
		}
		set
		{
			this.scale = value;
		}
	}

	// Token: 0x06000916 RID: 2326 RVA: 0x000529C0 File Offset: 0x00050BC0
	private void OnEnable()
	{
		if (this.scrollWheelFactor != 0f)
		{
			this.scrollMomentum = this.scale * this.scrollWheelFactor;
			this.scrollWheelFactor = 0f;
		}
		if (this.contentRect == null && this.target != null && Application.isPlaying)
		{
			UIWidget component = this.target.GetComponent<UIWidget>();
			if (component != null)
			{
				this.contentRect = component;
			}
		}
	}

	// Token: 0x06000917 RID: 2327 RVA: 0x00052A4C File Offset: 0x00050C4C
	private void OnDisable()
	{
		this.mStarted = false;
	}

	// Token: 0x06000918 RID: 2328 RVA: 0x00052A58 File Offset: 0x00050C58
	private void FindPanel()
	{
		this.mPanel = ((!(this.target != null)) ? null : UIPanel.Find(this.target.transform.parent));
		if (this.mPanel == null)
		{
			this.restrictWithinPanel = false;
		}
	}

	// Token: 0x06000919 RID: 2329 RVA: 0x00052AB0 File Offset: 0x00050CB0
	private void UpdateBounds()
	{
		if (this.contentRect)
		{
			Transform cachedTransform = this.mPanel.cachedTransform;
			Matrix4x4 worldToLocalMatrix = cachedTransform.worldToLocalMatrix;
			Vector3[] worldCorners = this.contentRect.worldCorners;
			for (int i = 0; i < 4; i++)
			{
				worldCorners[i] = worldToLocalMatrix.MultiplyPoint3x4(worldCorners[i]);
			}
			this.mBounds = new Bounds(worldCorners[0], Vector3.zero);
			for (int j = 1; j < 4; j++)
			{
				this.mBounds.Encapsulate(worldCorners[j]);
			}
		}
		else
		{
			this.mBounds = NGUIMath.CalculateRelativeWidgetBounds(this.mPanel.cachedTransform, this.target);
		}
	}

	// Token: 0x0600091A RID: 2330 RVA: 0x00052B88 File Offset: 0x00050D88
	private void OnPress(bool pressed)
	{
		if (base.enabled && NGUITools.GetActive(base.gameObject) && this.target != null)
		{
			if (pressed)
			{
				if (!this.mPressed)
				{
					this.mTouchID = UICamera.currentTouchID;
					this.mPressed = true;
					this.mStarted = false;
					this.CancelMovement();
					if (this.restrictWithinPanel && this.mPanel == null)
					{
						this.FindPanel();
					}
					if (this.restrictWithinPanel)
					{
						this.UpdateBounds();
					}
					this.CancelSpring();
					Transform transform = UICamera.currentCamera.transform;
					this.mPlane = new Plane(((!(this.mPanel != null)) ? transform.rotation : this.mPanel.cachedTransform.rotation) * Vector3.back, UICamera.lastWorldPosition);
				}
			}
			else if (this.mPressed && this.mTouchID == UICamera.currentTouchID)
			{
				this.mPressed = false;
				if (this.restrictWithinPanel && this.dragEffect == UIDragObject.DragEffect.MomentumAndSpring && this.mPanel.ConstrainTargetToBounds(this.target, ref this.mBounds, false))
				{
					this.CancelMovement();
				}
			}
		}
	}

	// Token: 0x0600091B RID: 2331 RVA: 0x00052CDC File Offset: 0x00050EDC
	private void OnDrag(Vector2 delta)
	{
		if (this.mPressed && this.mTouchID == UICamera.currentTouchID && base.enabled && NGUITools.GetActive(base.gameObject) && this.target != null)
		{
			UICamera.currentTouch.clickNotification = UICamera.ClickNotification.BasedOnDelta;
			Ray ray = UICamera.currentCamera.ScreenPointToRay(UICamera.currentTouch.pos);
			float distance = 0f;
			if (this.mPlane.Raycast(ray, out distance))
			{
				Vector3 point = ray.GetPoint(distance);
				Vector3 vector = point - this.mLastPos;
				this.mLastPos = point;
				if (!this.mStarted)
				{
					this.mStarted = true;
					vector = Vector3.zero;
				}
				if (vector.x != 0f || vector.y != 0f)
				{
					vector = this.target.InverseTransformDirection(vector);
					vector.Scale(this.scale);
					vector = this.target.TransformDirection(vector);
				}
				if (this.dragEffect != UIDragObject.DragEffect.None)
				{
					this.mMomentum = Vector3.Lerp(this.mMomentum, this.mMomentum + vector * (0.01f * this.momentumAmount), 0.67f);
				}
				Vector3 localPosition = this.target.localPosition;
				this.Move(vector);
				if (this.restrictWithinPanel)
				{
					this.mBounds.center = this.mBounds.center + (this.target.localPosition - localPosition);
					if (this.dragEffect != UIDragObject.DragEffect.MomentumAndSpring && this.mPanel.ConstrainTargetToBounds(this.target, ref this.mBounds, true))
					{
						this.CancelMovement();
					}
				}
			}
		}
	}

	// Token: 0x0600091C RID: 2332 RVA: 0x00052EA8 File Offset: 0x000510A8
	private void Move(Vector3 worldDelta)
	{
		if (this.mPanel != null)
		{
			this.mTargetPos += worldDelta;
			this.target.position = this.mTargetPos;
			Vector3 localPosition = this.target.localPosition;
			localPosition.x = Mathf.Round(localPosition.x);
			localPosition.y = Mathf.Round(localPosition.y);
			this.target.localPosition = localPosition;
			UIScrollView component = this.mPanel.GetComponent<UIScrollView>();
			if (component != null)
			{
				component.UpdateScrollbars(true);
			}
		}
		else
		{
			this.target.position += worldDelta;
		}
	}

	// Token: 0x0600091D RID: 2333 RVA: 0x00052F64 File Offset: 0x00051164
	private void LateUpdate()
	{
		if (this.target == null)
		{
			return;
		}
		float deltaTime = RealTime.deltaTime;
		this.mMomentum -= this.mScroll;
		this.mScroll = NGUIMath.SpringLerp(this.mScroll, Vector3.zero, 20f, deltaTime);
		if (!this.mPressed)
		{
			if (this.mMomentum.magnitude < 0.0001f)
			{
				return;
			}
			if (this.mPanel == null)
			{
				this.FindPanel();
			}
			this.Move(NGUIMath.SpringDampen(ref this.mMomentum, 9f, deltaTime));
			if (this.restrictWithinPanel && this.mPanel != null)
			{
				this.UpdateBounds();
				if (this.mPanel.ConstrainTargetToBounds(this.target, ref this.mBounds, this.dragEffect == UIDragObject.DragEffect.None))
				{
					this.CancelMovement();
				}
				else
				{
					this.CancelSpring();
				}
			}
		}
		else
		{
			this.mTargetPos = ((!(this.target != null)) ? Vector3.zero : this.target.position);
		}
		NGUIMath.SpringDampen(ref this.mMomentum, 9f, deltaTime);
	}

	// Token: 0x0600091E RID: 2334 RVA: 0x000530A8 File Offset: 0x000512A8
	public void CancelMovement()
	{
		this.mTargetPos = ((!(this.target != null)) ? Vector3.zero : this.target.position);
		this.mMomentum = Vector3.zero;
		this.mScroll = Vector3.zero;
	}

	// Token: 0x0600091F RID: 2335 RVA: 0x000530F8 File Offset: 0x000512F8
	public void CancelSpring()
	{
		SpringPosition component = this.target.GetComponent<SpringPosition>();
		if (component != null)
		{
			component.enabled = false;
		}
	}

	// Token: 0x06000920 RID: 2336 RVA: 0x00053124 File Offset: 0x00051324
	private void OnScroll(float delta)
	{
		if (base.enabled && NGUITools.GetActive(base.gameObject))
		{
			this.mScroll -= this.scrollMomentum * (delta * 0.05f);
		}
	}

	// Token: 0x0400070F RID: 1807
	public Transform target;

	// Token: 0x04000710 RID: 1808
	public Vector3 scrollMomentum = Vector3.zero;

	// Token: 0x04000711 RID: 1809
	public bool restrictWithinPanel;

	// Token: 0x04000712 RID: 1810
	public UIRect contentRect;

	// Token: 0x04000713 RID: 1811
	public UIDragObject.DragEffect dragEffect = UIDragObject.DragEffect.MomentumAndSpring;

	// Token: 0x04000714 RID: 1812
	public float momentumAmount = 35f;

	// Token: 0x04000715 RID: 1813
	[SerializeField]
	protected Vector3 scale = new Vector3(1f, 1f, 0f);

	// Token: 0x04000716 RID: 1814
	[HideInInspector]
	[SerializeField]
	private float scrollWheelFactor;

	// Token: 0x04000717 RID: 1815
	private Plane mPlane;

	// Token: 0x04000718 RID: 1816
	private Vector3 mTargetPos;

	// Token: 0x04000719 RID: 1817
	private Vector3 mLastPos;

	// Token: 0x0400071A RID: 1818
	private UIPanel mPanel;

	// Token: 0x0400071B RID: 1819
	private Vector3 mMomentum = Vector3.zero;

	// Token: 0x0400071C RID: 1820
	private Vector3 mScroll = Vector3.zero;

	// Token: 0x0400071D RID: 1821
	private Bounds mBounds;

	// Token: 0x0400071E RID: 1822
	private int mTouchID;

	// Token: 0x0400071F RID: 1823
	private bool mStarted;

	// Token: 0x04000720 RID: 1824
	private bool mPressed;

	// Token: 0x02000104 RID: 260
	public enum DragEffect
	{
		// Token: 0x04000722 RID: 1826
		None,
		// Token: 0x04000723 RID: 1827
		Momentum,
		// Token: 0x04000724 RID: 1828
		MomentumAndSpring
	}
}
