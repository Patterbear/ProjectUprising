using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using UnityEngine;

// Token: 0x0200045C RID: 1116
public class LeveledAttribute<T>
{
	// Token: 0x06002406 RID: 9222 RVA: 0x000DA60C File Offset: 0x000D880C
	public LeveledAttribute(T defaultValue)
	{
		this._values = new List<T>(1);
		this._defaultValue = defaultValue;
	}

	// Token: 0x06002407 RID: 9223 RVA: 0x000DA628 File Offset: 0x000D8828
	public LeveledAttribute(string sourceString, T defaultValue) : this(defaultValue)
	{
		this.SetValues(sourceString);
	}

	// Token: 0x06002408 RID: 9224 RVA: 0x000DA638 File Offset: 0x000D8838
	public void SetValues(string sourceString)
	{
		if (sourceString != null && sourceString.Length > 0)
		{
			try
			{
				Type typeFromHandle = typeof(T);
				Type[] types = new Type[]
				{
					typeof(string)
				};
				MethodInfo method = typeFromHandle.GetMethod("Parse", types);
				string[] array = sourceString.Split(new char[]
				{
					','
				});
				if (array.Length > 0)
				{
					this._values.Capacity = array.Length;
					this._values.Clear();
					foreach (string text in array)
					{
						object[] parameters = new object[]
						{
							text
						};
						T item = (T)((object)method.Invoke(null, parameters));
						this._values.Add(item);
					}
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}
	}

	// Token: 0x1700050F RID: 1295
	public T this[int level]
	{
		get
		{
			int num = level - 1;
			if (this._values == null)
			{
				return this._defaultValue;
			}
			if (num >= 0 && num < this._values.Count)
			{
				return this._values[num];
			}
			if (this._values.Count > 0)
			{
				return this._values[this._values.Count - 1];
			}
			return this._defaultValue;
		}
	}

	// Token: 0x0600240A RID: 9226 RVA: 0x000DA7AC File Offset: 0x000D89AC
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (this._values != null && this._values.Count > 0)
		{
			foreach (T t in this._values)
			{
				stringBuilder.Append(t);
				stringBuilder.Append(',');
			}
			stringBuilder.Length--;
		}
		else
		{
			stringBuilder.Append(this._defaultValue);
		}
		return stringBuilder.ToString();
	}

	// Token: 0x04002FF8 RID: 12280
	private const char Separator = ',';

	// Token: 0x04002FF9 RID: 12281
	private List<T> _values;

	// Token: 0x04002FFA RID: 12282
	private T _defaultValue;
}
