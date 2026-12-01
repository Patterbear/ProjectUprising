using System;
using System.Collections.Generic;

// Token: 0x0200047F RID: 1151
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public class ParameterAttribute : Attribute
{
	// Token: 0x060024FC RID: 9468 RVA: 0x000DFB70 File Offset: 0x000DDD70
	public ParameterAttribute(string name, string category = "")
	{
		this.Name = name;
		this.Category = category;
	}

	// Token: 0x17000525 RID: 1317
	// (get) Token: 0x060024FD RID: 9469 RVA: 0x000DFB88 File Offset: 0x000DDD88
	// (set) Token: 0x060024FE RID: 9470 RVA: 0x000DFB90 File Offset: 0x000DDD90
	public string Name { get; set; }

	// Token: 0x17000526 RID: 1318
	// (get) Token: 0x060024FF RID: 9471 RVA: 0x000DFB9C File Offset: 0x000DDD9C
	// (set) Token: 0x06002500 RID: 9472 RVA: 0x000DFBA4 File Offset: 0x000DDDA4
	public string Category { get; set; }

	// Token: 0x17000527 RID: 1319
	// (get) Token: 0x06002501 RID: 9473 RVA: 0x000DFBB0 File Offset: 0x000DDDB0
	// (set) Token: 0x06002502 RID: 9474 RVA: 0x000DFBB8 File Offset: 0x000DDDB8
	public List<string> FormulaVariables { get; set; }
}
