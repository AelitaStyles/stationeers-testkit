// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

#pragma warning disable S101, S1104, S1186, S2094, S2325, S3903 // Stationeers & Harmony API stubs

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Reflection;

public struct PassiveTooltip {
	public string Extended { get; set; }
}

public static class OnServer {
	public static void Interact(Assets.Scripts.Objects.Interactable interactable, int state) {
		if (interactable != null) {
			interactable.State = state;
		}
	}
}

namespace Reagents {
	public enum MachineTier {
		TierOne,
		TierTwo
	}
}

namespace DLC {
	[Flags]
	public enum DLCType {
		None = 0,
		MetallicPaints = 1
	}

	public static class DLCManager {
		public static DLCType GetOwnedDLC() => DLCType.None;
	}
}

namespace Assets.Scripts {
	using Assets.Scripts.Objects;

	public static class Localization {
		public class LocalizationThingDat {
			public string PrefabName;
			public string Description;
		}

		public static Dictionary<int, LocalizationThingDat> ThingLocalized;
		public static Dictionary<int, LocalizationThingDat> FallbackThingsLocalized;
		public static Dictionary<int, string> SlotsName;
		public static Dictionary<int, string> FallbackSlotsName;
	}

	public static class WorldManager {
		public struct RecipeData {
			public string PrefabName;
			public Reagents.MachineTier RecipeTier;
			public Recipe Recipe;
		}

		public static void ClearWorld() { }
		public static void BeforeLoadDataFiles() { }
		public static void AfterLoadDataFiles() { }
	}

	public class GameManager {
		public static GameManager Instance => null;
		public static bool IsBatchMode { get; set; }
		public static bool RunSimulation { get; set; }
		public static int ColorCount => 12;
		public static bool IsValidColor(int index) => false;
		public static ColorSwatch GetColorSwatch(int index) => null;
	}

	public static class KeyManager {
		public static bool GetButton(KeyMap key) => false;
	}

	public enum KeyMap {
		QuantityModifier
	}
}

namespace Assets.Scripts.UI {
	public static class InputPrefabs {
		public static void PopulateList() { }
	}

	public static class Stationpedia {
		public static void Initialize() { }
	}
}

namespace Assets.Scripts.Inventory {
	public sealed class ConstructionPanelStub {
		public bool IsVisible { get; set; }
	}

	public sealed class ActiveHandStub {
		public Assets.Scripts.Objects.Slot Slot { get; set; }
	}

	public sealed class InventoryManager {
		public ActiveHandStub ActiveHand { get; set; }
		public ConstructionPanelStub ConstructionPanel { get; set; }
	}
}

namespace Assets.Scripts.Util {
	internal enum UtilNamespaceStub {
		None
	}

	public class DynamicThingRecipeComparable {
		public Dictionary<Objects.DynamicThing, Objects.Recipe> AllRecipes { get; set; } = new();
		public bool AddRecipeReturnValue { get; set; } = true;
		public List<WorldManager.RecipeData> AddedRecipes { get; } = new();
		public int GenerateRecipeListCalls { get; private set; }

		public bool AddRecipe(WorldManager.RecipeData data, object extra) {
			AddedRecipes.Add(data);
			return AddRecipeReturnValue;
		}

		public void GenerateRecipieList() => GenerateRecipeListCalls++;
	}

	public class ItemRecipeComparable {
		public Dictionary<Objects.Recipe, Objects.Item> AllRecipes { get; set; } = new();
		public bool AddRecipeReturnValue { get; set; } = true;
		public List<WorldManager.RecipeData> AddedRecipes { get; } = new();

		public bool AddRecipe(WorldManager.RecipeData data, object extra) {
			AddedRecipes.Add(data);
			return AddRecipeReturnValue;
		}
	}
}

namespace Assets.Scripts.Objects {
	public class ColorSwatch {
		public UnityEngine.Color Color;
	}

	public class CustomColorState {
		public bool IsSet { get; set; }
		public int Index { get; set; }
	}

	public class StructureSaveData { }

	public class PictureFrameSaveData { }

	public static class Prefab {
		public static event Action OnPrefabsLoaded;
		public static Dictionary<string, Thing> Registered { get; } = new(StringComparer.Ordinal);

		public static void Clear() { }
		public static void RaisePrefabsLoaded() => OnPrefabsLoaded?.Invoke();

		public static T Find<T>(string prefabName) where T : Thing =>
			prefabName != null && Registered.TryGetValue(prefabName, out Thing found) ? found as T : null;
	}

	public class Thing : UnityEngine.MonoBehaviour {
		private static readonly ConcurrentDictionary<long, Thing> Registry = new();

		public long ReferenceId { get; set; }
		public string PrefabName { get; set; } = string.Empty;
		public bool BeingDestroyed { get; set; }
		public bool IsOccluded { get; set; }
		public UnityEngine.GameObject gameObject { get; } = new();
		public List<Slot> Slots { get; set; } = new();
		public List<object> Renderers { get; } = new();
		public List<object> RocketRenderers { get; } = new();
		public CustomColorState CustomColor { get; set; }
		public UnityEngine.Material PaintableMaterial { get; set; }
		public List<UnityEngine.MeshRenderer> MeshRenderers { get; } = new();
		public UnityEngine.MeshFilter MeshFilter { get; set; }

