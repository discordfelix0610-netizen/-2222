using System;
using System.Collections.Generic;
using System.IO;
using SDG.Unturned;
using UnityEngine;

namespace Unturned_IMW
{
	// Token: 0x02000024 RID: 36
	internal class Test : global::UnityEngine.MonoBehaviour
	{
		// Token: 0x060000FA RID: 250 RVA: 0x0000F96C File Offset: 0x0000DB6C
		private void Start()
		{
			global::SDG.Unturned.Zombie zombie = global::UnityEngine.Object.FindObjectOfType<global::SDG.Unturned.Zombie>();
			if (zombie != null)
			{
				this.SaveZombieBonesToFile(zombie);
			}
		}

		// Token: 0x060000FB RID: 251 RVA: 0x0000F990 File Offset: 0x0000DB90
		public void SaveZombieBonesToFile(global::SDG.Unturned.Zombie zombie)
		{
			if (zombie == null)
			{
				global::UnityEngine.Debug.LogError("ZOMBIE IS NULL, CHE TY EBAN?");
				return;
			}
			string text = global::System.IO.Path.Combine(global::UnityEngine.Application.dataPath, "ZOMBIE_BONES_INFO.txt");
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			list.Add("╔════════════════════════════════════════════════╗");
			list.Add("║           ZOMBIE BONES INFORMATION            ║");
			list.Add("╚════════════════════════════════════════════════╝");
			list.Add("");
			list.Add("ZOMBIE NAME: " + zombie.name);
			list.Add(string.Format("SAVED AT: {0:yyyy-MM-dd HH:mm:ss}", global::System.DateTime.Now));
			list.Add(string.Format("POSITION: {0}", zombie.transform.position));
			list.Add("");
			global::UnityEngine.SkinnedMeshRenderer componentInChildren = zombie.GetComponentInChildren<global::UnityEngine.SkinnedMeshRenderer>();
			if (componentInChildren != null)
			{
				list.Add("=== SKINNED MESH RENDERER BONES ===");
				list.Add(string.Format("Total bones: {0}", componentInChildren.bones.Length));
				list.Add("");
				for (int i = 0; i < componentInChildren.bones.Length; i++)
				{
					global::UnityEngine.Transform transform = componentInChildren.bones[i];
					if (transform != null)
					{
						string str = (transform.parent != null) ? transform.parent.name : "NO PARENT";
						list.Add(string.Format("[{0:000}] {1}", i, transform.name));
						list.Add("     Parent: " + str);
						list.Add(string.Format("     Position: {0}", transform.position));
						list.Add("");
					}
				}
			}
			else
			{
				list.Add("=== NO SKINNED MESH RENDERER FOUND ===");
				list.Add("");
			}
			global::UnityEngine.Animator component = zombie.GetComponent<global::UnityEngine.Animator>();
			if (component != null)
			{
				list.Add("=== ANIMATOR HUMAN BONES ===");
				foreach (object obj in global::System.Enum.GetValues(typeof(global::UnityEngine.HumanBodyBones)))
				{
					global::UnityEngine.HumanBodyBones humanBodyBones = (global::UnityEngine.HumanBodyBones)obj;
					if (humanBodyBones != 0x37)
					{
						global::UnityEngine.Transform boneTransform = component.GetBoneTransform(humanBodyBones);
						if (boneTransform != null)
						{
							list.Add(string.Format("{0,-20} -> {1}", humanBodyBones, boneTransform.name));
						}
					}
				}
				list.Add("");
			}
			list.Add("=== COMPLETE HIERARCHY ===");
			this.CollectAllChildren(zombie.transform, "", 0, list);
			try
			{
				global::System.IO.File.WriteAllLines(text, list.ToArray());
				global::UnityEngine.Debug.Log("✅ ВСЕ КОСТИ ЗОМБИ ЗАПИСАНЫ В ФАЙЛ: " + text);
				global::UnityEngine.Debug.Log(string.Format("\ud83d\udcca Всего строк: {0}", list.Count));
			}
			catch (global::System.Exception ex)
			{
				global::UnityEngine.Debug.LogError("❌ ОШИБКА ЗАПИСИ: " + ex.Message);
			}
		}

		// Token: 0x060000FC RID: 252 RVA: 0x0000FC8C File Offset: 0x0000DE8C
		private void CollectAllChildren(global::UnityEngine.Transform current, string prefix, int depth, global::System.Collections.Generic.List<string> lines)
		{
			if (current == null)
			{
				return;
			}
			string text = new string(' ', depth * 2) + prefix + current.name;
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			if (current.GetComponent<global::UnityEngine.SkinnedMeshRenderer>())
			{
				list.Add("SkinnedMeshRenderer");
			}
			if (current.GetComponent<global::UnityEngine.Renderer>())
			{
				list.Add("Renderer");
			}
			if (current.GetComponent<global::UnityEngine.Collider>())
			{
				list.Add("Collider");
			}
			if (list.Count > 0)
			{
				text = text + " [" + string.Join(", ", list) + "]";
			}
			lines.Add(text);
			for (int i = 0; i < current.childCount; i++)
			{
				global::UnityEngine.Transform child = current.GetChild(i);
				string prefix2 = (i == current.childCount - 1) ? "└── " : "├── ";
				this.CollectAllChildren(child, prefix2, depth + 1, lines);
			}
		}

		// Token: 0x060000FD RID: 253 RVA: 0x0000FD75 File Offset: 0x0000DF75
		public Test()
		{
		}
	}
}
