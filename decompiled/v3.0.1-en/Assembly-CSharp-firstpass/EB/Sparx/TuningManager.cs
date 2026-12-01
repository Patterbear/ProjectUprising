using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020005C3 RID: 1475
	public class TuningManager : SubSystem
	{
		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x060028A9 RID: 10409 RVA: 0x000A59B8 File Offset: 0x000A3BB8
		public override int Version
		{
			get
			{
				return TuningManager.TuningAPIVersion;
			}
		}

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x060028AA RID: 10410 RVA: 0x000A59C0 File Offset: 0x000A3BC0
		public override string Name
		{
			get
			{
				return "tuning";
			}
		}

		// Token: 0x060028AB RID: 10411 RVA: 0x000A59C8 File Offset: 0x000A3BC8
		public override void Initialize(Config config)
		{
		}

		// Token: 0x060028AC RID: 10412 RVA: 0x000A59CC File Offset: 0x000A3BCC
		public override void Connect()
		{
			ArrayList arrayList = Dot.Array("tuning", base.Hub.LoginManager.LoginData, null);
			if (arrayList != null)
			{
				this.OnRefresh(string.Empty, arrayList);
			}
			else
			{
				this.Refresh();
			}
		}

		// Token: 0x060028AD RID: 10413 RVA: 0x000A5A14 File Offset: 0x000A3C14
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x060028AE RID: 10414 RVA: 0x000A5A18 File Offset: 0x000A3C18
		public void Refresh()
		{
			Request request = base.Hub.ApiEndPoint.Get("/tuning");
			base.Hub.ApiEndPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful)
				{
					this.OnRefresh(string.Empty, res.arrayList);
				}
				else
				{
					this.OnRefresh(res.localizedError, null);
				}
			});
		}

		// Token: 0x060028AF RID: 10415 RVA: 0x000A5A5C File Offset: 0x000A3C5C
		private void OnRefresh(string error, ArrayList data)
		{
			if (!string.IsNullOrEmpty(error))
			{
				base.FatalError(error);
				return;
			}
			base.State = SubSystemState.Connected;
			this._data.Clear();
			foreach (object obj in data)
			{
				Hashtable source = (Hashtable)obj;
				Dot.DeepCopy(source, this._data);
			}
			Debug.Log("Got data: " + JSON.Stringify(this._data), new object[0]);
		}

		// Token: 0x060028B0 RID: 10416 RVA: 0x000A5B14 File Offset: 0x000A3D14
		public void Apply(object instance, FieldInfo field, string name)
		{
			if (field.FieldType.IsPrimitive || field.FieldType == typeof(string))
			{
				object obj = Dot.Find(name, this._data);
				if (obj != null)
				{
					obj = Convert.ChangeType(obj, field.FieldType);
					if (obj != null)
					{
						field.SetValue(instance, obj);
					}
				}
			}
			else if (field.FieldType.IsEnum)
			{
				object obj2 = Dot.Find(name, this._data);
				if (obj2 != null)
				{
					obj2 = Enum.Parse(field.FieldType, obj2.ToString(), true);
					if (obj2 != null)
					{
						field.SetValue(instance, obj2);
					}
				}
			}
			else if (field.FieldType == typeof(Color))
			{
				Hashtable obj3 = Dot.Find(name, this._data) as Hashtable;
				Color color = (Color)field.GetValue(instance);
				int defaultValue = Mathf.RoundToInt(color.r * 255f);
				color.r = (float)Dot.Integer("r", obj3, defaultValue) / 255f;
				defaultValue = Mathf.RoundToInt(color.g * 255f);
				color.g = (float)Dot.Integer("g", obj3, defaultValue) / 255f;
				defaultValue = Mathf.RoundToInt(color.b * 255f);
				color.b = (float)Dot.Integer("b", obj3, defaultValue) / 255f;
				defaultValue = Mathf.RoundToInt(color.a * 255f);
				color.a = (float)Dot.Integer("a", obj3, defaultValue) / 255f;
				field.SetValue(instance, color);
			}
			else if (field.FieldType == typeof(Hashtable))
			{
				Hashtable hashtable = (Hashtable)field.GetValue(instance);
				if (hashtable != null)
				{
					foreach (object obj4 in hashtable.Keys)
					{
						string text = (string)obj4;
						string name2 = name + '.' + text;
						object obj5 = Dot.Find(name2, this._data);
						if (obj5 != null)
						{
							object obj6 = hashtable[text];
							if (obj6 != null)
							{
								if (obj6.GetType() == typeof(string))
								{
									hashtable[text] = obj5.ToString();
								}
								else if (obj6.GetType().IsPrimitive)
								{
									obj5 = Convert.ChangeType(obj5, obj6.GetType());
									if (obj5 != null)
									{
										hashtable[text] = obj5;
									}
								}
								else
								{
									this.Apply(obj6, name2);
								}
							}
						}
					}
				}
			}
			else if (field.FieldType.IsArray || field.FieldType.IsSubclassOf(typeof(IList)))
			{
				IList list = (IList)field.GetValue(instance);
				if (list != null)
				{
					for (int i = 0; i < list.Count; i++)
					{
						string name3 = name + '.' + i;
						object obj7 = Dot.Find(name3, this._data);
						if (obj7 != null)
						{
							object obj8 = list[i];
							if (obj8 != null)
							{
								if (obj8.GetType() == typeof(string))
								{
									list[i] = obj7.ToString();
								}
								else if (obj8.GetType().IsPrimitive)
								{
									obj7 = Convert.ChangeType(obj7, obj8.GetType());
									if (obj7 != null)
									{
										list[i] = obj7;
									}
								}
								else
								{
									this.Apply(obj8, name3);
								}
							}
						}
					}
				}
			}
			else if (field.FieldType.IsClass)
			{
				Serialization.CachedClassInfo classInfo = Serialization.GetClassInfo(field.FieldType);
				if (classInfo != null)
				{
					object value = field.GetValue(instance);
					if (value != null)
					{
						this.Apply(value, name + "." + StringUtil.SafeKey(field.Name));
					}
				}
			}
			else if (instance != null)
			{
				Serialization.CachedClassInfo classInfo2 = Serialization.GetClassInfo(instance.GetType());
				if (classInfo2 != null)
				{
					this.Apply(instance, name);
				}
			}
		}

		// Token: 0x060028B1 RID: 10417 RVA: 0x000A5F88 File Offset: 0x000A4188
		public void Apply(object instance, string name)
		{
			if (instance == null)
			{
				return;
			}
			Serialization.CachedClassInfo classInfo = Serialization.GetClassInfo(instance.GetType());
			if (classInfo != null)
			{
				foreach (KeyValuePair<string, FieldInfo> keyValuePair in classInfo.fields)
				{
					string name2 = name + "." + StringUtil.SafeKey(keyValuePair.Key);
					this.Apply(instance, keyValuePair.Value, name2);
				}
			}
		}

		// Token: 0x060028B2 RID: 10418 RVA: 0x000A6028 File Offset: 0x000A4228
		public string GetString(string name, string defaultValue)
		{
			return Dot.String(name, this._data, defaultValue);
		}

		// Token: 0x060028B3 RID: 10419 RVA: 0x000A6038 File Offset: 0x000A4238
		public int GetInt(string name, int defaultValue)
		{
			return Dot.Integer(name, this._data, defaultValue);
		}

		// Token: 0x060028B4 RID: 10420 RVA: 0x000A6048 File Offset: 0x000A4248
		public bool GetBool(string name, bool defaultValue)
		{
			return Dot.Bool(name, this._data, defaultValue);
		}

		// Token: 0x060028B5 RID: 10421 RVA: 0x000A6058 File Offset: 0x000A4258
		public float GetFloat(string name, float defaultValue)
		{
			return Dot.Single(name, this._data, defaultValue);
		}

		// Token: 0x040018F6 RID: 6390
		private Hashtable _data = new Hashtable();

		// Token: 0x040018F7 RID: 6391
		public static readonly int TuningAPIVersion = 2;
	}
}
