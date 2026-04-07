using System;
using UnityEngine;

// Token: 0x02000069 RID: 105
public struct Tracer
{
	// Token: 0x0600021A RID: 538 RVA: 0x000203EC File Offset: 0x0001E5EC
	public Tracer(Vector3 startPoint, Vector3 endPoint, float deleteProgression, uint tracerIndex)
	{
		this.DgoSfkFGqGO8UhHDvJa2hQwb8 = startPoint;
		this.DLh5C2c47bOuPsvYWufONHoe8 = endPoint;
		this.DnWbr8FkVbXGJhnaRBuZBW8dh = tracerIndex;
		bool useGLTracers = VisualOptions.useGLTracers;
		if (useGLTracers)
		{
			this.D2VWsymoazbSOxolx2LMPyyv6 = null;
			this.D7pHQMgGxnjARFMgbZSeZYp86 = null;
		}
		else
		{
			this.D2VWsymoazbSOxolx2LMPyyv6 = Object.Instantiate<GameObject>(AssetManager.DJRYdwixMFzqkL5407Lf1YVDE);
			this.D2VWsymoazbSOxolx2LMPyyv6.transform.position = Vector3.Lerp(startPoint, endPoint, 0.5f);
			float num = VisualOptions.tracersWidth * 5f;
			this.D2VWsymoazbSOxolx2LMPyyv6.transform.localScale = new Vector3(num, num, Vector3.Distance(startPoint, endPoint) * 5f);
			this.D2VWsymoazbSOxolx2LMPyyv6.transform.LookAt(endPoint);
			this.D2VWsymoazbSOxolx2LMPyyv6.transform.eulerAngles += new Vector3(0f, 0f, 90f);
			this.D2VWsymoazbSOxolx2LMPyyv6.SetActive(!OVPlayer1.DR2MpvGGKvpnioxVVAn10cX4E);
			this.D7pHQMgGxnjARFMgbZSeZYp86 = this.D2VWsymoazbSOxolx2LMPyyv6.GetComponent<MeshRenderer>().material;
			this.D7pHQMgGxnjARFMgbZSeZYp86.color = DWK9DMjzE0wRZcqckpmpdih9e.DfFkPz3sJxYUGNwkPBA6cOEFl("Tracers color");
		}
		this.Dl80LGbBx6a4IipLfk7ArNpOE = deleteProgression;
	}

	// Token: 0x0400023F RID: 575
	public GameObject D2VWsymoazbSOxolx2LMPyyv6;

	// Token: 0x04000240 RID: 576
	public Material D7pHQMgGxnjARFMgbZSeZYp86;

	// Token: 0x04000241 RID: 577
	public Vector3 DgoSfkFGqGO8UhHDvJa2hQwb8;

	// Token: 0x04000242 RID: 578
	public Vector3 DLh5C2c47bOuPsvYWufONHoe8;

	// Token: 0x04000243 RID: 579
	public float Dl80LGbBx6a4IipLfk7ArNpOE;

	// Token: 0x04000244 RID: 580
	public uint DnWbr8FkVbXGJhnaRBuZBW8dh;
}
