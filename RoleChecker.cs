using System;

// Token: 0x02000046 RID: 70
public static class RoleChecker
{
	// Token: 0x060001A2 RID: 418 RVA: 0x0001D790 File Offset: 0x0001B990
	public static bool DY0HlZDL3MKbGJpchXEa9Y6SB(this string s)
	{
		string text = s.ToLower();
		foreach (string value in RoleChecker.Role)
		{
			bool flag = text.Contains(value);
			if (flag)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x040001A6 RID: 422
	public static string[] Role = new string[]
	{
		"admin",
		"moder",
		"модер",
		"админ",
		"создатель",
		"owner",
		"владелец"
	};
}
