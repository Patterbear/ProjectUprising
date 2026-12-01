using System;
using UnityEngine;

// Token: 0x020003D5 RID: 981
public class TwoFingerTouchEvent : GameEvent
{
	// Token: 0x060020FE RID: 8446 RVA: 0x000D02B0 File Offset: 0x000CE4B0
	public TwoFingerTouchEvent(TwoFingerTouchEvent.eTwoFingerTouchEventType touchEventType, Vector3 screenPosition1, Vector3 screenPosition2)
	{
		this.touchEventType = touchEventType;
		this.screenPosition1 = screenPosition1;
		this.screenPosition2 = screenPosition2;
		this.screenPositionCenter = (screenPosition1 + screenPosition2) / 2f;
	}

	// Token: 0x170004A0 RID: 1184
	// (get) Token: 0x060020FF RID: 8447 RVA: 0x000D02F0 File Offset: 0x000CE4F0
	// (set) Token: 0x06002100 RID: 8448 RVA: 0x000D02F8 File Offset: 0x000CE4F8
	public Transform target1 { get; set; }

	// Token: 0x170004A1 RID: 1185
	// (get) Token: 0x06002101 RID: 8449 RVA: 0x000D0304 File Offset: 0x000CE504
	// (set) Token: 0x06002102 RID: 8450 RVA: 0x000D030C File Offset: 0x000CE50C
	public Transform target2 { get; set; }

	// Token: 0x170004A2 RID: 1186
	// (get) Token: 0x06002103 RID: 8451 RVA: 0x000D0318 File Offset: 0x000CE518
	// (set) Token: 0x06002104 RID: 8452 RVA: 0x000D0320 File Offset: 0x000CE520
	public Transform targetCenter { get; set; }

	// Token: 0x170004A3 RID: 1187
	// (get) Token: 0x06002105 RID: 8453 RVA: 0x000D032C File Offset: 0x000CE52C
	// (set) Token: 0x06002106 RID: 8454 RVA: 0x000D0334 File Offset: 0x000CE534
	public Vector3 position1 { get; set; }

	// Token: 0x170004A4 RID: 1188
	// (get) Token: 0x06002107 RID: 8455 RVA: 0x000D0340 File Offset: 0x000CE540
	// (set) Token: 0x06002108 RID: 8456 RVA: 0x000D0348 File Offset: 0x000CE548
	public Vector3 position2 { get; set; }

	// Token: 0x170004A5 RID: 1189
	// (get) Token: 0x06002109 RID: 8457 RVA: 0x000D0354 File Offset: 0x000CE554
	// (set) Token: 0x0600210A RID: 8458 RVA: 0x000D035C File Offset: 0x000CE55C
	public Vector3 positionCenter { get; set; }

	// Token: 0x170004A6 RID: 1190
	// (get) Token: 0x0600210B RID: 8459 RVA: 0x000D0368 File Offset: 0x000CE568
	// (set) Token: 0x0600210C RID: 8460 RVA: 0x000D0370 File Offset: 0x000CE570
	public Vector3 screenPosition1 { get; set; }

	// Token: 0x170004A7 RID: 1191
	// (get) Token: 0x0600210D RID: 8461 RVA: 0x000D037C File Offset: 0x000CE57C
	// (set) Token: 0x0600210E RID: 8462 RVA: 0x000D0384 File Offset: 0x000CE584
	public Vector3 screenPosition2 { get; set; }

	// Token: 0x170004A8 RID: 1192
	// (get) Token: 0x0600210F RID: 8463 RVA: 0x000D0390 File Offset: 0x000CE590
	// (set) Token: 0x06002110 RID: 8464 RVA: 0x000D0398 File Offset: 0x000CE598
	public Vector3 screenPositionCenter { get; set; }

	// Token: 0x170004A9 RID: 1193
	// (get) Token: 0x06002111 RID: 8465 RVA: 0x000D03A4 File Offset: 0x000CE5A4
	// (set) Token: 0x06002112 RID: 8466 RVA: 0x000D03AC File Offset: 0x000CE5AC
	public Vector3 direction1 { get; set; }

	// Token: 0x170004AA RID: 1194
	// (get) Token: 0x06002113 RID: 8467 RVA: 0x000D03B8 File Offset: 0x000CE5B8
	// (set) Token: 0x06002114 RID: 8468 RVA: 0x000D03C0 File Offset: 0x000CE5C0
	public Vector3 direction2 { get; set; }

	// Token: 0x170004AB RID: 1195
	// (get) Token: 0x06002115 RID: 8469 RVA: 0x000D03CC File Offset: 0x000CE5CC
	// (set) Token: 0x06002116 RID: 8470 RVA: 0x000D03D4 File Offset: 0x000CE5D4
	public Vector3 directionCenter { get; set; }

	// Token: 0x170004AC RID: 1196
	// (get) Token: 0x06002117 RID: 8471 RVA: 0x000D03E0 File Offset: 0x000CE5E0
	// (set) Token: 0x06002118 RID: 8472 RVA: 0x000D03E8 File Offset: 0x000CE5E8
	public Vector3 groundPosition1 { get; set; }

	// Token: 0x170004AD RID: 1197
	// (get) Token: 0x06002119 RID: 8473 RVA: 0x000D03F4 File Offset: 0x000CE5F4
	// (set) Token: 0x0600211A RID: 8474 RVA: 0x000D03FC File Offset: 0x000CE5FC
	public Vector3 groundPosition2 { get; set; }

	// Token: 0x170004AE RID: 1198
	// (get) Token: 0x0600211B RID: 8475 RVA: 0x000D0408 File Offset: 0x000CE608
	// (set) Token: 0x0600211C RID: 8476 RVA: 0x000D0410 File Offset: 0x000CE610
	public Vector3 groundPositionCenter { get; set; }

	// Token: 0x170004AF RID: 1199
	// (get) Token: 0x0600211D RID: 8477 RVA: 0x000D041C File Offset: 0x000CE61C
	// (set) Token: 0x0600211E RID: 8478 RVA: 0x000D0424 File Offset: 0x000CE624
	public TwoFingerTouchEvent.eTwoFingerTouchEventType touchEventType { get; private set; }

	// Token: 0x0600211F RID: 8479 RVA: 0x000D0430 File Offset: 0x000CE630
	public override string ToString()
	{
		return string.Concat(new string[]
		{
			base.ToString(),
			": target1 ",
			(!this.target1) ? "null" : this.target1.ToString(),
			", position1 ",
			this.position1.ToString(),
			", screenPosition1 ",
			this.screenPosition1.ToString(),
			"; target2 ",
			(!this.target2) ? "null" : this.target2.ToString(),
			", position2 ",
			this.position2.ToString(),
			", screenPosition2 ",
			this.screenPosition2.ToString()
		});
	}

	// Token: 0x020003D6 RID: 982
	public enum eTwoFingerTouchEventType
	{
		// Token: 0x0400192B RID: 6443
		Start,
		// Token: 0x0400192C RID: 6444
		Update,
		// Token: 0x0400192D RID: 6445
		End
	}
}
