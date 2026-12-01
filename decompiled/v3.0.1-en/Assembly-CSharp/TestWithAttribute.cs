using System;

// Token: 0x020004D3 RID: 1235
[AttributeUsage(AttributeTargets.Class)]
public class TestWithAttribute : Attribute
{
	// Token: 0x0600286A RID: 10346 RVA: 0x000EFB98 File Offset: 0x000EDD98
	public TestWithAttribute(string testClassType)
	{
		this._testClassType = testClassType;
	}

	// Token: 0x0400326D RID: 12909
	public string _testClassType;
}
