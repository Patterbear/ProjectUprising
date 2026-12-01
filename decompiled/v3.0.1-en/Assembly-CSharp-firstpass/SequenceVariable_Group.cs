using System;
using System.Collections;
using System.Collections.Generic;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200044B RID: 1099
[MenuItem(Path = "Variables/Group", VariableType = typeof(GameObject))]
public class SequenceVariable_Group : Variable
{
	// Token: 0x170002EF RID: 751
	// (get) Token: 0x06001ABC RID: 6844 RVA: 0x00073074 File Offset: 0x00071274
	// (set) Token: 0x06001ABD RID: 6845 RVA: 0x00073084 File Offset: 0x00071284
	public override object Value
	{
		get
		{
			return this._items.ToArray();
		}
		set
		{
			if (value != null)
			{
				if (value is IEnumerable)
				{
					IEnumerable enumerable = (IEnumerable)value;
					foreach (object item in enumerable)
					{
						this._items.Add(item);
					}
				}
				else
				{
					this._items.Add(value);
				}
			}
			else
			{
				this._items.Clear();
			}
		}
	}

	// Token: 0x04001238 RID: 4664
	private List<object> _items = new List<object>();
}
