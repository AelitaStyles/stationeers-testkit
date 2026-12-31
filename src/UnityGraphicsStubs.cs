// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

#pragma warning disable S101, S1104, S1186, S2094, S2325 // UnityEngine graphics stubs

using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering {
	public enum BlendMode {
		Zero = 0,
		One = 1,
		SrcAlpha = 5,
		OneMinusSrcAlpha = 10
	}

	public enum IndexFormat {
		UInt16 = 0,
		UInt32 = 1
	}
}

namespace UnityEngine {
	public enum TextureFormat {
		RGBA32 = 4,
		DXT1 = 10,
		DXT5 = 12
	}

	public enum RenderTextureFormat {
		ARGB32
	}

	public enum RenderTextureReadWrite {
		Default,
		Linear,
		sRGB
	}

	public enum FilterMode {
		Point,
		Bilinear,
		Trilinear
	}

	public enum TextureWrapMode {
		Repeat,
		Clamp
	}

	public enum MeshTopology {
		Triangles = 0
	}

#pragma warning disable S2344 // Matches UnityEngine.MaterialGlobalIlluminationFlags enum name
	[Flags]
	public enum MaterialGlobalIlluminationFlags {
		None = 0,
		RealtimeEmissive = 1,
		EmissiveIsBlack = 4
	}
#pragma warning restore S2344

	public class GameObject : Object {
		public Transform transform { get; } = new();
		public int layer { get; set; }
		public bool activeSelf { get; private set; } = true;
		public List<MeshRenderer> MeshRenderers { get; } = new();
		public MeshFilter MeshFilter { get; set; }

		public GameObject() { }
		public GameObject(string name) { this.name = name; }

		public void SetActive(bool value) => activeSelf = value;

		public T AddComponent<T>() where T : Object, new() {
			T comp = new();
			if (comp is MeshFilter mf) MeshFilter = mf;
			if (comp is MeshRenderer mr) MeshRenderers.Add(mr);
			return comp;
		}

		public T GetComponentInChildren<T>(bool includeInactive = false) where T : class =>
			typeof(T) == typeof(MeshFilter) ? MeshFilter as T : null;

		public T[] GetComponentsInChildren<T>(bool includeInactive = false) where T : class {
			if (typeof(T) == typeof(MeshRenderer) || typeof(T) == typeof(Renderer)) {
				return MeshRenderers.ToArray() as T[];
			}
			if (typeof(T) == typeof(MeshFilter) && MeshFilter != null) {
				return new[] { MeshFilter } as T[];
			}
			return Array.Empty<T>();
		}
	}

	public class Renderer : Object {
		public Material[] sharedMaterials { get; set; } = Array.Empty<Material>();
	}

	public class MeshRenderer : Renderer {
		public bool CastShadows { get; set; } = true;
	}

	public class Shader : Object {
		private static readonly Dictionary<string, int> PropertyIds = new(StringComparer.Ordinal);
		private static int _nextPropertyId = 1;
		public static Dictionary<string, Shader> RegisteredShaders { get; } = new(StringComparer.Ordinal);

		public static int PropertyToID(string name) {
			if (!PropertyIds.TryGetValue(name, out int id)) {
				id = _nextPropertyId++;
				PropertyIds[name] = id;
			}
			return id;
		}

		public static Shader Find(string name) =>
			name != null && RegisteredShaders.TryGetValue(name, out Shader shader) ? shader : null;
	}

	public class Texture : Object {
		public int width { get; set; }
		public int height { get; set; }
		public FilterMode filterMode { get; set; }
		public TextureWrapMode wrapMode { get; set; }
		public int anisoLevel { get; set; }
	}

	public class Texture2D : Texture {
		private Color32[] _pixels;

		public bool isReadable { get; set; }
		public int mipmapCount { get; set; } = 1;
		public bool Applied { get; private set; }
		public bool AppliedMipmaps { get; private set; }
		public bool Compressed { get; private set; }
		public byte[] RawTextureData { get; private set; }

		public Texture2D(int width, int height, TextureFormat format = TextureFormat.RGBA32, bool mipChain = false, bool linear = false) {
			this.width = width;
			this.height = height;
			isReadable = true;
			mipmapCount = mipChain ? 2 : 1;
			_pixels = new Color32[Math.Max(0, width * height)];
		}

		public void LoadRawTextureData(byte[] data) => RawTextureData = data;
		public void Compress(bool highQuality) => Compressed = true;

		public Color32[] GetPixels32(int miplevel = 0) => (Color32[])_pixels.Clone();

		public void SetPixels32(Color32[] colors, int miplevel = 0) {
			_pixels = (Color32[])colors.Clone();
		}

		public void ReadPixels(Rect source, int destX, int destY) { }

		public void Apply(bool updateMipmaps = true, bool makeNoLongerReadable = false) {
			Applied = true;
			AppliedMipmaps = updateMipmaps;
			if (makeNoLongerReadable) {
				isReadable = false;
			}
		}

		public Color32[] InspectPixelsForTest() => _pixels;
	}

	public class RenderTexture : Texture {
		public static RenderTexture active { get; set; }

		public static RenderTexture GetTemporary(
			int width,
			int height,
			int depthBuffer,
			RenderTextureFormat format,
			RenderTextureReadWrite readWrite
		) => new() { width = width, height = height };

		public static void ReleaseTemporary(RenderTexture temp) { }
	}

