using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sequence.Serialization
{
	// Token: 0x02000464 RID: 1124
	[Serializable]
	public class Node : ICloneable
	{
		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06001B1B RID: 6939 RVA: 0x00073E14 File Offset: 0x00072014
		// (set) Token: 0x06001B1C RID: 6940 RVA: 0x00073E24 File Offset: 0x00072024
		public Type RuntimeType
		{
			get
			{
				return Utils.GetTypeFromName(this.runtimeTypeName);
			}
			set
			{
				this.runtimeTypeName = value.Name;
			}
		}

		// Token: 0x06001B1D RID: 6941 RVA: 0x00073E34 File Offset: 0x00072034
		public int GetPropertyCount()
		{
			int num = this.properties.Count;
			foreach (PropertyArray propertyArray in this.propertyArrays)
			{
				num += 1 + propertyArray.items.Count;
			}
			return num;
		}

		// Token: 0x06001B1E RID: 6942 RVA: 0x00073EB0 File Offset: 0x000720B0
		public Property FindByHint(string hint)
		{
			foreach (Property property in this.properties)
			{
				PropertyAttribute propertyAttribute = this.GetPropertyAttribute(property.name);
				if (propertyAttribute != null && propertyAttribute.Hint == hint)
				{
					return property;
				}
			}
			return null;
		}

		// Token: 0x06001B1F RID: 6943 RVA: 0x00073F40 File Offset: 0x00072140
		public PropertyAttribute GetPropertyAttribute(string name)
		{
			try
			{
				return Utils.GetPropertyAttribute(this.RuntimeType, name);
			}
			catch
			{
			}
			return null;
		}

		// Token: 0x06001B20 RID: 6944 RVA: 0x00073F8C File Offset: 0x0007218C
		public Property GetOrAddProperty(string name)
		{
			foreach (Property property in this.properties)
			{
				if (property.name == name)
				{
					return property;
				}
			}
			Property property2 = new Property();
			property2.name = name;
			this.properties.Add(property2);
			return property2;
		}

		// Token: 0x06001B21 RID: 6945 RVA: 0x00074020 File Offset: 0x00072220
		public Property GetProperty(string name)
		{
			foreach (Property property in this.properties)
			{
				if (property.name == name)
				{
					return property;
				}
			}
			return null;
		}

		// Token: 0x06001B22 RID: 6946 RVA: 0x0007409C File Offset: 0x0007229C
		public PropertyArray GetPropertyArray(string name)
		{
			foreach (PropertyArray propertyArray in this.propertyArrays)
			{
				if (propertyArray.name == name)
				{
					return propertyArray;
				}
			}
			return null;
		}

		// Token: 0x06001B23 RID: 6947 RVA: 0x00074118 File Offset: 0x00072318
		public object Clone()
		{
			Node node = (Node)base.MemberwiseClone();
			node.properties = new List<Property>();
			node.propertyArrays = new List<PropertyArray>();
			foreach (Property property in this.properties)
			{
				node.properties.Add((Property)property.Clone());
			}
			foreach (PropertyArray propertyArray in this.propertyArrays)
			{
				node.propertyArrays.Add((PropertyArray)propertyArray.Clone());
			}
			return node;
		}

		// Token: 0x04001279 RID: 4729
		public NodeType nodeType;

		// Token: 0x0400127A RID: 4730
		public string comment = string.Empty;

		// Token: 0x0400127B RID: 4731
		public Rect rect = new Rect(0f, 0f, 100f, 100f);

		// Token: 0x0400127C RID: 4732
		public int id;

		// Token: 0x0400127D RID: 4733
		public string runtimeTypeName = string.Empty;

		// Token: 0x0400127E RID: 4734
		public List<Property> properties = new List<Property>();

		// Token: 0x0400127F RID: 4735
		public List<PropertyArray> propertyArrays = new List<PropertyArray>();
	}
}
