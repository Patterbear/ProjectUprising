using System;
using UnityEngine;

// Token: 0x02000299 RID: 665
public class AttachedCameraBehavior : BaseCameraBehavior
{
	// Token: 0x060015A8 RID: 5544 RVA: 0x0009E6E8 File Offset: 0x0009C8E8
	public AttachedCameraBehavior(GameObject from, GameObject to, float fieldOfView)
	{
		this._from = from;
		this._to = to;
		this._transform.fieldOfView = fieldOfView;
		this.SetTransform();
	}

	// Token: 0x060015A9 RID: 5545 RVA: 0x0009E71C File Offset: 0x0009C91C
	public override bool IsEqualTo(BaseCameraBehavior rhs)
	{
		AttachedCameraBehavior attachedCameraBehavior = rhs as AttachedCameraBehavior;
		return this == attachedCameraBehavior || (this != null && attachedCameraBehavior != null && this._from == attachedCameraBehavior._from && this._to == attachedCameraBehavior._to);
	}

	// Token: 0x060015AA RID: 5546 RVA: 0x0009E774 File Offset: 0x0009C974
	public override void GetLookAt(ref Vector3 lookAt)
	{
		lookAt = this._transform.position + this.GetDistFromLookAt() * GameUtils.GetForwardVector(Matrix4x4.TRS(Vector3.zero, this._transform.rotation, Vector3.one));
	}

	// Token: 0x060015AB RID: 5547 RVA: 0x0009E7C4 File Offset: 0x0009C9C4
	public override float GetDistFromLookAt()
	{
		return 1f;
	}

	// Token: 0x060015AC RID: 5548 RVA: 0x0009E7CC File Offset: 0x0009C9CC
	public override void GetPosition(ref Vector3 position)
	{
		position = this._transform.position;
	}

	// Token: 0x060015AD RID: 5549 RVA: 0x0009E7E0 File Offset: 0x0009C9E0
	public override void GetRotation(ref Quaternion rotation)
	{
		rotation = this._transform.rotation;
	}

	// Token: 0x060015AE RID: 5550 RVA: 0x0009E7F4 File Offset: 0x0009C9F4
	public override float GetFieldOfView()
	{
		return this._transform.fieldOfView;
	}

	// Token: 0x060015AF RID: 5551 RVA: 0x0009E804 File Offset: 0x0009CA04
	public override void Update(PlayerCameraComponent playerCamera)
	{
		this.SetTransform();
	}

	// Token: 0x060015B0 RID: 5552 RVA: 0x0009E80C File Offset: 0x0009CA0C
	private void SetTransform()
	{
		this._transform.position = Vector3.zero;
		this._transform.rotation = Quaternion.identity;
		if (null == this._from)
		{
			return;
		}
		this._transform.position = this._from.transform.position;
		if (null == this._to)
		{
			this._transform.rotation = this._from.transform.rotation;
		}
		else
		{
			this._transform.rotation = Quaternion.LookRotation(Vector3.Normalize(this._to.transform.position - this._from.transform.position));
		}
	}

	// Token: 0x04001208 RID: 4616
	private GameObject _from;

	// Token: 0x04001209 RID: 4617
	private GameObject _to;

	// Token: 0x0400120A RID: 4618
	private Cinematic.PosQuatFOV _transform = Cinematic.PosQuatFOV.identity;
}
