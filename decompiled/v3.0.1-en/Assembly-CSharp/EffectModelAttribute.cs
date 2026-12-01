using System;
using UnityEngine;

// Token: 0x020004E6 RID: 1254
[AttributeUsage(AttributeTargets.Class)]
public class EffectModelAttribute : Attribute
{
	// Token: 0x06002966 RID: 10598 RVA: 0x000F3264 File Offset: 0x000F1464
	public EffectModelAttribute(Type effectType, string name, string description, string editorColor)
	{
		this.EffectType = effectType;
		this.EffectName = name;
		this.EffectDescription = description;
		this.EditorColor = GameUtils.HexToColor(editorColor) * new Color(0.45f, 0.45f, 0.45f);
	}

	// Token: 0x06002967 RID: 10599 RVA: 0x000F32B4 File Offset: 0x000F14B4
	public EffectModelAttribute(Type effectType, Type receiverType, string name, string description, string editorColor)
	{
		this.EffectType = effectType;
		this.ReceiverType = receiverType;
		this.EffectName = name;
		this.EffectDescription = description;
		this.EditorColor = GameUtils.HexToColor(editorColor) * new Color(0.45f, 0.45f, 0.45f);
	}

	// Token: 0x170005DE RID: 1502
	// (get) Token: 0x06002968 RID: 10600 RVA: 0x000F330C File Offset: 0x000F150C
	// (set) Token: 0x06002969 RID: 10601 RVA: 0x000F3314 File Offset: 0x000F1514
	public Type EffectType { get; set; }

	// Token: 0x170005DF RID: 1503
	// (get) Token: 0x0600296A RID: 10602 RVA: 0x000F3320 File Offset: 0x000F1520
	// (set) Token: 0x0600296B RID: 10603 RVA: 0x000F3328 File Offset: 0x000F1528
	public Type ReceiverType { get; set; }

	// Token: 0x170005E0 RID: 1504
	// (get) Token: 0x0600296C RID: 10604 RVA: 0x000F3334 File Offset: 0x000F1534
	// (set) Token: 0x0600296D RID: 10605 RVA: 0x000F333C File Offset: 0x000F153C
	public string EffectName { get; set; }

	// Token: 0x170005E1 RID: 1505
	// (get) Token: 0x0600296E RID: 10606 RVA: 0x000F3348 File Offset: 0x000F1548
	// (set) Token: 0x0600296F RID: 10607 RVA: 0x000F3350 File Offset: 0x000F1550
	public string EffectDescription { get; set; }

	// Token: 0x170005E2 RID: 1506
	// (get) Token: 0x06002970 RID: 10608 RVA: 0x000F335C File Offset: 0x000F155C
	// (set) Token: 0x06002971 RID: 10609 RVA: 0x000F3364 File Offset: 0x000F1564
	public string IgnoredParameters { get; set; }

	// Token: 0x170005E3 RID: 1507
	// (get) Token: 0x06002972 RID: 10610 RVA: 0x000F3370 File Offset: 0x000F1570
	// (set) Token: 0x06002973 RID: 10611 RVA: 0x000F3378 File Offset: 0x000F1578
	public Color EditorColor { get; set; }
}
