using System;
using System.Collections.Generic;

namespace EB.Sequence.Serialization
{
	// Token: 0x02000463 RID: 1123
	[Serializable]
	public class PropertyArray : ICloneable
	{
		// Token: 0x06001B18 RID: 6936 RVA: 0x00073C84 File Offset: 0x00071E84
		public bool Resize(int count)
		{
			bool result = false;
			if (count < this.items.Count)
			{
				this.items.RemoveRange(count, this.items.Count - count);
				result = true;
			}
			else
			{
				while (this.items.Count < count)
				{
					Property property = new Property();
					property.name = string.Format("{0}[{1}]", this.name, this.items.Count);
					property.type = this.type;
					this.items.Add(property);
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06001B19 RID: 6937 RVA: 0x00073D24 File Offset: 0x00071F24
		public object Clone()
		{
			PropertyArray propertyArray = (PropertyArray)base.MemberwiseClone();
			propertyArray.items = new List<Property>();
			foreach (Property property in this.items)
			{
				propertyArray.items.Add((Property)property.Clone());
			}
			return propertyArray;
		}

		// Token: 0x04001276 RID: 4726
		public string name = string.Empty;

		// Token: 0x04001277 RID: 4727
		public PropertyType type;

		// Token: 0x04001278 RID: 4728
		public List<Property> items = new List<Property>();
	}
}
