using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x0200006B RID: 107
public class TabBase
{
	// Token: 0x0600021E RID: 542 RVA: 0x00020540 File Offset: 0x0001E740
	public void DeD0p0pRhuOjdJXeuYy7JR9nF(int index)
	{
		Rect rect;
		rect..ctor(CheatUI.MainCheatWindowRect.x + 10f, CheatUI.MainCheatWindowRect.y + 85f + (float)(index * 20), 120f, 20f);
		bool flag = Input.GetMouseButtonDown(0) && rect.Contains(Event.current.mousePosition);
		if (flag)
		{
			CheatUI.TempObject = null;
			CheatUI.NextTab = this;
		}
		bool flag2 = Event.current.type != 7;
		if (!flag2)
		{
			bool flag3 = this.DrtyrwaHDe1HiEP195gjp8JWD > 0f;
			if (flag3)
			{
				this.DexGKk7ZLh8dpWM0UED7aLnUY = 1f;
			}
			else
			{
				bool flag4 = rect.Contains(Event.current.mousePosition);
				if (flag4)
				{
					this.DexGKk7ZLh8dpWM0UED7aLnUY += Time.deltaTime * 4f;
				}
				else
				{
					this.DexGKk7ZLh8dpWM0UED7aLnUY -= Time.deltaTime * 8f;
				}
			}
			this.DexGKk7ZLh8dpWM0UED7aLnUY = Mathf.Clamp(this.DexGKk7ZLh8dpWM0UED7aLnUY, 0f, 1f);
			bool flag5 = CheatUI.SelectedTab == this;
			if (flag5)
			{
				this.DrtyrwaHDe1HiEP195gjp8JWD += Time.deltaTime * 3.6f;
			}
			else
			{
				this.DrtyrwaHDe1HiEP195gjp8JWD -= Time.deltaTime * 5f;
			}
			this.DrtyrwaHDe1HiEP195gjp8JWD = Mathf.Clamp(this.DrtyrwaHDe1HiEP195gjp8JWD, 0f, 1f);
		}
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 2f, rect.y - 1f, rect.width - 4f, rect.height + 2f), this.DcWx4iwesGasg87wvNJfABkE0(22, 22, 22), false, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 2f, rect.y, rect.width - 4f, rect.height), this.DcWx4iwesGasg87wvNJfABkE0(24, 24, 24), false, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y, 1f, rect.height), this.DcWx4iwesGasg87wvNJfABkE0(22, 22, 22), false, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + 1f, 1f, rect.height - 2f), this.DcWx4iwesGasg87wvNJfABkE0(24, 24, 24), false, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 2f, rect.y + 1f, 1f, rect.height - 2f), this.DcWx4iwesGasg87wvNJfABkE0(22, 22, 22), false, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x, rect.y + 2f, 1f, rect.height - 4f), this.DcWx4iwesGasg87wvNJfABkE0(24, 24, 24), false, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 2f, rect.y, 1f, rect.height), this.DcWx4iwesGasg87wvNJfABkE0(22, 22, 22), false, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 2f, rect.y + 1f, 1f, rect.height - 2f), this.DcWx4iwesGasg87wvNJfABkE0(24, 24, 24), false, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 1f, rect.y + 1f, 1f, rect.height - 2f), this.DcWx4iwesGasg87wvNJfABkE0(22, 22, 22), false, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 1f, rect.y + 2f, 1f, rect.height - 4f), this.DcWx4iwesGasg87wvNJfABkE0(24, 24, 24), false, 0);
		bool flag6 = this.DrtyrwaHDe1HiEP195gjp8JWD > 0f;
		if (flag6)
		{
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x, rect.y + 4f, 1f, rect.height - 8f), this.DcWx4iwesGasg87wvNJfABkE0(132, 76, 76), false, 0);
		}
		bool flag7 = this.DrtyrwaHDe1HiEP195gjp8JWD > 0.25f;
		if (flag7)
		{
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + 5f, 1f, rect.height - 10f), this.DcWx4iwesGasg87wvNJfABkE0(240, 128, 128), false, 0);
		}
		bool flag8 = this.DrtyrwaHDe1HiEP195gjp8JWD > 0.6f;
		if (flag8)
		{
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 2f, rect.y + 6f, 1f, rect.height - 12f), this.DcWx4iwesGasg87wvNJfABkE0(240, 128, 128), false, 0);
		}
		bool flag9 = this.DrtyrwaHDe1HiEP195gjp8JWD >= 0.95f;
		if (flag9)
		{
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 3f, rect.y + 7f, 1f, rect.height - 14f), this.DcWx4iwesGasg87wvNJfABkE0(132, 76, 76), false, 0);
		}
		GUI.Label(new Rect(rect.x + 30f, rect.y, rect.width - 30f, rect.height), this.GetName(), AssetManager.Dskx9Co0emife3ApgiERLfLNx);
		GUILayout.Space(6f);
	}

	// Token: 0x0600021F RID: 543 RVA: 0x00004DAA File Offset: 0x00002FAA
	public virtual string GetName()
	{
		return "Null";
	}

	// Token: 0x06000220 RID: 544 RVA: 0x00004DB1 File Offset: 0x00002FB1
	public virtual int SortId()
	{
		return -1;
	}

	// Token: 0x06000221 RID: 545 RVA: 0x00004C8F File Offset: 0x00002E8F
	public virtual void DoTab(TabCount tc)
	{
	}

	// Token: 0x06000222 RID: 546 RVA: 0x0000458C File Offset: 0x0000278C
	public virtual TabCount GetTabCounts()
	{
		return TabCount.Two;
	}

	// Token: 0x06000223 RID: 547 RVA: 0x00020B24 File Offset: 0x0001ED24
	public void DASl4VN3xc6lVBv0v4I15gyat(string text)
	{
		Rect rect = GUILayoutUtility.GetRect(-1f, 18f);
		GUI.Label(new Rect(rect.x + 20f, rect.y, rect.width - 20f, rect.height), text, AssetManager.D6ehsH7jIFnkRjB9OhGLkQrXZ);
	}

	// Token: 0x06000225 RID: 549 RVA: 0x00004DD3 File Offset: 0x00002FD3
	[CompilerGenerated]
	private Color32 DcWx4iwesGasg87wvNJfABkE0(byte r, byte g, byte b)
	{
		return new Color32(r, g, b, (byte)(255f * (this.DexGKk7ZLh8dpWM0UED7aLnUY / 2f + this.DrtyrwaHDe1HiEP195gjp8JWD / 2f)));
	}

	// Token: 0x04000248 RID: 584
	public float DexGKk7ZLh8dpWM0UED7aLnUY = 0f;

	// Token: 0x04000249 RID: 585
	public float DrtyrwaHDe1HiEP195gjp8JWD = 0f;
}
