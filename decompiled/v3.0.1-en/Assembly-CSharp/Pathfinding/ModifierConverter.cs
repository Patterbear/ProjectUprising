using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x020000A6 RID: 166
	public class ModifierConverter
	{
		// Token: 0x06000644 RID: 1604 RVA: 0x0003B5CC File Offset: 0x000397CC
		public static bool AllBits(ModifierData a, ModifierData b)
		{
			return (a & b) == b;
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x0003B5D4 File Offset: 0x000397D4
		public static bool AnyBits(ModifierData a, ModifierData b)
		{
			return (a & b) != ModifierData.None;
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x0003B5E0 File Offset: 0x000397E0
		public static ModifierData Convert(Path p, ModifierData input, ModifierData output)
		{
			if (!ModifierConverter.CanConvert(input, output))
			{
				Debug.LogError(string.Concat(new object[]
				{
					"Can't convert ",
					input,
					" to ",
					output
				}));
				return ModifierData.None;
			}
			if (ModifierConverter.AnyBits(input, output))
			{
				return input;
			}
			if (ModifierConverter.AnyBits(input, ModifierData.Nodes) && ModifierConverter.AnyBits(output, ModifierData.Vector))
			{
				p.vectorPath.Clear();
				for (int i = 0; i < p.vectorPath.Count; i++)
				{
					p.vectorPath.Add((Vector3)p.path[i].position);
				}
				return ModifierData.VectorPath | ((!ModifierConverter.AnyBits(input, ModifierData.StrictNodePath)) ? ModifierData.None : ModifierData.StrictVectorPath);
			}
			Debug.LogError(string.Concat(new object[]
			{
				"This part should not be reached - Error in ModifierConverted\nInput: ",
				input,
				" (",
				(int)input,
				")\nOutput: ",
				output,
				" (",
				(int)output,
				")"
			}));
			return ModifierData.None;
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x0003B710 File Offset: 0x00039910
		public static bool CanConvert(ModifierData input, ModifierData output)
		{
			ModifierData b = ModifierConverter.CanConvertTo(input);
			return ModifierConverter.AnyBits(output, b);
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x0003B72C File Offset: 0x0003992C
		public static ModifierData CanConvertTo(ModifierData a)
		{
			if (a == ModifierData.All)
			{
				return ModifierData.All;
			}
			ModifierData modifierData = a;
			if (ModifierConverter.AnyBits(a, ModifierData.Nodes))
			{
				modifierData |= ModifierData.VectorPath;
			}
			if (ModifierConverter.AnyBits(a, ModifierData.StrictNodePath))
			{
				modifierData |= ModifierData.StrictVectorPath;
			}
			if (ModifierConverter.AnyBits(a, ModifierData.StrictVectorPath))
			{
				modifierData |= ModifierData.VectorPath;
			}
			return modifierData;
		}
	}
}