		public static void Register(long referenceId, Thing thing) => Registry[referenceId] = thing;
		public static void Unregister(long referenceId) => Registry.TryRemove(referenceId, out _);

		public static T Find<T>(long referenceId) where T : Thing =>
			Registry.TryGetValue(referenceId, out Thing found) ? found as T : null;

		public T GetComponentInChildren<T>(bool includeInactive = false) where T : class {
			if (typeof(T) == typeof(UnityEngine.MeshFilter)) return MeshFilter as T;
			if (typeof(T) == typeof(UnityEngine.MeshRenderer)) return MeshRenderers.Count > 0 ? MeshRenderers[0] as T : null;
			return null;
		}

		public T[] GetComponentsInChildren<T>(bool includeInactive = false) where T : class {
			if (typeof(T) == typeof(UnityEngine.MeshRenderer)) {
				return MeshRenderers.ToArray() as T[];
			}
			return Array.Empty<T>();
		}

		public sealed class DelayedActionInstance {
			public float Duration { get; set; }
			public string ActionMessage { get; set; }
			public bool IsDisabled { get; set; }
			public bool Failed { get; private set; }
			public List<string> StateMessages { get; } = new();

			public void AppendStateMessage(string message) => StateMessages.Add(message);

			public DelayedActionInstance Fail() {
				Failed = true;
				return this;
			}

			public DelayedActionInstance Fail(string message) {
				Failed = true;
				AppendStateMessage(message);
				return this;
			}

			public DelayedActionInstance Succeed() {
				Failed = false;
				return this;
			}
		}
	}

	public class Structure : Thing { }

	public class DynamicThing : Thing {
		public string Tag { get; set; }
		public Reagents.MachineTier RecipeTier { get; set; }
	}

	public class Item : DynamicThing {
		public float Weight { get; set; }
	}

	public class Recipe {
		public string Label { get; set; }
	}

	public sealed class Slot {
		private readonly DynamicThing _occupant;

		public Slot(DynamicThing occupant = null) {
			_occupant = occupant;
		}

		public DynamicThing Get() => _occupant;
	}

	public sealed class Interactable {
		public int State { get; set; }
	}

	public sealed class InteractableState {
		public string StateName { get; set; }
		public int State { get; set; }
	}

	public sealed class ThingSaveData {
		public List<InteractableState> States { get; set; }
	}
}

namespace Assets.Scripts.Objects.Items {
	public class SprayCan : Thing {
		public UnityEngine.Material PaintMaterial { get; set; }
	}
}

namespace Assets.Scripts.Objects.Electrical {
	public class SimpleFabricatorBase : Assets.Scripts.Objects.Thing {
		public bool Powered { get; set; } = true;
		public bool OnOff { get; set; } = true;
		public bool isActiveAndEnabled { get; set; } = true;
		public bool NeedsValidate { get; set; }
		public int RefreshCount { get; private set; }
		public bool ThrowOnStartCoroutine { get; set; }
		public System.Collections.IEnumerator LastCoroutine { get; private set; }

		public void RefreshDynamicThings() => RefreshCount++;

		public void StartCoroutine(System.Collections.IEnumerator routine) {
			if (ThrowOnStartCoroutine) {
				throw new InvalidOperationException("Simulated inactive GameObject coroutine rejection.");
			}
			LastCoroutine = routine;
		}
	}
}

namespace Assets.Scripts.Serialization {
	public sealed class WorldDirectoryStub {
		public string DirectoryName { get; set; }
	}

	public sealed class WorldSaveStub {
		public WorldDirectoryStub World { get; set; }
	}

	public sealed class XmlSaveLoad {
		public static XmlSaveLoad Instance { get; set; }
		public WorldSaveStub CurrentWorldSave { get; set; }

		public static void LoadWorld() { }
		public static void GetWorldData() { }
	}
}

namespace HarmonyLib {
	public sealed class HarmonyMethod {
		public MethodInfo method { get; }

		public HarmonyMethod(MethodInfo method) {
			this.method = method;
		}

		public HarmonyMethod(Type type, string methodName) {
			method = AccessTools.Method(type, methodName);
		}
	}

	public static class AccessTools {
		public static MethodInfo Method(Type type, string name) {
			if (type == null || string.IsNullOrEmpty(name)) return null;
			return type.GetMethod(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance);
		}
	}

	public sealed class Harmony {
		public List<(MethodBase Target, MethodInfo Prefix, MethodInfo Postfix, MethodInfo Transpiler, MethodInfo Finalizer)> Patches { get; } = new();
		public List<(MethodBase Target, MethodInfo Patch)> Unpatches { get; } = new();
		public Exception ThrowOnPatch { get; set; }

		public void Patch(
			MethodBase original,
			HarmonyMethod prefix = null,
			HarmonyMethod postfix = null,
			HarmonyMethod transpiler = null,
			HarmonyMethod finalizer = null,
			HarmonyMethod ilmanipulator = null
		) {
			if (ThrowOnPatch != null) {
				throw ThrowOnPatch;
			}
			Patches.Add((original, prefix?.method, postfix?.method, transpiler?.method, finalizer?.method));
		}

		public void Unpatch(MethodBase original, MethodInfo patch) {
			Unpatches.Add((original, patch));
		}
	}
}
