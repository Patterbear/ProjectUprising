using System;
using System.Diagnostics;
using System.Reflection;
using UnityEngine;

// Token: 0x02000144 RID: 324
[Serializable]
public class PropertyReference
{
	// Token: 0x06000B80 RID: 2944 RVA: 0x00066120 File Offset: 0x00064320
	public PropertyReference()
	{
	}

	// Token: 0x06000B81 RID: 2945 RVA: 0x00066128 File Offset: 0x00064328
	public PropertyReference(Component target, string fieldName)
	{
		this.mTarget = target;
		this.mName = fieldName;
	}

	// Token: 0x1700012C RID: 300
	// (get) Token: 0x06000B83 RID: 2947 RVA: 0x00066154 File Offset: 0x00064354
	// (set) Token: 0x06000B84 RID: 2948 RVA: 0x0006615C File Offset: 0x0006435C
	public Component target
	{
		get
		{
			return this.mTarget;
		}
		set
		{
			this.mTarget = value;
			this.mProperty = null;
			this.mField = null;
		}
	}

	// Token: 0x1700012D RID: 301
	// (get) Token: 0x06000B85 RID: 2949 RVA: 0x00066174 File Offset: 0x00064374
	// (set) Token: 0x06000B86 RID: 2950 RVA: 0x0006617C File Offset: 0x0006437C
	public string name
	{
		get
		{
			return this.mName;
		}
		set
		{
			this.mName = value;
			this.mProperty = null;
			this.mField = null;
		}
	}

	// Token: 0x1700012E RID: 302
	// (get) Token: 0x06000B87 RID: 2951 RVA: 0x00066194 File Offset: 0x00064394
	public bool isValid
	{
		get
		{
			return this.mTarget != null && !string.IsNullOrEmpty(this.mName);
		}
	}

	// Token: 0x1700012F RID: 303
	// (get) Token: 0x06000B88 RID: 2952 RVA: 0x000661C4 File Offset: 0x000643C4
	public bool isEnabled
	{
		get
		{
			if (this.mTarget == null)
			{
				return false;
			}
			MonoBehaviour monoBehaviour = this.mTarget as MonoBehaviour;
			return monoBehaviour == null || monoBehaviour.enabled;
		}
	}

	// Token: 0x06000B89 RID: 2953 RVA: 0x00066208 File Offset: 0x00064408
	public Type GetPropertyType()
	{
		if (this.mProperty == null && this.mField == null && this.isValid)
		{
			this.Cache();
		}
		if (this.mProperty != null)
		{
			return this.mProperty.PropertyType;
		}
		if (this.mField != null)
		{
			return this.mField.FieldType;
		}
		return typeof(void);
	}

