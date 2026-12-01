using System;
using UnityEngine;

// Token: 0x020002A3 RID: 675
[Serializable]
public class WorldCameraParams : CameraParams
{
	// Token: 0x060015FA RID: 5626 RVA: 0x0009F8E4 File Offset: 0x0009DAE4
	public override int GetId()
	{
		return this.uid;
	}

	// Token: 0x060015FB RID: 5627 RVA: 0x0009F8EC File Offset: 0x0009DAEC
	public override void SetId(int id)
	{
		if (this.uid != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.uid = id;
	}

	// Token: 0x060015FC RID: 5628 RVA: 0x0009F908 File Offset: 0x0009DB08
	public override string GetName()
	{
		return this.internalName;
	}

	// Token: 0x060015FD RID: 5629 RVA: 0x0009F910 File Offset: 0x0009DB10
	public override void SetName(string newName)
	{
		if (this.internalName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.internalName = newName;
	}

	// Token: 0x060015FE RID: 5630 RVA: 0x0009F930 File Offset: 0x0009DB30
	public void SetZoneLocalTo(ZoneDescriptor newDescriptorLocalTo)
	{
		string a = (!(null != newDescriptorLocalTo)) ? string.Empty : newDescriptorLocalTo.name;
		if (a == this.zoneLocalTo)
		{
			return;
		}
		Vector3 zero = Vector3.zero;
		Quaternion identity = Quaternion.identity;
		this.CalculateWorldPositionAndRotation(ref zero, ref identity, null);
		this.zoneLocalTo = a;
		this.SetLocalPositionFromWorldPosition(zero, newDescriptorLocalTo);
		this.SetLocalRotationFromWorldRotation(identity, newDescriptorLocalTo);
	}

	// Token: 0x060015FF RID: 5631 RVA: 0x0009F99C File Offset: 0x0009DB9C
	public void CalculateWorldPositionAndRotation(ref Vector3 outPosition, ref Quaternion outRotation, ZoneDescriptor zoneLocalTo)
	{
		ZoneDescriptor zoneDescriptor = zoneLocalTo ?? this.GetZoneLocalTo();
		outPosition = this.CalculateWorldPosition(zoneDescriptor);
		outRotation = this.CalculateWorldRotation(zoneDescriptor);
	}

	// Token: 0x06001600 RID: 5632 RVA: 0x0009F9D4 File Offset: 0x0009DBD4
	public Vector3 CalculateWorldPosition(ZoneDescriptor zoneLocalTo)
	{
		ZoneDescriptor zoneDescriptor = zoneLocalTo ?? this.GetZoneLocalTo();
		if (null != zoneDescriptor)
		{
			return zoneDescriptor.transform.TransformPoint(this.localPosition);
		}
		return this.localPosition;
	}

	// Token: 0x06001601 RID: 5633 RVA: 0x0009FA14 File Offset: 0x0009DC14
	public void SetLocalPositionFromWorldPosition(Vector3 worldPosition, ZoneDescriptor zoneLocalTo)
	{
		ZoneDescriptor zoneDescriptor = zoneLocalTo ?? this.GetZoneLocalTo();
		if (null != zoneDescriptor)
		{
			this.localPosition = zoneDescriptor.transform.InverseTransformPoint(worldPosition);
		}
		else
		{
			this.localPosition = worldPosition;
		}
	}

	// Token: 0x06001602 RID: 5634 RVA: 0x0009FA5C File Offset: 0x0009DC5C
	public Quaternion CalculateWorldRotation(ZoneDescriptor zoneLocalTo)
	{
		ZoneDescriptor zoneDescriptor = zoneLocalTo ?? this.GetZoneLocalTo();
		if (null != zoneDescriptor)
		{
			return zoneDescriptor.transform.rotation * this.localRotation;
		}
		return this.localRotation;
	}

	// Token: 0x06001603 RID: 5635 RVA: 0x0009FAA4 File Offset: 0x0009DCA4
	public void SetLocalRotationFromWorldRotation(Quaternion worldRotation, ZoneDescriptor zoneLocalTo)
	{
		ZoneDescriptor zoneDescriptor = zoneLocalTo ?? this.GetZoneLocalTo();
		if (null != zoneDescriptor)
		{
			Matrix4x4 inverse = Matrix4x4.TRS(Vector3.zero, zoneDescriptor.transform.rotation, Vector3.one).inverse;
			Matrix4x4 transformMat = inverse * Matrix4x4.TRS(Vector3.zero, worldRotation, Vector3.one);
			this.localRotation = Quaternion.LookRotation(GameUtils.GetForwardVector(transformMat), GameUtils.GetUpVector(transformMat));
		}
		else
		{
			this.localRotation = worldRotation;
		}
	}

	// Token: 0x06001604 RID: 5636 RVA: 0x0009FB2C File Offset: 0x0009DD2C
	public bool IsLocalZoneInformationAvailable(out ZoneDescriptor outZone)
	{
		if (string.IsNullOrEmpty(this.zoneLocalTo))
		{
			outZone = null;
			return true;
		}
		outZone = this.GetZoneLocalTo();
		return null != outZone;
	}

	// Token: 0x06001605 RID: 5637 RVA: 0x0009FB54 File Offset: 0x0009DD54
	public ZoneDescriptor GetZoneLocalTo()
	{
		return string.IsNullOrEmpty(this.zoneLocalTo) ? null : LevelDescriptor.GetZoneByName(this.zoneLocalTo);
	}

	// Token: 0x0400123E RID: 4670
	[Parameter("Internal Name", "")]
	public string internalName = "New_WorldCameraParams";

	// Token: 0x0400123F RID: 4671
	public int uid = -1;

	// Token: 0x04001240 RID: 4672
	public Vector3 localPosition = Vector3.zero;

	// Token: 0x04001241 RID: 4673
	public Quaternion localRotation = Quaternion.identity;

	// Token: 0x04001242 RID: 4674
	[Parameter("Field Of View", "")]
	public Cinematic.FieldOfViewOverride fieldOfView = new Cinematic.FieldOfViewOverride();

	// Token: 0x04001243 RID: 4675
	public string zoneLocalTo = string.Empty;
}
