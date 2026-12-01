using System;

// Token: 0x0200090C RID: 2316
[AttributeUsage(AttributeTargets.Property)]
public class StatAttribute : Attribute
{
	// Token: 0x0600460A RID: 17930 RVA: 0x00168CFC File Offset: 0x00166EFC
	public StatAttribute(eStatType stat, Type parameterType = null)
	{
		this.StatType = stat;
		this.ParameterType = parameterType;
	}

	// Token: 0x17000BAC RID: 2988
	// (get) Token: 0x0600460B RID: 17931 RVA: 0x00168D14 File Offset: 0x00166F14
	public string Name
	{
		get
		{
			if (this._name == null)
			{
				this._name = this.StatType.GetName();
			}
			return this._name;
		}
	}

	// Token: 0x17000BAD RID: 2989
	// (get) Token: 0x0600460C RID: 17932 RVA: 0x00168D44 File Offset: 0x00166F44
	// (set) Token: 0x0600460D RID: 17933 RVA: 0x00168D4C File Offset: 0x00166F4C
	public eStatType StatType { get; set; }

	// Token: 0x17000BAE RID: 2990
	// (get) Token: 0x0600460E RID: 17934 RVA: 0x00168D58 File Offset: 0x00166F58
	// (set) Token: 0x0600460F RID: 17935 RVA: 0x00168D60 File Offset: 0x00166F60
	public bool ReadOnly { get; set; }

	// Token: 0x17000BAF RID: 2991
	// (get) Token: 0x06004610 RID: 17936 RVA: 0x00168D6C File Offset: 0x00166F6C
	// (set) Token: 0x06004611 RID: 17937 RVA: 0x00168D74 File Offset: 0x00166F74
	public Type ParameterType { get; set; }

	// Token: 0x04004B27 RID: 19239
	private string _name;
}
