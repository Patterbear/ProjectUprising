using System;
using System.Collections.Generic;
using Pathfinding.RVO;
using UnityEngine;

// Token: 0x02000193 RID: 403
public static class AIUtils
{
	// Token: 0x06000F0C RID: 3852 RVA: 0x0007F3B4 File Offset: 0x0007D5B4
	public static bool GetMaxMinTargetDistanceRequirements(AbilityModel abilityModel, List<AbilityRequirement> targetRequirements, out float maxRadRequirement, out float minRadRequirement)
	{
		bool flag = false;
		bool flag2 = false;
		maxRadRequirement = float.MinValue;
		minRadRequirement = float.MaxValue;
		foreach (AbilityRequirement abilityRequirement in targetRequirements)
		{
			TargetDistanceRequirement targetDistanceRequirement = abilityRequirement as TargetDistanceRequirement;
			if (targetDistanceRequirement != null)
			{
				if (targetDistanceRequirement.compType == ValueComparison.eComparisonType.HigherThan || targetDistanceRequirement.compType == ValueComparison.eComparisonType.HigherThanOrEqualTo)
				{
					minRadRequirement = Mathf.Min(minRadRequirement, targetDistanceRequirement.value);
					flag = true;
				}
				else if (targetDistanceRequirement.compType == ValueComparison.eComparisonType.LesserThan || targetDistanceRequirement.compType == ValueComparison.eComparisonType.LesserThanOrEqualTo)
				{
					maxRadRequirement = Mathf.Max(maxRadRequirement, targetDistanceRequirement.value);
					flag2 = true;
				}
				else if (targetDistanceRequirement.compType == ValueComparison.eComparisonType.EqualTo)
				{
					if (minRadRequirement < targetDistanceRequirement.value || maxRadRequirement > targetDistanceRequirement.value)
					{
						Debug.LogError("EnemyController::GetMaxMinTargetDistanceRequirements - Invalid Distance Requirements for ability:" + abilityModel.abilityName);
					}
					minRadRequirement = targetDistanceRequirement.value;
					maxRadRequirement = targetDistanceRequirement.value;
					flag = true;
					flag2 = true;
				}
			}
		}
		if (flag && !flag2)
		{
			maxRadRequirement = float.MaxValue;
		}
		else if (flag2 && !flag)
		{
			minRadRequirement = 0f;
		}
		else if (flag2 && flag && minRadRequirement > maxRadRequirement)
		{
			Debug.LogError(string.Concat(new object[]
			{
				"EnemyController::GetMaxMinTargetDistanceRequirements - Max requirement is less than min! ",
				maxRadRequirement,
				" < ",
				minRadRequirement,
				" for ability: ",
				abilityModel.abilityName
			}));
		}
		return flag2 || flag;
	}

	// Token: 0x06000F0D RID: 3853 RVA: 0x0007F580 File Offset: 0x0007D780
	public static bool GetBestTargetingPositionWithinRequirements(Vector3 casterPos, Vector3 targetPos, AbilityModel abilityModel, List<AbilityRequirement> requirements, out Vector3 point, float additionalLength = 0f)
	{
		Simulator simulator = AStarPathfindingUtils.GetSimulator();
		float num;
		float num2;
		if (AIUtils.GetMaxMinTargetDistanceRequirements(abilityModel, requirements, out num, out num2) && GameUtils.IsPointInsideCircle(casterPos, targetPos, num2))
		{
			Vector3 normalized = (casterPos - targetPos).normalized;
			float[] array = new float[]
			{
				0f,
				30f,
				-30f,
				60f,
				-60f,
				90f,
				-90f
			};
			for (int i = 0; i < array.Length; i++)
			{
				Vector3 vector = normalized * num2 + normalized * additionalLength;
				vector = Quaternion.Euler(0f, array[i], 0f) * vector;
				Vector3 vector2 = AStarPathfindingUtils.CalculatePointOnNavMesh(vector + targetPos, simulator, 1f, null, null);
				if (!GameUtils.IsPointInsideCircle(vector2, targetPos, num2) && AStarPathfindingUtils.IsVisibleOnRecastGraph(casterPos, vector2, false, null))
				{
					point = vector2;
					return true;
				}
			}
			point = casterPos;
			return false;
		}
		point = targetPos;
		return true;
	}