	// Token: 0x06000B8A RID: 2954 RVA: 0x00066278 File Offset: 0x00064478
	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return !this.isValid;
		}
		if (obj is PropertyReference)
		{
			PropertyReference propertyReference = obj as PropertyReference;
			return this.mTarget == propertyReference.mTarget && string.Equals(this.mName, propertyReference.mName);
		}
		return false;
	}

	// Token: 0x06000B8B RID: 2955 RVA: 0x000662D4 File Offset: 0x000644D4
	public override int GetHashCode()
	{
		return PropertyReference.s_Hash;
	}

	// Token: 0x06000B8C RID: 2956 RVA: 0x000662DC File Offset: 0x000644DC
	public void Set(Component target, string methodName)
	{
		this.mTarget = target;
		this.mName = methodName;
	}

	// Token: 0x06000B8D RID: 2957 RVA: 0x000662EC File Offset: 0x000644EC
	public void Clear()
	{
		this.mTarget = null;
		this.mName = null;
	}

	// Token: 0x06000B8E RID: 2958 RVA: 0x000662FC File Offset: 0x000644FC
	public void Reset()
	{
		this.mField = null;
		this.mProperty = null;
	}

	// Token: 0x06000B8F RID: 2959 RVA: 0x0006630C File Offset: 0x0006450C
	public override string ToString()
	{
		return PropertyReference.ToString(this.mTarget, this.name);
	}

	// Token: 0x06000B90 RID: 2960 RVA: 0x00066320 File Offset: 0x00064520
	public static string ToString(Component comp, string property)
	{
		if (!(comp != null))
		{
			return null;
		}
		string text = comp.GetType().ToString();
		int num = text.LastIndexOf('.');
		if (num > 0)
		{
			text = text.Substring(num + 1);
		}
		if (!string.IsNullOrEmpty(property))
		{
			return text + "." + property;
		}
		return text + ".[property]";
	}

	// Token: 0x06000B91 RID: 2961 RVA: 0x00066384 File Offset: 0x00064584
	[DebuggerHidden]
	[DebuggerStepThrough]
	public object Get()
	{
		if (this.mProperty == null && this.mField == null && this.isValid)
		{
			this.Cache();
		}
		if (this.mProperty != null)
		{
			if (this.mProperty.CanRead)
			{
				return this.mProperty.GetValue(this.mTarget, null);
			}
		}
		else if (this.mField != null)
		{
			return this.mField.GetValue(this.mTarget);
		}
		return null;
	}

	// Token: 0x06000B92 RID: 2962 RVA: 0x0006640C File Offset: 0x0006460C
	[DebuggerStepThrough]
	[DebuggerHidden]
	public bool Set(object value)
	{
		if (this.mProperty == null && this.mField == null && this.isValid)
		{
			this.Cache();
		}
		if (this.mProperty == null && this.mField == null)
		{
			return false;
		}
		if (value == null)
		{
			try
			{
				if (this.mProperty == null)
				{
					this.mField.SetValue(this.mTarget, null);
					return true;
				}
				if (this.mProperty.CanWrite)
				{
					this.mProperty.SetValue(this.mTarget, null, null);
					return true;
				}
			}
			catch (Exception)
			{
				return false;
			}
		}
		if (!this.Convert(ref value))
		{
			if (Application.isPlaying)
			{
				Debug.LogError(string.Concat(new object[]
				{
					"Unable to convert ",
					value.GetType(),
					" to ",
					this.GetPropertyType()
				}));
			}
		}
		else
		{
			if (this.mField != null)
			{
				this.mField.SetValue(this.mTarget, value);
				return true;
			}
			if (this.mProperty.CanWrite)
			{
				this.mProperty.SetValue(this.mTarget, value, null);
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000B93 RID: 2963 RVA: 0x00066578 File Offset: 0x00064778
	[DebuggerStepThrough]
	[DebuggerHidden]
	private bool Cache()
	{
		if (this.mTarget != null && !string.IsNullOrEmpty(this.mName))
		{
			Type type = this.mTarget.GetType();
			this.mField = type.GetField(this.mName);
			this.mProperty = type.GetProperty(this.mName);
		}
		else
		{
			this.mField = null;
			this.mProperty = null;
		}
		return this.mField != null || this.mProperty != null;
	}

	// Token: 0x06000B94 RID: 2964 RVA: 0x00066604 File Offset: 0x00064804
	private bool Convert(ref object value)
	{
		if (this.mTarget == null)
		{
			return false;
		}
		Type propertyType = this.GetPropertyType();
		Type from;
		if (value == null)
		{
			if (!propertyType.IsClass)
			{
				return false;
			}
			from = propertyType;
		}
		else
		{
			from = value.GetType();
		}
		return PropertyReference.Convert(ref value, from, propertyType);
	}

	// Token: 0x06000B95 RID: 2965 RVA: 0x00066658 File Offset: 0x00064858
	public static bool Convert(Type from, Type to)
	{
		object obj = null;
		return PropertyReference.Convert(ref obj, from, to);
	}

	// Token: 0x06000B96 RID: 2966 RVA: 0x00066670 File Offset: 0x00064870
	public static bool Convert(object value, Type to)
	{
		if (value == null)
		{
			value = null;
			return PropertyReference.Convert(ref value, to, to);
		}
		return PropertyReference.Convert(ref value, value.GetType(), to);
	}

	// Token: 0x06000B97 RID: 2967 RVA: 0x00066694 File Offset: 0x00064894
	public static bool Convert(ref object value, Type from, Type to)
	{
		if (to.IsAssignableFrom(from))
		{
			return true;
		}
		if (to == typeof(string))
		{
			value = ((value == null) ? "null" : value.ToString());
			return true;
		}
		if (value == null)
		{
			return false;
		}
		float num2;
		if (to == typeof(int))
		{
			if (from == typeof(string))
			{
				int num;
				if (int.TryParse((string)value, out num))
				{
					value = num;
					return true;
				}
			}
			else if (from == typeof(float))
			{
				value = Mathf.RoundToInt((float)value);
				return true;
			}
		}
		else if (to == typeof(float) && from == typeof(string) && float.TryParse((string)value, out num2))
		{
			value = num2;
			return true;
		}
		return false;
	}

	// Token: 0x04000929 RID: 2345
	[SerializeField]
	private Component mTarget;

	// Token: 0x0400092A RID: 2346
	[SerializeField]
	private string mName;

	// Token: 0x0400092B RID: 2347
	private FieldInfo mField;

	// Token: 0x0400092C RID: 2348
	private PropertyInfo mProperty;

	// Token: 0x0400092D RID: 2349
	private static int s_Hash = "PropertyBinding".GetHashCode();
}
