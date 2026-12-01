using System;
using UnityEngine;

// Token: 0x020001CB RID: 459
public class RangedSlot
{
	// Token: 0x06000FE9 RID: 4073 RVA: 0x00082E2C File Offset: 0x0008102C
	public RangedSlot(PlayerController player, Vector3 offset)
	{
		this._offset = offset;
		this._player = player;
	}

	// Token: 0x17000236 RID: 566
	// (get) Token: 0x06000FEA RID: 4074 RVA: 0x00082E44 File Offset: 0x00081044
	public Vector3 Position
	{
		get
		{
			return this._player.transform.position + this._offset;
		}
	}

	// Token: 0x17000237 RID: 567
	// (get) Token: 0x06000FEB RID: 4075 RVA: 0x00082E64 File Offset: 0x00081064
	public bool Open
	{
		get
		{
			return this._enemy == null;
		}
	}

	// Token: 0x06000FEC RID: 4076 RVA: 0x00082E74 File Offset: 0x00081074
	public void AssignSlot(EnemyController enemy)
	{
		this._enemy = enemy;
	}

	// Token: 0x04000C93 RID: 3219
	public const float SLOT_RADIUS = 5f;

	// Token: 0x04000C94 RID: 3220
	private Vector3 _offset;

	// Token: 0x04000C95 RID: 3221
	public PlayerController _player;

	// Token: 0x04000C96 RID: 3222
	private EnemyController _enemy;
}
