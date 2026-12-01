using System;
using UnityEngine;

// Token: 0x02000380 RID: 896
[Serializable]
public class ValueComparison
{
	// Token: 0x06001F91 RID: 8081 RVA: 0x000CAEF0 File Offset: 0x000C90F0
	public void SetComparisonType(string comparisonTypeString)
	{
		switch (comparisonTypeString)
		{
		case "==":
			this.comparisonType = ValueComparison.eComparisonType.EqualTo;
			break;
		case ">":
			this.comparisonType = ValueComparison.eComparisonType.HigherThan;
			break;
		case ">=":
			this.comparisonType = ValueComparison.eComparisonType.HigherThanOrEqualTo;
			break;
		case "<":
			this.comparisonType = ValueComparison.eComparisonType.LesserThan;
			break;
		case "<=":
			this.comparisonType = ValueComparison.eComparisonType.LesserThanOrEqualTo;
			break;
		}
	}

	// Token: 0x06001F92 RID: 8082 RVA: 0x000CAFC8 File Offset: 0x000C91C8
	public bool Evaluate(float currentValue)
	{
		return ValueComparison.Evaluate(currentValue, this.value, this.comparisonType, this.value2);
	}

	// Token: 0x06001F93 RID: 8083 RVA: 0x000CAFE4 File Offset: 0x000C91E4
	public bool Evaluate(int currentValue)
	{
		return ValueComparison.Evaluate(currentValue, Mathf.RoundToInt(this.value), this.comparisonType, Mathf.RoundToInt(this.value2));
	}

	// Token: 0x06001F94 RID: 8084 RVA: 0x000CB014 File Offset: 0x000C9214
	public static bool Evaluate(float currentValue, float value, ValueComparison.eComparisonType comparisonType, float value2 = 0f)
	{
		switch (comparisonType)
		{
		case ValueComparison.eComparisonType.EqualTo:
			return currentValue == value;
		case ValueComparison.eComparisonType.LesserThan:
			return currentValue < value;
		case ValueComparison.eComparisonType.LesserThanOrEqualTo:
			return currentValue <= value;
		case ValueComparison.eComparisonType.HigherThan:
			return currentValue > value;
		case ValueComparison.eComparisonType.HigherThanOrEqualTo:
			return currentValue >= value;
		case ValueComparison.eComparisonType.Between:
			return currentValue >= value && currentValue <= value2;
		default:
			return false;
		}
	}

	// Token: 0x06001F95 RID: 8085 RVA: 0x000CB078 File Offset: 0x000C9278
	public static bool Evaluate(int currentValue, int value, ValueComparison.eComparisonType comparisonType, int value2 = 0)
	{
		switch (comparisonType)
		{
		case ValueComparison.eComparisonType.EqualTo:
			return currentValue == value;
		case ValueComparison.eComparisonType.LesserThan:
			return currentValue < value;
		case ValueComparison.eComparisonType.LesserThanOrEqualTo:
			return currentValue <= value;
		case ValueComparison.eComparisonType.HigherThan:
			return currentValue > value;
		case ValueComparison.eComparisonType.HigherThanOrEqualTo:
			return currentValue >= value;
		case ValueComparison.eComparisonType.Between:
			return currentValue >= value && currentValue <= value2;
		default:
			return false;
		}
	}

	// Token: 0x0400183A RID: 6202
	public float value;

	// Token: 0x0400183B RID: 6203
	public float value2;

	// Token: 0x0400183C RID: 6204
	public ValueComparison.eComparisonType comparisonType;

	// Token: 0x02000381 RID: 897
	public enum eComparisonType
	{
		// Token: 0x0400183F RID: 6207
		EqualTo,
		// Token: 0x04001840 RID: 6208
		LesserThan,
		// Token: 0x04001841 RID: 6209
		LesserThanOrEqualTo,
		// Token: 0x04001842 RID: 6210
		HigherThan,
		// Token: 0x04001843 RID: 6211
		HigherThanOrEqualTo,
		// Token: 0x04001844 RID: 6212
		Between
	}
}
