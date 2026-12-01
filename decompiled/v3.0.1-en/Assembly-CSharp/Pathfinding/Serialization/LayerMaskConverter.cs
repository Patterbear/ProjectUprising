using System;
using System.Collections.Generic;
using Pathfinding.Serialization.JsonFx;
using UnityEngine;

namespace Pathfinding.Serialization
{
	// Token: 0x02000040 RID: 64
	public class LayerMaskConverter : JsonConverter
	{
		// Token: 0x06000311 RID: 785 RVA: 0x00016F40 File Offset: 0x00015140
		public override bool CanConvert(Type type)
		{
			return type == typeof(LayerMask);
		}

		// Token: 0x06000312 RID: 786 RVA: 0x00016F50 File Offset: 0x00015150
		public override object ReadJson(Type type, Dictionary<string, object> values)
		{
			return (int)values["value"];
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00016F6C File Offset: 0x0001516C
		public override Dictionary<string, object> WriteJson(Type type, object value)
		{
			return new Dictionary<string, object>
			{
				{
					"value",
					((LayerMask)value).value
				}
			};
		}
	}
}
