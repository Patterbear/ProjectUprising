using System;
using UnityEngine;

// Token: 0x020002A2 RID: 674
public class WorldCameraBehavior : BaseCameraBehavior
{
	// Token: 0x060015F0 RID: 5616 RVA: 0x0009F710 File Offset: 0x0009D910
	public WorldCameraBehavior(WorldCameraParams newParams)
	{
		this._params = newParams;
		this._isLocalZoneInformationAvailable = this._params.IsLocalZoneInformationAvailable(out this._zoneLocalTo);
		this.SetTransform();
	}

	// Token: 0x060015F1 RID: 5617 RVA: 0x0009F760 File Offset: 0x0009D960
	public override bool IsEqualTo(BaseCameraBehavior rhs)
	{
		WorldCameraBehavior worldCameraBehavior = rhs as WorldCameraBehavior;
		return this == worldCameraBehavior || (this != null && worldCameraBehavior != null && this._params == worldCameraBehavior._params);
	}

	// Token: 0x060015F2 RID: 5618 RVA: 0x0009F79C File Offset: 0x0009D99C
	public override void GetLookAt(ref Vector3 lookAt)
	{
		lookAt = this._cameraPosition + this.GetDistFromLookAt() * GameUtils.GetForwardVector(Matrix4x4.TRS(Vector3.zero, this._cameraRotation, Vector3.one));
	}

	// Token: 0x060015F3 RID: 5619 RVA: 0x0009F7E0 File Offset: 0x0009D9E0
	public override float GetDistFromLookAt()
	{
		return 1f;
	}

	// Token: 0x060015F4 RID: 5620 RVA: 0x0009F7E8 File Offset: 0x0009D9E8
	public override void GetPosition(ref Vector3 position)
	{
		position = this._cameraPosition;
	}

	// Token: 0x060015F5 RID: 5621 RVA: 0x0009F7F8 File Offset: 0x0009D9F8
	public override void GetRotation(ref Quaternion rotation)
	{
		rotation = this._cameraRotation;
	}

	// Token: 0x060015F6 RID: 5622 RVA: 0x0009F808 File Offset: 0x0009DA08
	public override float GetFieldOfView()
	{
		return this._params.fieldOfView.GetFieldOfView();
	}

	// Token: 0x060015F7 RID: 5623 RVA: 0x0009F81C File Offset: 0x0009DA1C
	public override void Update(PlayerCameraComponent playerCamera)
	{
		this.SetTransform();
	}

	// Token: 0x060015F8 RID: 5624 RVA: 0x0009F824 File Offset: 0x0009DA24
	private void SetTransform()
	{
		if (this._isLocalZoneInformationAvailable)
		{
			this._params.CalculateWorldPositionAndRotation(ref this._cameraPosition, ref this._cameraRotation, this._zoneLocalTo);
		}
		else
		{
			this._cameraPosition = Vector3.zero;
			this._cameraRotation = Quaternion.identity;
			DebugSystem.LogError("WorldCameraBehavior.SetTransform() : _isLocalZoneInformationAvailable == false, for: " + this._params.internalName);
		}
	}

	// Token: 0x04001239 RID: 4665
	private WorldCameraParams _params;

	// Token: 0x0400123A RID: 4666
	private Vector3 _cameraPosition = Vector3.zero;

	// Token: 0x0400123B RID: 4667
	private Quaternion _cameraRotation = Quaternion.identity;

	// Token: 0x0400123C RID: 4668
	private ZoneDescriptor _zoneLocalTo;

	// Token: 0x0400123D RID: 4669
	private bool _isLocalZoneInformationAvailable;
}
