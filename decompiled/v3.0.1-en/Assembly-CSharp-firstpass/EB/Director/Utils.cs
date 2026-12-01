using System;
using System.Reflection;
using EB.Director.Serialization;
using UnityEngine;

namespace EB.Director
{
	// Token: 0x020003BD RID: 957
	public static class Utils
	{
		// Token: 0x060017A3 RID: 6051 RVA: 0x00063F08 File Offset: 0x00062108
		public static bool HasGroupInput(GroupType type)
		{
			switch (type)
			{
			case GroupType.Actor:
			case GroupType.Camera:
			case GroupType.ImageEffect:
				return true;
			}
			return false;
		}

		// Token: 0x060017A4 RID: 6052 RVA: 0x00063F3C File Offset: 0x0006213C
		public static bool HasBlendMode(TrackType type)
		{
			switch (type)
			{
			case TrackType.Event:
			case TrackType.EnableComponent:
				return false;
			}
			return true;
		}

		// Token: 0x060017A5 RID: 6053 RVA: 0x00063F6C File Offset: 0x0006216C
		private static void SetValue(FieldInfo field, object instance, object value)
		{
			try
			{
				field.SetValue(instance, value);
			}
			catch
			{
			}
		}

		// Token: 0x060017A6 RID: 6054 RVA: 0x00063FA8 File Offset: 0x000621A8
		public static void ApplyVariable(VariableType type, FieldInfo field, object instance, float blend, KeyFrame from, KeyFrame to)
		{
			switch (type)
			{
			case VariableType.Float:
				Utils.SetValue(field, instance, Mathf.Lerp(from.FloatValue, to.FloatValue, blend));
				break;
			case VariableType.Vector2:
				Utils.SetValue(field, instance, Vector2.Lerp(from.Vector2Value, to.Vector2Value, blend));
				break;
			case VariableType.Vector3:
				Utils.SetValue(field, instance, Vector3.Lerp(from.Vector3Value, to.Vector3Value, blend));
				break;
			case VariableType.Vector4:
				Utils.SetValue(field, instance, Vector4.Lerp(from.Vector4Value, to.Vector4Value, blend));
				break;
			case VariableType.Color:
				Utils.SetValue(field, instance, Color.Lerp(from.ColorValue, to.ColorValue, blend));
				break;
			}
		}

		// Token: 0x060017A7 RID: 6055 RVA: 0x00064094 File Offset: 0x00062294
		public static VariableType GetVariableType(FieldInfo field)
		{
			if (field != null)
			{
				if (field.FieldType == typeof(float))
				{
					return VariableType.Float;
				}
				if (field.FieldType == typeof(Vector2))
				{
					return VariableType.Vector2;
				}
				if (field.FieldType == typeof(Vector3))
				{
					return VariableType.Vector3;
				}
				if (field.FieldType == typeof(Vector4))
				{
					return VariableType.Vector4;
				}
				if (field.FieldType == typeof(Color))
				{
					return VariableType.Color;
				}
			}
			return VariableType.None;
		}

		// Token: 0x060017A8 RID: 6056 RVA: 0x0006411C File Offset: 0x0006231C
		public static Type GetType(string name)
		{
			return Type.GetType(name, false);
		}
	}
}
