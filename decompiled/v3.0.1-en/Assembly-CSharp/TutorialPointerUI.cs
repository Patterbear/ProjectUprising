using System;
using UnityEngine;

// Token: 0x02000AD6 RID: 2774
public class TutorialPointerUI : MonoBehaviour
{
	// Token: 0x060054CF RID: 21711 RVA: 0x001B5BA8 File Offset: 0x001B3DA8
	public void SetTarget(GameObject target, float distanceFromTarget)
	{
		this._target = target;
		this._previousPosition = target.transform.position;
		this._distanceFromTarget = distanceFromTarget;
		this.UpdatePosition();
	}

	// Token: 0x060054D0 RID: 21712 RVA: 0x001B5BD0 File Offset: 0x001B3DD0
	private void Update()
	{
		if (this._target != null && (this._target.transform.position - this._previousPosition).sqrMagnitude > 0.1f)
		{
			this.UpdatePosition();
			this._previousPosition = this._target.transform.position;
		}
	}

	// Token: 0x060054D1 RID: 21713 RVA: 0x001B5C38 File Offset: 0x001B3E38
	private void UpdatePosition()
	{
		Vector3 center = NGUIMath.CalculateAbsoluteWidgetBounds(this._target.transform).center;
		float num = Vector2.Angle(Vector2.right, center);
		float z = num * ((center.y < 0f) ? -1f : 1f);
		bool flag = 45f < num && num < 135f;
		this.upDownPointer.SetActive(flag);
		this.leftRightPointer.SetActive(!flag);
		if (num >= 135f)
		{
			base.transform.localScale = new Vector3(base.transform.localScale.x, -base.transform.localScale.y, base.transform.localScale.z);
		}
		Vector3 localEulerAngles = base.transform.localEulerAngles;
		localEulerAngles.z = z;
		base.transform.localEulerAngles = localEulerAngles;
		Vector2 vector = (center.magnitude - this._distanceFromTarget) * center.normalized;
		base.transform.position = new Vector3(vector.x, vector.y, base.transform.localPosition.z);
	}

	// Token: 0x040059FE RID: 23038
	public GameObject upDownPointer;

	// Token: 0x040059FF RID: 23039
	public GameObject leftRightPointer;

	// Token: 0x04005A00 RID: 23040
	private GameObject _target;

	// Token: 0x04005A01 RID: 23041
	private Vector3 _previousPosition;

	// Token: 0x04005A02 RID: 23042
	private float _distanceFromTarget;
}
