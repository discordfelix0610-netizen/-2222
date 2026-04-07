using System;
using UnityEngine;

namespace SystemMetrics
{
	// Token: 0x02000066 RID: 102
	[Component]
	public class StartCoroutines : MonoBehaviour
	{
		// Token: 0x0600024C RID: 588 RVA: 0x00018A50 File Offset: 0x00016C50
		public void Start()
		{
			base.StartCoroutine(SilentCoroutines.UpdateObjects());
		}
	}
}
