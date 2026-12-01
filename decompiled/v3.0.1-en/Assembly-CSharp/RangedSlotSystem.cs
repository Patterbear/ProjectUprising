using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020001CC RID: 460
public class RangedSlotSystem
{
	// Token: 0x06000FEE RID: 4078 RVA: 0x00082E94 File Offset: 0x00081094
	public void Init(PlayerController owner)
	{
		this._owner = owner;
	}

	// Token: 0x06000FEF RID: 4079 RVA: 0x00082EA0 File Offset: 0x000810A0
	public void AssignSlotToEnemy(RangedSlot slot, EnemyController enemy)
	{
		slot.AssignSlot(enemy);
	}

	// Token: 0x06000FF0 RID: 4080 RVA: 0x00082EAC File Offset: 0x000810AC
	private List<RangedSlot> GetRangedSlotListForRange(float range)
	{
		int key = (int)(range * range);
		if (!this.m_slotData.ContainsKey(key))
		{
			this.CreateSlotsForRange(range);
		}
		return this.m_slotData[key];
	}

	// Token: 0x06000FF1 RID: 4081 RVA: 0x00082EE4 File Offset: 0x000810E4
	private void CreateSlotsForRange(float range)
	{
		int key = (int)(range * range);
		this.m_slotData[key] = new List<RangedSlot>();
		float num = 0f;
		float num2 = 45f;
		Vector3 point = new Vector3(0f, 0f, range - 5f);
		for (int i = 0; i < 8; i++)
		{
			this.m_slotData[key].Add(new RangedSlot(this._owner, Quaternion.Euler(0f, num, 0f) * point));
			num += num2;
		}
	}

	// Token: 0x06000FF2 RID: 4082 RVA: 0x00082F78 File Offset: 0x00081178
	public RangedSlot GetNearestAvailableSlot(EnemyController enemy)
	{
		List<RangedSlot> rangedSlotListForRange = this.GetRangedSlotListForRange(enemy.CombatController.AttackRange);
		float num = 0f;
		RangedSlot result = null;
		for (int i = 0; i < rangedSlotListForRange.Count; i++)
		{
			Vector3 vector = rangedSlotListForRange[i].Position - enemy.transform.position;
			if (rangedSlotListForRange[i].Open && vector.sqrMagnitude < num && this.IsSlotPathableFor(rangedSlotListForRange[i], enemy))
			{
				result = rangedSlotListForRange[i];
				num = vector.sqrMagnitude;
			}
		}
		return result;
	}

	// Token: 0x06000FF3 RID: 4083 RVA: 0x00083018 File Offset: 0x00081218
	private bool IsSlotPathableFor(RangedSlot data, EnemyController enemy)
	{
		List<Vector3> randomPointsOnNavmesh = AStarPathfindingUtils.GetRandomPointsOnNavmesh(data.Position, 4, 5f, 0f, 0f);
		LocomotionComponentAPP component = enemy.gameObject.GetComponent<LocomotionComponentAPP>();
		for (int i = 0; i < randomPointsOnNavmesh.Count; i++)
		{
			if (component.CanPathTo(randomPointsOnNavmesh[i]))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x04000C97 RID: 3223
	public const int SLOTS_PER_RANGE = 8;

	// Token: 0x04000C98 RID: 3224
	private PlayerController _owner;

	// Token: 0x04000C99 RID: 3225
	private Dictionary<int, List<RangedSlot>> m_slotData = new Dictionary<int, List<RangedSlot>>();
}
