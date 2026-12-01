using System;
using System.Collections.Generic;
using Pathfinding.Serialization.JsonFx;
using UnityEngine;

namespace Pathfinding.Serialization
{
	// Token: 0x0200003E RID: 62
	public class MatrixConverter : JsonConverter
	{
		// Token: 0x06000309 RID: 777 RVA: 0x00016CB8 File Offset: 0x00014EB8
		public override bool CanConvert(Type type)
		{
			return type == typeof(Matrix4x4);
		}

		// Token: 0x0600030A RID: 778 RVA: 0x00016CC8 File Offset: 0x00014EC8
		public override object ReadJson(Type objectType, Dictionary<string, object> values)
		{
			Matrix4x4 matrix4x = default(Matrix4x4);
			Array array = (Array)values["values"];
			if (array.Length != 16)
			{
				Debug.LogError("Number of elements in matrix was not 16 (got " + array.Length + ")");
				return matrix4x;
			}
			for (int i = 0; i < 16; i++)
			{
				matrix4x[i] = Convert.ToSingle(array.GetValue(i));
			}
			return matrix4x;
		}

		// Token: 0x0600030B RID: 779 RVA: 0x00016D50 File Offset: 0x00014F50
		public override Dictionary<string, object> WriteJson(Type type, object value)
		{
			Matrix4x4 matrix4x = (Matrix4x4)value;
			for (int i = 0; i < this.values.Length; i++)
			{
				this.values[i] = matrix4x[i];
			}
			return new Dictionary<string, object>
			{
				{
					"values",
					this.values
				}
			};
		}

		// Token: 0x0400021D RID: 541
		private float[] values = new float[16];
	}
}
