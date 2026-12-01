using System;
using UnityEngine;

// Token: 0x020003BB RID: 955
public class EnemyDeathEvent : GameEvent
{
	// Token: 0x060020AB RID: 8363 RVA: 0x000CFBF8 File Offset: 0x000CDDF8
	public EnemyDeathEvent(GameObject enemy)
	{
		this.enemy = enemy;
	}

	// Token: 0x17000493 RID: 1171
	// (get) Token: 0x060020AC RID: 8364 RVA: 0x000CFC08 File Offset: 0x000CDE08
	// (set) Token: 0x060020AD RID: 8365 RVA: 0x000CFC10 File Offset: 0x000CDE10
	public GameObject enemy { get; set; }
}