	// Token: 0x06000F0E RID: 3854 RVA: 0x0007F684 File Offset: 0x0007D884
	public static bool GetBestRetreatPosition(Vector3 source, Vector3 fleeFromTarget, float desiredFleeDistance, out Vector3 point, float minFleeDistance = 0f)
	{
		Simulator simulator = AStarPathfindingUtils.GetSimulator();
		Vector3 normalized = (source - fleeFromTarget).normalized;
		point = source;
		float num = float.MinValue;
		bool result = false;
		float[] array = new float[]
		{
			0f,
			45f,
			-45f
		};
		for (int i = 0; i < array.Length; i++)
		{
			Vector3 vector = desiredFleeDistance * normalized;
			vector = Quaternion.Euler(0f, array[i], 0f) * vector;
			Vector3 vector2 = AStarPathfindingUtils.CalculatePointOnNavMesh(source + vector, simulator, 1f, null, null);
			float sqrMagnitude = (vector2 - fleeFromTarget).sqrMagnitude;
			float sqrMagnitude2 = (vector2 - source).sqrMagnitude;
			if (sqrMagnitude > num && sqrMagnitude2 > minFleeDistance * minFleeDistance)
			{
				point = vector2;
				num = sqrMagnitude;
				result = true;
			}
		}
		return result;
	}

	// Token: 0x06000F0F RID: 3855 RVA: 0x0007F774 File Offset: 0x0007D974
	public static bool GetBestSeparationSeekPositionForEnemy(EnemyController caster, Vector3 target, List<GameObject> friends, float desiredTravelDistance, out Vector3 point, float minTravelDistance = 0f)
	{
		Vector3 position = caster.transform.position;
		Simulator simulator = AStarPathfindingUtils.GetSimulator();
		Vector3 b = AIUtils.CalculateCenterOfMass(position, friends, true);
		Vector3 vector = caster.transform.position - b;
		Vector3 vector2 = target - position;
		vector2.y = 0f;
		Vector3 b2 = (vector.normalized + vector2.normalized).normalized * desiredTravelDistance;
		Vector3 vector3 = AStarPathfindingUtils.CalculatePointOnNavMesh(position + b2, simulator, 1f, null, null);
		float sqrMagnitude = (vector3 - position).sqrMagnitude;
		if (sqrMagnitude < minTravelDistance * minTravelDistance)
		{
			point = position;
			return false;
		}
		point = vector3;
		return true;
	}

	// Token: 0x06000F10 RID: 3856 RVA: 0x0007F83C File Offset: 0x0007DA3C
	public static bool GetBestRangedPositionWithinRequirements(EnemyController caster, Vector3 targetLocation, out Vector3 bestTarget, AbilityModel abilityModel, List<AbilityRequirement> targetRequirements)
	{
		float maxRadius;
		float minRadius;
		if (!AIUtils.GetMaxMinTargetDistanceRequirements(abilityModel, targetRequirements, out maxRadius, out minRadius))
		{
			return caster.GetBestRangedPosition(targetLocation, out bestTarget);
		}
		return AIUtils.GetBestRangedPositionWithinRequirements(caster, targetLocation, out bestTarget, maxRadius, minRadius);
	}

