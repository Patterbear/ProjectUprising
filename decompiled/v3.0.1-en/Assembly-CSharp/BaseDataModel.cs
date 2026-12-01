using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

// Token: 0x02000373 RID: 883
public abstract class BaseDataModel : ScriptableObject
{
	// Token: 0x06001F5D RID: 8029
	public abstract string GetName();

	// Token: 0x06001F5E RID: 8030
	public abstract void SetName(string newName);

	// Token: 0x06001F5F RID: 8031
	public abstract int GetId();

	// Token: 0x06001F60 RID: 8032
	public abstract void SetId(int id);

	// Token: 0x06001F61 RID: 8033 RVA: 0x000CA518 File Offset: 0x000C8718
	public virtual void OnCreated()
	{
	}

	// Token: 0x06001F62 RID: 8034 RVA: 0x000CA51C File Offset: 0x000C871C
	public virtual void OnDestroyed()
	{
	}

	// Token: 0x1700047E RID: 1150
	// (get) Token: 0x06001F63 RID: 8035 RVA: 0x000CA520 File Offset: 0x000C8720
	// (set) Token: 0x06001F64 RID: 8036 RVA: 0x000CA528 File Offset: 0x000C8728
	public virtual bool NeedSaveDictionaries { get; private set; }

	// Token: 0x1700047F RID: 1151
	// (get) Token: 0x06001F65 RID: 8037 RVA: 0x000CA534 File Offset: 0x000C8734
	// (set) Token: 0x06001F66 RID: 8038 RVA: 0x000CA53C File Offset: 0x000C873C
	public virtual bool IsDirty { get; set; }

	// Token: 0x06001F67 RID: 8039 RVA: 0x000CA548 File Offset: 0x000C8748
	public void SetTrueNeedSaveDictionaries()
	{
		this.NeedSaveDictionaries = true;
	}

	// Token: 0x06001F68 RID: 8040 RVA: 0x000CA554 File Offset: 0x000C8754
	public void SetFalseNeedSaveDictionaries()
	{
		this.NeedSaveDictionaries = false;
	}

	// Token: 0x06001F69 RID: 8041 RVA: 0x000CA560 File Offset: 0x000C8760
	private void OnEnable()
	{
		this.IsDirty = false;
	}

	// Token: 0x06001F6A RID: 8042 RVA: 0x000CA56C File Offset: 0x000C876C
	public virtual void CreateId()
	{
		Guid a;
		do
		{
			a = Guid.NewGuid();
		}
		while (!(a != Guid.Empty));
		this.SetId(a.GetHashCode());
	}

	// Token: 0x17000480 RID: 1152
	// (get) Token: 0x06001F6B RID: 8043 RVA: 0x000CA5A8 File Offset: 0x000C87A8
	public virtual bool ShouldBeExported
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06001F6C RID: 8044 RVA: 0x000CA5AC File Offset: 0x000C87AC
	public virtual OrderedHashtable GetServerData()
	{
		OrderedHashtable orderedHashtable = new OrderedHashtable();
		foreach (FieldInfo fieldInfo in base.GetType().GetFields())
		{
			if (fieldInfo.GetCustomAttributes(typeof(ServerDataAttribute), true).Length > 0)
			{
				object obj = fieldInfo.GetValue(this);
				if (fieldInfo.FieldType == typeof(GenericFormulaValueModel))
				{
					obj = (obj as GenericFormulaValueModel).ToString();
					if (obj == null || string.Empty == obj.ToString())
					{
						Debug.LogError(this.GetName() + "." + fieldInfo.Name + " is empty");
						obj = "0";
					}
				}
				orderedHashtable[fieldInfo.Name] = obj;
			}
		}
		return orderedHashtable;
	}

	// Token: 0x06001F6D RID: 8045 RVA: 0x000CA67C File Offset: 0x000C887C
	public static List<string> GetColumnHeadersForCSV<T>()
	{
		List<string> list = new List<string>();
		list.Add("id");
		foreach (FieldInfo fieldInfo in typeof(T).GetFields())
		{
			if (!fieldInfo.IsStatic && fieldInfo.IsPublic && !fieldInfo.IsLiteral)
			{
				if (!(fieldInfo.Name == "id"))
				{
					if (fieldInfo.FieldType.IsGenericType && fieldInfo.FieldType.GetGenericTypeDefinition() == typeof(List<>) && fieldInfo.GetCustomAttributes(typeof(CSVAttribute), false).Length > 0)
					{
						CSVAttribute csvattribute = (CSVAttribute)fieldInfo.GetCustomAttributes(typeof(CSVAttribute), false)[0];
						if (csvattribute != null)
						{
							for (int j = 0; j < csvattribute.maxListLength; j++)
							{
								list.Add(fieldInfo.Name + "|" + j);
							}
						}
					}
					else
					{
						list.Add(fieldInfo.Name);
					}
				}
			}
		}
		return list;
	}

	// Token: 0x06001F6E RID: 8046 RVA: 0x000CA7B4 File Offset: 0x000C89B4
	public static int SortByName(BaseDataModel model1, BaseDataModel model2)
	{
		if (model1 == null && model2 != null)
		{
			return 1;
		}
		if (model2 == null)
		{
			return -1;
		}
		return model1.GetName().CompareTo(model2.GetName());
	}

	// Token: 0x06001F6F RID: 8047 RVA: 0x000CA7FC File Offset: 0x000C89FC
	public virtual string ConvertCustomFieldToString(Type fieldType, object value)
	{
		Debug.LogError("Can't export type " + fieldType + " to .csv");
		return string.Empty;
	}

	// Token: 0x06001F70 RID: 8048 RVA: 0x000CA818 File Offset: 0x000C8A18
	public virtual bool ConvertCustomFieldFromString(Type fieldType, string value, out object converted)
	{
		converted = null;
		return false;
	}

	// Token: 0x06001F71 RID: 8049 RVA: 0x000CA820 File Offset: 0x000C8A20
	public override string ToString()
	{
		return this.GetName();
	}

	// Token: 0x06001F72 RID: 8050 RVA: 0x000CA828 File Offset: 0x000C8A28
	public virtual void Preload()
	{
	}

	// Token: 0x06001F73 RID: 8051 RVA: 0x000CA82C File Offset: 0x000C8A2C
	public override bool Equals(object obj)
	{
		return obj is BaseDataModel && (BaseDataModel)obj == this;
	}

	// Token: 0x06001F74 RID: 8052 RVA: 0x000CA850 File Offset: 0x000C8A50
	public override int GetHashCode()
	{
		return this.GetId().GetHashCode();
	}

	// Token: 0x06001F75 RID: 8053 RVA: 0x000CA86C File Offset: 0x000C8A6C
	public static bool operator ==(BaseDataModel lhs, BaseDataModel rhs)
	{
		return object.ReferenceEquals(lhs, rhs) || (lhs != null && rhs != null && lhs.GetId() == rhs.GetId());
	}

	// Token: 0x06001F76 RID: 8054 RVA: 0x000CA8A4 File Offset: 0x000C8AA4
	public static bool operator !=(BaseDataModel lhs, BaseDataModel rhs)
	{
		return !(lhs == rhs);
	}
}
