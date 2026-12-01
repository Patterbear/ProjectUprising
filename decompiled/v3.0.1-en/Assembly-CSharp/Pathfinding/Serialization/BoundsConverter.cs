using System;
using System.Collections.Generic;
using Pathfinding.Serialization.JsonFx;
using UnityEngine;

namespace Pathfinding.Serialization
{
	// Token: 0x0200003F RID: 63
	public class BoundsConverter : JsonConverter
	{
		// Token: 0x0600030D RID: 781 RVA: 0x00016DB0 File Offset: 0x00014FB0
		public override bool CanConvert(Type type)
		{
			return type == typeof(Bounds);
		}

		// Token: 0x0600030E RID: 782 RVA: 0x00016DC0 File Offset: 0x00014FC0
		public override object ReadJson(Type objectType, Dictionary<string, object> values)
		{
			return new Bounds
			{
				center = new Vector3(base.CastFloat(values["cx"]), base.CastFloat(values["cy"]), base.CastFloat(values["cz"])),
				extents = new Vector3(base.CastFloat(values["ex"]), base.CastFloat(values["ey"]), base.CastFloat(values["ez"]))
			};
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00016E5C File Offset: 0x0001505C
		public override Dictionary<string, object> WriteJson(Type type, object value)
		{
			Bounds bounds = (Bounds)value;
			return new Dictionary<string, object>
			{
				{
					"cx",
					bounds.center.x
				},
				{
					"cy",
					bounds.center.y
				},
				{
					"cz",
					bounds.center.z
				},
				{
					"ex",
					bounds.extents.x
				},
				{
					"ey",
					bounds.extents.y
				},
				{
					"ez",
					bounds.extents.z
				}
			};
		}
	}
}