	// Token: 0x06000F11 RID: 3857 RVA: 0x0007F870 File Offset: 0x0007DA70
	public static bool GetBestRangedPositionWithinRequirements(EnemyController caster, Vector3 targetLocation, out Vector3 bestTarget, float maxRadius, float minRadius)
	{
		Vector3 position = caster.transform.position;
		Simulator simulator = AStarPathfindingUtils.GetSimulator();
		Vector3 vector = position - targetLocation;
		float magnitude = vector.magnitude;
		vector = vector / magnitude * UnityEngine.Random.Range(caster.CombatController.AttackRange * 0.75f, caster.CombatController.AttackRange * 0.9f);
		for (int i = 0; i < 5; i++)
		{
			float y = (float)(UnityEngine.Random.Range(25, 60) * ((UnityEngine.Random.Range(0, 100) < 50) ? -1 : 1));
			Vector3 b = Quaternion.Euler(0f, y, 0f) * vector;
			Vector3 vector2 = AStarPathfindingUtils.CalculatePointOnNavMesh(targetLocation + b, simulator, 1f, null, null);
			List<GameObject> list = caster.FindAllFriendsInRadius(3f, new Vector3?(vector2), false);
			if ((vector2 - position).sqrMagnitude > minRadius * minRadius && CombatController.HasLineOfSight(vector2, targetLocation, caster.Targeting.AttackTarget) && list != null && list.Count == 0)
			{
				bestTarget = vector2;
				return true;
			}
		}
		bestTarget = position;
		return false;
	}

	// Token: 0x06000F12 RID: 3858 RVA: 0x0007F9B4 File Offset: 0x0007DBB4
	public static bool GetBestSideStepPosition(EnemyController caster, Vector3 desired, List<GameObject> friends, float minFriendDistance, out Vector3 point)
	{
		if (caster == null || caster.Targeting.AttackTarget == null)
		{
			point = ((!(caster == null)) ? caster.transform.position : Vector3.zero);
			return false;
		}
		Simulator simulator = AStarPathfindingUtils.GetSimulator();
		Vector3 position = caster.transform.position;
		for (int i = 0; i < friends.Count; i++)
		{
			Vector3 vector = friends[i].transform.position - desired;
			if (Vector3.Dot(vector, vector) < minFriendDistance * minFriendDistance)
			{
				point = position;
				return false;
			}
		}
		List<PlayerController> sPlayerControllers = PlayerManager.sPlayerControllers;
		for (int j = 0; j < sPlayerControllers.Count; j++)
		{
			Vector3 vector2 = sPlayerControllers[j].transform.position - desired;
			if (Vector3.Dot(vector2, vector2) < minFriendDistance * minFriendDistance)
			{
				point = position;
				return false;
			}
		}
		Vector3 vector3 = caster.Targeting.AttackTarget.transform.position - desired;
		if (Vector3.Dot(vector3, vector3) > caster.CombatController.AttackRangeSq)
		{
			point = position;
			return false;
		}
		Vector3 vector4 = AStarPathfindingUtils.CalculatePointOnNavMesh(desired, simulator, 1f, null, null);
		Vector3 vector5 = vector4 - position;
		Vector3 vector6 = desired - position;
		if (Mathf.Abs(Vector3.Dot(vector5, vector5) - Vector3.Dot(vector6, vector6)) > 0.01f)
		{
			point = position;
			return false;
		}
		point = vector4;
		return true;
	}

