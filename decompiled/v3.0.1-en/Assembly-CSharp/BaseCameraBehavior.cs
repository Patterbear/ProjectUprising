using System;
using UnityEngine;

// Token: 0x0200029A RID: 666
public abstract class BaseCameraBehavior
{
	// Token: 0x060015B2 RID: 5554
	public abstract bool IsEqualTo(BaseCameraBehavior rhs);

	// Token: 0x060015B3 RID: 5555
	public abstract void GetPosition(ref Vector3 position);

	// Token: 0x060015B4 RID: 5556
	public abstract void GetRotation(ref Quaternion rotation);

	// Token: 0x060015B5 RID: 5557
	public abstract void GetLookAt(ref Vector3 lookAt);

	// Token: 0x060015B6 RID: 5558
	public abstract float GetDistFromLookAt();

	// Token: 0x060015B7 RID: 5559
	public abstract float GetFieldOfView();

	// Token: 0x060015B8 RID: 5560
	public abstract void Update(PlayerCameraComponent playerCam);
}
