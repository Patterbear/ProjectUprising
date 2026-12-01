using System;
using System.Collections.Generic;
using Pathfinding.Serialization.JsonFx;
using Pathfinding.Util;

namespace Pathfinding.Serialization
{
	// Token: 0x0200003D RID: 61
	public class GuidConverter : JsonConverter
	{
		// Token: 0x06000305 RID: 773 RVA: 0x00016C34 File Offset: 0x00014E34
		public override bool CanConvert(Type type)
		{
			return type == typeof(Pathfinding.Util.Guid);
		}

		// Token: 0x06000306 RID: 774 RVA: 0x00016C44 File Offset: 0x00014E44
		public override object ReadJson(Type objectType, Dictionary<string, object> values)
		{
			string str = (string)values["value"];
			return new Pathfinding.Util.Guid(str);
		}

		// Token: 0x06000307 RID: 775 RVA: 0x00016C70 File Offset: 0x00014E70
		public override Dictionary<string, object> WriteJson(Type type, object value)
		{
			Pathfinding.Util.Guid guid = (Pathfinding.Util.Guid)value;
			return new Dictionary<string, object>
			{
				{
					"value",
					guid.ToString()
				}
			};
		}
	}
}
