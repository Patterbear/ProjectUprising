using System;
using System.Collections.Generic;
using Pathfinding.Serialization.JsonFx;
using UnityEngine;

namespace Pathfinding.Serialization
{
	// Token: 0x0200003C RID: 60
	public class UnityObjectConverter : JsonConverter
	{
		// Token: 0x06000301 RID: 769 RVA: 0x000169F8 File Offset: 0x00014BF8
		public override bool CanConvert(Type type)
		{
			return typeof(UnityEngine.Object).IsAssignableFrom(type);
		}

		// Token: 0x06000302 RID: 770 RVA: 0x00016A0C File Offset: 0x00014C0C
		public override object ReadJson(Type objectType, Dictionary<string, object> values)
		{
			if (values == null)
			{
				return null;
			}
			string text = (string)values["Name"];
			string text2 = (string)values["Type"];
			Type type = Type.GetType(text2);
			if (type == null)
			{
				Debug.LogError("Could not find type '" + text2 + "'. Cannot deserialize Unity reference");
				return null;
			}
			if (values.ContainsKey("GUID"))
			{
				string b = (string)values["GUID"];
				UnityReferenceHelper[] array = UnityEngine.Object.FindObjectsOfType(typeof(UnityReferenceHelper)) as UnityReferenceHelper[];
				int i = 0;
				while (i < array.Length)
				{
					if (array[i].GetGUID() == b)
					{
						if (type == typeof(GameObject))
						{
							return array[i].gameObject;
						}
						return array[i].GetComponent(type);
					}
					else
					{
						i++;
					}
				}
			}
			UnityEngine.Object[] array2 = Resources.LoadAll(text, type);
			for (int j = 0; j < array2.Length; j++)
			{
				if (array2[j].name == text || array2.Length == 1)
				{
					return array2[j];
				}
			}
			return null;
		}

		// Token: 0x06000303 RID: 771 RVA: 0x00016B3C File Offset: 0x00014D3C
		public override Dictionary<string, object> WriteJson(Type type, object value)
		{
			UnityEngine.Object @object = (UnityEngine.Object)value;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("InstanceID", @object.GetInstanceID());
			dictionary.Add("Name", @object.name);
			dictionary.Add("Type", @object.GetType().AssemblyQualifiedName);
			Component component = value as Component;
			GameObject gameObject = value as GameObject;
			if (component != null || gameObject != null)
			{
				if (component != null && gameObject == null)
				{
					gameObject = component.gameObject;
				}
				UnityReferenceHelper unityReferenceHelper = gameObject.GetComponent<UnityReferenceHelper>();
				if (unityReferenceHelper == null)
				{
					Debug.Log("Adding UnityReferenceHelper to Unity Reference '" + @object.name + "'");
					unityReferenceHelper = gameObject.AddComponent<UnityReferenceHelper>();
				}
				unityReferenceHelper.Reset();
				dictionary.Add("GUID", unityReferenceHelper.GetGUID());
			}
			return dictionary;
		}
	}
}
