using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020004DC RID: 1244
public class RandomUtils
{
	// Token: 0x060028D5 RID: 10453 RVA: 0x000F0E28 File Offset: 0x000EF028
	public static RandomUtils.AliasedDistribution BuildAliasedDistribution(float[] weights)
	{
		float num = 0f;
		int[] array = new int[weights.Length];
		float[] array2 = new float[weights.Length];
		Stack<int> stack = new Stack<int>();
		Stack<int> stack2 = new Stack<int>();
		for (int i = 0; i < weights.Length; i++)
		{
			num += weights[i];
			array2[i] = -1f;
		}
		for (int j = 0; j < weights.Length; j++)
		{
			array2[j] = weights[j] * (float)weights.Length / num;
		}
		for (int k = 0; k < weights.Length; k++)
		{
			float num2 = array2[k];
			if (num2 < 1f)
			{
				stack.Push(k);
			}
			if (num2 > 1f)
			{
				stack2.Push(k);
			}
		}
		while (stack.Count > 0 && stack2.Count > 0)
		{
			int num3 = stack.Pop();
			int num4 = stack2.Peek();
			array[num3] = num4;
			array2[num4] -= 1f - array2[num3];
			if (array2[num4] < 1f)
			{
				stack.Push(num4);
				stack2.Pop();
			}
		}
		return new RandomUtils.AliasedDistribution(array, array2);
	}

	// Token: 0x020004DD RID: 1245
	public struct AliasedDistribution
	{
		// Token: 0x060028D6 RID: 10454 RVA: 0x000F0F60 File Offset: 0x000EF160
		public AliasedDistribution(int[] aliasedIndices, float[] aliasProbabilities)
		{
			this.aliasedIndices = aliasedIndices;
			this.aliasProbabilities = aliasProbabilities;
		}

		// Token: 0x060028D7 RID: 10455 RVA: 0x000F0F70 File Offset: 0x000EF170
		public int GetRandomIndex()
		{
			float value = UnityEngine.Random.value;
			int num = UnityEngine.Random.Range(0, this.aliasedIndices.Length);
			return (this.aliasProbabilities[num] < value) ? this.aliasedIndices[num] : num;
		}

		// Token: 0x060028D8 RID: 10456 RVA: 0x000F0FB0 File Offset: 0x000EF1B0
		public bool DebugTest(float[] weights, int numTests = 1000000, float allowedError = 0.01f)
		{
			float num = 0f;
			for (int i = 0; i < weights.Length; i++)
			{
				num += weights[i];
			}
			int[] array = new int[weights.Length];
			for (int j = 0; j < numTests; j++)
			{
				int randomIndex = this.GetRandomIndex();
				array[randomIndex]++;
			}
			for (int k = 0; k < weights.Length; k++)
			{
				float num2 = weights[k] / num;
				float num3 = (float)array[k] / (float)numTests;
				float num4 = Mathf.Abs(num2 - num3);
				if (num4 > allowedError)
				{
					Debug.LogError("Test Failed. Allowed error was too great: " + num4);
					return false;
				}
			}
			DebugSystem.Log("Test Passed. Error never exceeded " + allowedError, LogType.Log);
			return true;
		}

		// Token: 0x040032A7 RID: 12967
		public int[] aliasedIndices;

		// Token: 0x040032A8 RID: 12968
		public float[] aliasProbabilities;
	}
}
