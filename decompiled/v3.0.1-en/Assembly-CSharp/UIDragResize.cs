using System;
using UnityEngine;

// Token: 0x02000105 RID: 261
[AddComponentMenu("NGUI/Interaction/Drag-Resize Widget")]
public class UIDragResize : MonoBehaviour
{
	// Token: 0x06000922 RID: 2338 RVA: 0x000531A8 File Offset: 0x000513A8
	private void OnDragStart()
	{
		if (this.target != null)
		{
			Vector3[] worldCorners = this.target.worldCorners;
			this.mPlane = new Plane(worldCorners[0], worldCorners[1], worldCorners[3]);
			Ray currentRay = UICamera.currentRay;
			float distance;
			if (this.mPlane.Raycast(currentRay, out distance))
			{
				this.mRayPos = currentRay.GetPoint(distance);
				this.mLocalPos = this.target.cachedTransform.localPosition;
				this.mWidth = this.target.width;
				this.mHeight = this.target.height;
				this.mDragging = true;
			}
		}
	}

	// Token: 0x06000923 RID: 2339 RVA: 0x00053268 File Offset: 0x00051468
	private void OnDrag(Vector2 delta)
	{
		if (this.mDragging && this.target != null)
		{
			Ray currentRay = UICamera.currentRay;
			float distance;
			if (this.mPlane.Raycast(currentRay, out distance))
			{
				Transform cachedTransform = this.target.cachedTransform;
				cachedTransform.localPosition = this.mLocalPos;
				this.target.width = this.mWidth;
				this.target.height = this.mHeight;
				Vector3 b = currentRay.GetPoint(distance) - this.mRayPos;
				cachedTransform.position += b;
				Vector3 vector = Quaternion.Inverse(cachedTransform.localRotation) * (cachedTransform.localPosition - this.mLocalPos);
				cachedTransform.localPosition = this.mLocalPos;
				NGUIMath.ResizeWidget(this.target, this.pivot, vector.x, vector.y, this.minWidth, this.minHeight, this.maxWidth, this.maxHeight);
			}
		}
	}

	// Token: 0x06000924 RID: 2340 RVA: 0x00053370 File Offset: 0x00051570
	private void OnDragEnd()
	{
		this.mDragging = false;
	}

	// Token: 0x04000725 RID: 1829
	public UIWidget target;

	// Token: 0x04000726 RID: 1830
	public UIWidget.Pivot pivot = UIWidget.Pivot.BottomRight;

	// Token: 0x04000727 RID: 1831
	public int minWidth = 100;

	// Token: 0x04000728 RID: 1832
	public int minHeight = 100;

	// Token: 0x04000729 RID: 1833
	public int maxWidth = 100000;

	// Token: 0x0400072A RID: 1834
	public int maxHeight = 100000;

	// Token: 0x0400072B RID: 1835
	private Plane mPlane;

	// Token: 0x0400072C RID: 1836
	private Vector3 mRayPos;

	// Token: 0x0400072D RID: 1837
	private Vector3 mLocalPos;

	// Token: 0x0400072E RID: 1838
	private int mWidth;

	// Token: 0x0400072F RID: 1839
	private int mHeight;

	// Token: 0x04000730 RID: 1840
	private bool mDragging;
}