	public static class Graphics {
		public static void Blit(Texture source, RenderTexture dest) { }
	}

	public class Material : Object {
		public Shader shader { get; set; }
		public Color color { get; set; } = Color.white;
		public int renderQueue { get; set; }
		public Texture mainTexture { get; set; }
		public Vector2 mainTextureScale { get; set; } = Vector2.one;
		public Vector2 mainTextureOffset { get; set; } = Vector2.zero;
		public MaterialGlobalIlluminationFlags globalIlluminationFlags { get; set; }
		public bool enableInstancing { get; set; }

		public HashSet<string> SupportedStringProperties { get; } = new(StringComparer.Ordinal);
		public HashSet<int> SupportedIntProperties { get; } = new();
		public HashSet<string> EnabledKeywords { get; } = new(StringComparer.Ordinal);
		public Dictionary<int, float> FloatProperties { get; } = new();
		public Dictionary<string, float> NamedFloatProperties { get; } = new(StringComparer.Ordinal);
		public Dictionary<string, int> NamedIntProperties { get; } = new(StringComparer.Ordinal);
		public Dictionary<int, Texture> TextureProperties { get; } = new();
		public Dictionary<int, Color> ColorProperties { get; } = new();

		public Material() { }

		public Material(Shader shader) {
			this.shader = shader;
		}

		public Material(Material source) {
			if (source == null) return;
			shader = source.shader;
			color = source.color;
			renderQueue = source.renderQueue;
			mainTexture = source.mainTexture;
			mainTextureScale = source.mainTextureScale;
			mainTextureOffset = source.mainTextureOffset;
		}

		public bool HasProperty(string propertyName) => SupportedStringProperties.Contains(propertyName);
		public bool HasProperty(int nameId) => SupportedIntProperties.Contains(nameId);
		public void SetFloat(int nameId, float value) => FloatProperties[nameId] = value;
		public void SetFloat(string name, float value) => NamedFloatProperties[name] = value;
		public void SetInt(string name, int value) => NamedIntProperties[name] = value;
		public void SetTexture(int nameId, Texture value) => TextureProperties[nameId] = value;
		public void SetColor(int nameId, Color value) => ColorProperties[nameId] = value;
		public void EnableKeyword(string keyword) => EnabledKeywords.Add(keyword);
		public void DisableKeyword(string keyword) => EnabledKeywords.Remove(keyword);
	}

	public class Sprite : Object {
		public Texture2D texture { get; private set; }
		public Rect rect { get; private set; }
		public Vector2 pivot { get; private set; }
		public float pixelsPerUnit { get; private set; }

		public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit = 100f) =>
			new() { texture = texture, rect = rect, pivot = pivot, pixelsPerUnit = pixelsPerUnit };
	}

	public static class ImageConversion {
		public static Func<Texture2D, byte[], bool, bool> LoadImageOverride { get; set; }

		public static bool LoadImage(Texture2D tex, byte[] data, bool markNonReadable = false) {
			if (LoadImageOverride != null) {
				return LoadImageOverride(tex, data, markNonReadable);
			}
			if (tex == null || data == null || data.Length == 0) return false;
			tex.width = 4;
			tex.height = 4;
			tex.SetPixels32(new Color32[16]);
			if (markNonReadable) tex.isReadable = false;
			return true;
		}

		public static byte[] EncodeToPNG(Texture2D tex) => Array.Empty<byte>();
		public static byte[] EncodeToJPG(Texture2D tex, int quality) => Array.Empty<byte>();
	}

	public class Mesh : Object {
		public Bounds bounds { get; set; }
		public bool isReadable { get; set; } = true;
		public Rendering.IndexFormat indexFormat { get; set; }
		public Vector3[] vertices { get; set; }
		public int vertexCount => vertices != null ? vertices.Length : 0;
		public Vector3[] normals { get; set; }
		public Vector4[] tangents { get; set; }
		public Vector2[] uv { get; set; }
		public Vector2[] uv2 { get; set; }
		public Color[] colors { get; set; }
		public int[] triangles {
			get => GetIndices(0);
			set => SetTriangles(value, 0);
		}
		public int subMeshCount { get; set; }
		public Dictionary<int, int[]> SubmeshTriangles { get; } = new();
		public Dictionary<int, MeshTopology> SubmeshTopologies { get; } = new();

		public void SetTriangles(int[] triangles, int submesh, bool calculateBounds = true) =>
			SubmeshTriangles[submesh] = triangles;
		public int[] GetTriangles(int submesh) => GetIndices(submesh);
		public int[] GetIndices(int submesh) =>
			SubmeshTriangles.TryGetValue(submesh, out int[] tris) ? (int[])tris.Clone() : Array.Empty<int>();
		public MeshTopology GetTopology(int submesh) =>
			SubmeshTopologies.TryGetValue(submesh, out MeshTopology topology) ? topology : MeshTopology.Triangles;
		public void SetIndices(int[] indices, MeshTopology topology, int submesh) {
			SubmeshTriangles[submesh] = indices;
			SubmeshTopologies[submesh] = topology;
		}
		public void RecalculateNormals() { }
		public void RecalculateTangents() { }
		public void RecalculateBounds() { }
		public void Optimize() { }
	}

	public class MeshFilter : Object {
		public GameObject gameObject { get; } = new();
		public Transform transform { get; } = new();
		public Mesh sharedMesh { get; set; }
	}
}
