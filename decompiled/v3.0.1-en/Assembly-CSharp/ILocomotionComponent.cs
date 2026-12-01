using System;
using UnityEngine;

// Token: 0x02000305 RID: 773
public interface ILocomotionComponent
{
	// Token: 0x17000376 RID: 886
	// (get) Token: 0x060019A7 RID: 6567
	// (set) Token: 0x060019A8 RID: 6568
	float MaxSpeed { get; set; }

	// Token: 0x17000377 RID: 887
	// (get) Token: 0x060019A9 RID: 6569
	float CurrentSpeed { get; }

	// Token: 0x17000378 RID: 888
	// (get) Token: 0x060019AA RID: 6570
	float AngularSpeed { get; }

	// Token: 0x17000379 RID: 889
	// (get) Token: 0x060019AB RID: 6571
	// (set) Token: 0x060019AC RID: 6572
	bool ShouldIgnoreRotation { get; set; }

	// Token: 0x1700037A RID: 890
	// (get) Token: 0x060019AD RID: 6573
	bool PathPending { get; }

	// Token: 0x1700037B RID: 891
	// (get) Token: 0x060019AE RID: 6574
	// (set) Token: 0x060019AF RID: 6575
	bool Enabled { get; set; }

	// Token: 0x1700037C RID: 892
	// (get) Token: 0x060019B0 RID: 6576
	Vector3 Velocity { get; }

	// Token: 0x1700037D RID: 893
	// (get) Token: 0x060019B1 RID: 6577
	float RemainingDistance { get; }

	// Token: 0x1700037E RID: 894
	// (get) Token: 0x060019B2 RID: 6578
	float ArrivalThreshold { get; }

	// Token: 0x1700037F RID: 895
	// (get) Token: 0x060019B3 RID: 6579
	// (set) Token: 0x060019B4 RID: 6580
	Vector3 Destination { get; set; }

	// Token: 0x060019B5 RID: 6581
	void Initialize();

	// Token: 0x060019B6 RID: 6582
	void Stop();

	// Token: 0x060019B7 RID: 6583
	bool HasLineOfSight(Vector3 target, GameObject ignore);

	// Token: 0x060019B8 RID: 6584
	void TouchTap();

	// Token: 0x060019B9 RID: 6585
	void TouchStarted();

	// Token: 0x060019BA RID: 6586
	void TouchEnded();

	// Token: 0x060019BB RID: 6587
	void OnSpawn(CharacterModel model);
}