	// Token: 0x06000F13 RID: 3859 RVA: 0x0007FB64 File Offset: 0x0007DD64
	public static bool GetBestPositionForFormation(EnemyController caster, Vector3 target, List<GameObject> friends, float desiredSpacing, out Vector3 point, out Vector3[] friendsPoints)
	{
		Vector3 position = caster.transform.position;
		position.y = 0f;
		List<GameObject> list = new List<GameObject>(friends);
		Vector3 vector = AIUtils.CalculateCenterOfMass(position, list, true);
		Vector3 vector2 = vector - target;
		Vector3 vector3 = new Vector3(-vector2.z, 0f, vector2.x);
		Vector3 axis = vector3.normalized * desiredSpacing;
		friendsPoints = new Vector3[list.Count];
		point = position;
		list.Add(caster.gameObject);
		Vector3 origin;
		if (!AIUtils.GetFormationOrigin(vector, axis, list.Count, out origin))
		{
			return false;
		}
		List<Vector3> formationPoints = AIUtils.GetFormationPoints(origin, axis, list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			float num = float.MaxValue;
			Vector3 position2 = list[i].transform.position;
			position2.y = 0f;
			int index = 0;
			for (int j = 0; j < formationPoints.Count; j++)
			{
				float sqrMagnitude = (formationPoints[j] - position2).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					index = j;
					num = sqrMagnitude;
				}
			}
			if (list[i] == caster.gameObject)
			{
				point = formationPoints[index];
			}
			else
			{
				friendsPoints[i] = formationPoints[index];
			}
			formationPoints.RemoveAt(index);
		}
		return true;
	}

	// Token: 0x06000F14 RID: 3860 RVA: 0x0007FCF4 File Offset: 0x0007DEF4
	private static Vector3 GetLeftMostInLineFormation(Vector3 origin, Vector3 axis, int friendsCount)
	{
		return origin - axis * ((float)(friendsCount - 1) / 2f);
	}

	// Token: 0x06000F15 RID: 3861 RVA: 0x0007FD0C File Offset: 0x0007DF0C
	private static Vector3 GetRightMostInLineFormation(Vector3 origin, Vector3 axis, int friendsCount)
	{
		return origin + axis * ((float)(friendsCount - 1) / 2f);
	}

	// Token: 0x06000F16 RID: 3862 RVA: 0x0007FD24 File Offset: 0x0007DF24
	private static List<Vector3> GetFormationPoints(Vector3 origin, Vector3 axis, int friendsCount)
	{
		List<Vector3> list = new List<Vector3>();
		Vector3 leftMostInLineFormation = AIUtils.GetLeftMostInLineFormation(origin, axis, friendsCount);
		for (int i = 0; i < friendsCount; i++)
		{
			Vector3 item = leftMostInLineFormation + (float)i * axis;
			list.Add(item);
		}
		return list;
	}

	// Token: 0x06000F17 RID: 3863 RVA: 0x0007FD6C File Offset: 0x0007DF6C
	private static bool GetFormationOrigin(Vector3 origin, Vector3 axis, int friendsCount, out Vector3 realOrigin)
	{
		Vector3 leftMostInLineFormation = AIUtils.GetLeftMostInLineFormation(origin, axis, friendsCount);
		Vector3 rightMostInLineFormation = AIUtils.GetRightMostInLineFormation(origin, axis, friendsCount);
		Simulator simulator = AStarPathfindingUtils.GetSimulator();
		realOrigin = origin;
		return AStarPathfindingUtils.IsPointOnNavMesh(rightMostInLineFormation, simulator, null, null) && AStarPathfindingUtils.IsPointOnNavMesh(leftMostInLineFormation, simulator, null, null);
	}

	// Token: 0x06000F18 RID: 3864 RVA: 0x0007FDC4 File Offset: 0x0007DFC4
	public static List<GameObject> FilterFriendsThatShareAI(eMonsterClass type, List<GameObject> friends, bool filterForSameAI = true, AIUtils.eRangedFilter rangedfilter = AIUtils.eRangedFilter.All)
	{
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < friends.Count; i++)
		{
			Controller component = friends[i].GetComponent<Controller>();
			if (!(component == null))
			{
				if ((rangedfilter != AIUtils.eRangedFilter.Melee || !component.CombatController.IsRanged) && (rangedfilter != AIUtils.eRangedFilter.Ranged || !component.CombatController.IsMelee))
				{
					if (filterForSameAI)
					{
						if (type.IsSame(component.CharacterModel.monsterClass))
						{
							list.Add(friends[i]);
						}
					}
					else if (type.IsDifferent(component.CharacterModel.monsterClass))
					{
						list.Add(friends[i]);
					}
				}
			}
		}
		return list;
	}

	// Token: 0x06000F19 RID: 3865 RVA: 0x0007FE94 File Offset: 0x0007E094
	public static Vector3 GetClosestFriendPosition(Vector3 source, List<GameObject> friends)
	{
		float maxValue = float.MaxValue;
		Vector3 result = Vector3.zero;
		for (int i = 0; i < friends.Count; i++)
		{
			if ((friends[i].transform.position - source).sqrMagnitude < maxValue)
			{
				result = friends[i].transform.position;
			}
		}
		return result;
	}

	// Token: 0x06000F1A RID: 3866 RVA: 0x0007FEFC File Offset: 0x0007E0FC
	public static bool GetBestPositionBehindFriends(EnemyController caster, Vector3 target, List<GameObject> friends, float desiredOffsetBehind, out Vector3 point)
	{
		Vector3 position = caster.transform.position;
		if (friends.Count == 0)
		{
			point = position;
			return false;
		}
		Vector3 a = AIUtils.CalculateCenterOfMass(position, friends, false);
		Vector3 normalized = (a - target).normalized;
		normalized.y = 0f;
		Vector3 backLineAlongAxis = AIUtils.GetBackLineAlongAxis(target, normalized, friends);
		Vector3 point2 = backLineAlongAxis + target + normalized * desiredOffsetBehind;
		Vector3 vector = AStarPathfindingUtils.CalculatePointOnNavMeshOptimized(point2, 1f, null);
		point = vector;
		return true;
	}

	// Token: 0x06000F1B RID: 3867 RVA: 0x0007FF90 File Offset: 0x0007E190
	public static float Get2DDistanceSquared(Vector3 pos1, Vector3 pos2)
	{
		pos1.y = 0f;
		pos2.y = 0f;
		return (pos2 - pos1).sqrMagnitude;
	}

	// Token: 0x06000F1C RID: 3868 RVA: 0x0007FFC4 File Offset: 0x0007E1C4
	private static Vector3 GetBackLineAlongAxis(Vector3 source, Vector3 axis, List<GameObject> friends)
	{
		Vector3 result = Vector3.zero;
		for (int i = 0; i < friends.Count; i++)
		{
			Vector3 lhs = friends[i].transform.position - source;
			Vector3 vector = Vector3.Dot(lhs, axis) / axis.sqrMagnitude * axis;
			if (vector.sqrMagnitude > result.sqrMagnitude)
			{
				result = vector;
			}
		}
		return result;
	}

	// Token: 0x06000F1D RID: 3869 RVA: 0x00080034 File Offset: 0x0007E234
	private static List<GameObject> GetTooCloseFriends(Vector3 target, List<GameObject> friends)
	{
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < friends.Count; i++)
		{
			if ((friends[i].transform.position - target).sqrMagnitude < 6.25f)
			{
				list.Add(friends[i]);
			}
		}
		return list;
	}

	// Token: 0x06000F1E RID: 3870 RVA: 0x00080098 File Offset: 0x0007E298
	public static int GetClosenessRankFromCenter(Vector3 source, Vector3 target, Vector3 axis, List<GameObject> friends, out int friendsOnSide)
	{
		Vector3 rhs = new Vector3(-axis.z, 0f, axis.x);
		bool flag = Vector3.Dot(target - source, rhs) > 0f;
		Vector3 a = target + axis;
		float sqrMagnitude = (a - source).sqrMagnitude;
		friendsOnSide = 1;
		int num = 0;
		for (int i = 0; i < friends.Count; i++)
		{
			bool flag2 = Vector3.Dot(target - friends[i].transform.position, rhs) > 0f;
			if (!(flag2 ^ flag))
			{
				if ((a - friends[i].transform.position).sqrMagnitude < sqrMagnitude)
				{
					num++;
				}
				friendsOnSide++;
			}
		}
		return num * ((!flag) ? -1 : 1);
	}

	// Token: 0x06000F1F RID: 3871 RVA: 0x00080188 File Offset: 0x0007E388
	public static Vector3 CalculateCenterOfMass(Vector3 source, List<GameObject> friends, bool countSourceInGroup = true)
	{
		if (friends.Count == 0)
		{
			return source;
		}
		Vector3 a = Vector3.zero;
		for (int i = 0; i < friends.Count; i++)
		{
			a += friends[i].transform.position;
		}
		int num = friends.Count;
		if (countSourceInGroup)
		{
			a += source;
			num++;
		}
		a.y = 0f;
		return a / (float)num;
	}

	// Token: 0x06000F20 RID: 3872 RVA: 0x00080204 File Offset: 0x0007E404
	public static Vector3 GetSeparationVector(Vector3 source, List<GameObject> friends)
	{
		Vector3 a = Vector3.zero;
		for (int i = 0; i < friends.Count; i++)
		{
			Vector3 a2 = friends[i].transform.position - source;
			if (a2.sqrMagnitude >= 0.001f)
			{
				a += a2 / a2.sqrMagnitude;
			}
		}
		return a * -1f;
	}

	// Token: 0x02000194 RID: 404
	public enum eRangedFilter
	{
		// Token: 0x04000BFA RID: 3066
		All,
		// Token: 0x04000BFB RID: 3067
		Melee,
		// Token: 0x04000BFC RID: 3068
		Ranged
	}

	// Token: 0x02000195 RID: 405
	public static class AbilityCasting
	{
		// Token: 0x06000F21 RID: 3873 RVA: 0x00080280 File Offset: 0x0007E480
		public static bool VerifyTargetingRequirementsResolvable(Ability ability, Vector3 casterPos, Vector3 targetPos, List<AbilityRequirement> requirements, out Vector3 targetMovePos)
		{
			bool bestTargetingPositionWithinRequirements = AIUtils.GetBestTargetingPositionWithinRequirements(casterPos, targetPos, ability.Model, requirements, out targetMovePos, 3f);
			for (int i = 0; i < requirements.Count; i++)
			{
				AbilityRequirement abilityRequirement = requirements[i];
				if (abilityRequirement.GetType() != typeof(TargetDistanceRequirement) && abilityRequirement.GetType() != typeof(RangeRequirement) && abilityRequirement.GetType() != typeof(PathToTargetRequirement) && abilityRequirement.GetType() != typeof(LineOfSightRequirement))
				{
					return false;
				}
			}
			return bestTargetingPositionWithinRequirements;
		}

		// Token: 0x06000F22 RID: 3874 RVA: 0x0008031C File Offset: 0x0007E51C
		public static List<AbilityRequirement> GetFailedAvailabilityRequirements(Ability ability, GameObject targetObj, Vector3? targetPos)
		{
			return AIUtils.AbilityCasting.GetFailedAbilityRequirements(ability.Model.availabilityRequirements, ability, targetObj, targetPos);
		}

		// Token: 0x06000F23 RID: 3875 RVA: 0x00080334 File Offset: 0x0007E534
		public static List<AbilityRequirement> GetFailedTargetRequirements(Ability ability, GameObject targetObj, Vector3? targetPos)
		{
			return AIUtils.AbilityCasting.GetFailedAbilityRequirements(ability.Model.targetRequirements, ability, targetObj, targetPos);
		}

		// Token: 0x06000F24 RID: 3876 RVA: 0x0008034C File Offset: 0x0007E54C
		private static List<AbilityRequirement> GetFailedAbilityRequirements(List<AbilityRequirement> requirements, Ability ability, GameObject targetObj, Vector3? targetPos)
		{
			List<AbilityRequirement> list = new List<AbilityRequirement>();
			for (int i = 0; i < requirements.Count; i++)
			{
				Ability.eCastResult eCastResult = Ability.eCastResult.NotReady;
				if (!requirements[i].IsValid(ability, targetObj, targetPos, ref eCastResult))
				{
					list.Add(requirements[i]);
				}
			}
			return list;
		}

		// Token: 0x06000F25 RID: 3877 RVA: 0x000803A0 File Offset: 0x0007E5A0
		public static Vector3? GetAbilityTargetPosition(GameObject targetObj, Vector3? targetPos)
		{
			return (!(targetObj == null)) ? new Vector3?(targetObj.transform.position) : targetPos;
		}
	}
}
