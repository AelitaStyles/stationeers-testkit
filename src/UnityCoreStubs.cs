// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

#pragma warning disable S101, S1104, S1186, S2094, S2325, S3875 // UnityEngine API fidelity stubs

using System;
using System.Runtime.CompilerServices;

namespace UnityEngine;

#pragma warning disable S2344 // Matches UnityEngine.HideFlags enum name
[Flags]
public enum HideFlags {
	None = 0,
	HideInHierarchy = 1,
	HideInInspector = 2,
	DontSaveInEditor = 4,
	NotEditable = 8,
	DontSaveInBuild = 16,
	DontUnloadUnusedAsset = 32,
	DontSave = 52,
	HideAndDontSave = 61
}
#pragma warning restore S2344

public struct Vector2 : IEquatable<Vector2> {
	public float x;
	public float y;

	public static Vector2 zero => new(0f, 0f);
	public static Vector2 one => new(1f, 1f);

	public Vector2(float x, float y) {
		this.x = x;
		this.y = y;
	}

	public float sqrMagnitude => x * x + y * y;

	public static float Dot(Vector2 lhs, Vector2 rhs) => lhs.x * rhs.x + lhs.y * rhs.y;

	public static float Distance(Vector2 a, Vector2 b) {
		float dx = a.x - b.x;
		float dy = a.y - b.y;
		return Mathf.Sqrt(dx * dx + dy * dy);
	}

	public static Vector2 operator +(Vector2 a, Vector2 b) => new(a.x + b.x, a.y + b.y);
	public static Vector2 operator -(Vector2 a, Vector2 b) => new(a.x - b.x, a.y - b.y);
	public static Vector2 operator *(Vector2 a, float d) => new(a.x * d, a.y * d);
	public static Vector2 operator *(float d, Vector2 a) => new(a.x * d, a.y * d);

	public bool Equals(Vector2 other) =>
		BitConverter.SingleToInt32Bits(x) == BitConverter.SingleToInt32Bits(other.x)
		&& BitConverter.SingleToInt32Bits(y) == BitConverter.SingleToInt32Bits(other.y);

	public override bool Equals(object obj) => obj is Vector2 other && Equals(other);
	public override int GetHashCode() => HashCode.Combine(x, y);
	public override string ToString() => $"({x:F3}, {y:F3})";
}

public struct Vector3 {
	public float x;
	public float y;
	public float z;

	public static Vector3 zero => new(0f, 0f, 0f);
	public static Vector3 one => new(1f, 1f, 1f);
	public static Vector3 up => new(0f, 1f, 0f);
	public static Vector3 right => new(1f, 0f, 0f);
	public static Vector3 forward => new(0f, 0f, 1f);
	public static Vector3 back => new(0f, 0f, -1f);

	public float sqrMagnitude => x * x + y * y + z * z;
	public float magnitude => MathF.Sqrt(sqrMagnitude);
	public Vector3 normalized {
		get {
			float mag = magnitude;
			return mag > 1e-6f ? new Vector3(x / mag, y / mag, z / mag) : zero;
		}
	}

	public Vector3(float x, float y, float z) {
		this.x = x;
		this.y = y;
		this.z = z;
	}

	public static Vector3 operator +(Vector3 a, Vector3 b) => new(a.x + b.x, a.y + b.y, a.z + b.z);
	public static Vector3 operator -(Vector3 a, Vector3 b) => new(a.x - b.x, a.y - b.y, a.z - b.z);
	public static Vector3 operator -(Vector3 a) => new(-a.x, -a.y, -a.z);
	public static Vector3 operator *(Vector3 a, float s) => new(a.x * s, a.y * s, a.z * s);
	public static Vector3 operator /(Vector3 a, float d) => new(a.x / d, a.y / d, a.z / d);
	public static float Dot(Vector3 a, Vector3 b) => a.x * b.x + a.y * b.y + a.z * b.z;
}

public struct Vector4 {
	public float x;
	public float y;
	public float z;
	public float w;

	public Vector4(float x, float y, float z, float w) {
		this.x = x;
		this.y = y;
		this.z = z;
		this.w = w;
	}
}

public struct Quaternion {
	public float x;
	public float y;
	public float z;
	public float w;

	public static Quaternion identity => new(0f, 0f, 0f, 1f);

	public Quaternion(float x, float y, float z, float w) {
		this.x = x;
		this.y = y;
		this.z = z;
		this.w = w;
	}

	public static Quaternion Euler(Vector3 euler) => identity;
	public static Quaternion operator *(Quaternion a, Quaternion b) => identity;
}

public struct Bounds {
	public Vector3 center;
	public Vector3 size;
	public Vector3 min => new(center.x - size.x * 0.5f, center.y - size.y * 0.5f, center.z - size.z * 0.5f);
	public Vector3 max => new(center.x + size.x * 0.5f, center.y + size.y * 0.5f, center.z + size.z * 0.5f);

	public Bounds(Vector3 center, Vector3 size) {
		this.center = center;
		this.size = size;
	}

	public void Encapsulate(Vector3 point) { }
}

public struct Matrix4x4 {
	public float m00;
	public static Matrix4x4 identity => new() { m00 = 1f };
	public float determinant => m00;
	public Matrix4x4 inverse => this;
	public Matrix4x4 transpose => this;

	public float this[int index] {
		get {
			if (index == 0) return m00;
			return index is 5 or 10 or 15 ? 1f : 0f;
		}
	}

	public static Matrix4x4 operator *(Matrix4x4 a, Matrix4x4 b) => new() { m00 = a.m00 * b.m00 };
	public Vector3 MultiplyPoint3x4(Vector3 point) => MathF.Abs(m00) <= 1e-6f ? point : new Vector3(point.x * m00, point.y, point.z);
	public Vector3 MultiplyVector(Vector3 vector) => MultiplyPoint3x4(vector);
}

public struct Rect {
	public float x;
	public float y;
	public float width;
	public float height;

	public Rect(float x, float y, float width, float height) {
		this.x = x;
		this.y = y;
		this.width = width;
		this.height = height;
	}
}

public struct RectInt : IEquatable<RectInt> {
	public int x;
	public int y;
	public int width;
	public int height;

	public RectInt(int x, int y, int width, int height) {
		this.x = x;
		this.y = y;
		this.width = width;
		this.height = height;
	}

	public int xMin => x;
	public int xMax => x + width;
	public int yMin => y;
	public int yMax => y + height;

	public bool Equals(RectInt other) =>
		x == other.x && y == other.y && width == other.width && height == other.height;

	public override bool Equals(object obj) => obj is RectInt other && Equals(other);
	public override int GetHashCode() => HashCode.Combine(x, y, width, height);
	public override string ToString() => $"(x:{x}, y:{y}, w:{width}, h:{height})";
}

public struct Color : IEquatable<Color> {
	public float r;
	public float g;
	public float b;
	public float a;

	public static Color white => new(1f, 1f, 1f, 1f);
	public static Color black => new(0f, 0f, 0f, 1f);
	public static Color clear => new(0f, 0f, 0f, 0f);
	public static Color red => new(1f, 0f, 0f, 1f);
	public static Color green => new(0f, 1f, 0f, 1f);
	public static Color blue => new(0f, 0f, 1f, 1f);

	public Color(float r, float g, float b, float a = 1f) {
		this.r = r;
		this.g = g;
		this.b = b;
		this.a = a;
	}

	public static Color operator *(Color c, float scalar) =>
		new(c.r * scalar, c.g * scalar, c.b * scalar, c.a * scalar);

	public static Color Lerp(Color a, Color b, float t) {
		float clamped = Mathf.Clamp01(t);
		return new Color(
			a.r + (b.r - a.r) * clamped,
			a.g + (b.g - a.g) * clamped,
			a.b + (b.b - a.b) * clamped,
			a.a + (b.a - a.a) * clamped
		);
	}

	public static implicit operator Color(Color32 c) =>
		new(c.r / 255f, c.g / 255f, c.b / 255f, c.a / 255f);

	public static implicit operator Color32(Color c) => new(
		(byte)Mathf.RoundToInt(Mathf.Clamp01(c.r) * 255f),
		(byte)Mathf.RoundToInt(Mathf.Clamp01(c.g) * 255f),
		(byte)Mathf.RoundToInt(Mathf.Clamp01(c.b) * 255f),
		(byte)Mathf.RoundToInt(Mathf.Clamp01(c.a) * 255f)
	);

	public static void RGBToHSV(Color rgbColor, out float h, out float s, out float v) {
		float max = Math.Max(rgbColor.r, Math.Max(rgbColor.g, rgbColor.b));
		float min = Math.Min(rgbColor.r, Math.Min(rgbColor.g, rgbColor.b));
		float delta = max - min;
		v = max;
		s = max > 0f ? delta / max : 0f;
		if (delta <= 0f) {
			h = 0f;
			return;
		}
		if (MathF.Abs(max - rgbColor.r) <= 1e-6f) {
			h = ((rgbColor.g - rgbColor.b) / delta) % 6f;
		} else if (MathF.Abs(max - rgbColor.g) <= 1e-6f) {
			h = ((rgbColor.b - rgbColor.r) / delta) + 2f;
		} else {
			h = ((rgbColor.r - rgbColor.g) / delta) + 4f;
		}
		h /= 6f;
		if (h < 0f) h += 1f;
	}

	public static Color HSVToRGB(float h, float s, float v) {
		float c = v * s;
		float x = c * (1f - Math.Abs((h * 6f) % 2f - 1f));
		float m = v - c;
		float sector = h * 6f;
		(float r1, float g1, float b1) = ResolveHsvSector(sector, c, x);
		return new Color(r1 + m, g1 + m, b1 + m, 1f);
	}

	private static (float r, float g, float b) ResolveHsvSector(float sector, float c, float x) {
		if (sector < 1f) return (c, x, 0f);
		if (sector < 2f) return (x, c, 0f);
		if (sector < 3f) return (0f, c, x);
		if (sector < 4f) return (0f, x, c);
		if (sector < 5f) return (x, 0f, c);
		return (c, 0f, x);
	}

	public bool Equals(Color other) =>
		BitConverter.SingleToInt32Bits(r) == BitConverter.SingleToInt32Bits(other.r)
		&& BitConverter.SingleToInt32Bits(g) == BitConverter.SingleToInt32Bits(other.g)
		&& BitConverter.SingleToInt32Bits(b) == BitConverter.SingleToInt32Bits(other.b)
		&& BitConverter.SingleToInt32Bits(a) == BitConverter.SingleToInt32Bits(other.a);

	public override bool Equals(object obj) => obj is Color other && Equals(other);
	public override int GetHashCode() => HashCode.Combine(r, g, b, a);
	public override string ToString() => $"RGBA({r:F3}, {g:F3}, {b:F3}, {a:F3})";
}

public struct Color32 : IEquatable<Color32> {
	public byte r;
	public byte g;
	public byte b;
	public byte a;

	public Color32(byte r, byte g, byte b, byte a) {
		this.r = r;
		this.g = g;
		this.b = b;
		this.a = a;
	}

	public bool Equals(Color32 other) =>
		r == other.r && g == other.g && b == other.b && a == other.a;

	public override bool Equals(object obj) => obj is Color32 other && Equals(other);
	public override int GetHashCode() => HashCode.Combine(r, g, b, a);
	public static bool operator ==(Color32 left, Color32 right) => left.Equals(right);
	public static bool operator !=(Color32 left, Color32 right) => !left.Equals(right);
	public override string ToString() => $"RGBA({r}, {g}, {b}, {a})";
}

public static class ColorUtility {
	public static string ToHtmlStringRGB(Color color) {
		Color32 c = color;
		return $"{c.r:X2}{c.g:X2}{c.b:X2}";
	}
}

public static class Mathf {
	public const float PI = MathF.PI;

	public static float Abs(float value) => MathF.Abs(value);
	public static int Abs(int value) => Math.Abs(value);
	public static float Sin(float f) => MathF.Sin(f);
	public static float Cos(float f) => MathF.Cos(f);
	public static float Sqrt(float f) => MathF.Sqrt(f);
	public static float Exp(float power) => MathF.Exp(power);
	public static float Pow(float f, float p) => MathF.Pow(f, p);
	public static int Min(int a, int b) => Math.Min(a, b);
	public static float Min(float a, float b) => MathF.Min(a, b);
	public static int Max(int a, int b) => Math.Max(a, b);
	public static float Max(float a, float b) => MathF.Max(a, b);
	public static int FloorToInt(float f) => (int)Math.Floor(f);
	public static int CeilToInt(float f) => (int)Math.Ceiling(f);
	public static int RoundToInt(float f) => (int)MathF.Round(f, MidpointRounding.ToEven);
	public static int Clamp(int value, int min, int max) => Math.Clamp(value, min, max);
	public static float Clamp(float value, float min, float max) => Math.Clamp(value, min, max);
	public static float Clamp01(float value) => Math.Clamp(value, 0f, 1f);
	public static float Lerp(float a, float b, float t) => a + (b - a) * Clamp01(t);

	public static float InverseLerp(float a, float b, float value) =>
		MathF.Abs(a - b) > float.Epsilon ? Clamp01((value - a) / (b - a)) : 0f;

	public static float MoveTowards(float current, float target, float maxDelta) {
		if (MathF.Abs(target - current) <= maxDelta) {
			return target;
		}
		return current + MathF.Sign(target - current) * maxDelta;
	}
}

public class Object {
	public string name { get; set; } = string.Empty;
	public HideFlags hideFlags { get; set; }
	public bool IsDestroyed { get; set; }
	public bool Destroyed {
		get => IsDestroyed;
		set => IsDestroyed = value;
	}

	public static void Destroy(Object obj) {
		if (!ReferenceEquals(obj, null)) {
			obj.IsDestroyed = true;
		}
	}

	public static void DestroyImmediate(Object obj) {
		if (!ReferenceEquals(obj, null)) {
			obj.IsDestroyed = true;
		}
	}

	public static T Instantiate<T>(T original) where T : Object => original;
	public static T Instantiate<T>(T original, Transform parent, bool worldPositionStays) where T : Object => original;

	private static bool IsNullOrDestroyed(Object obj) => ReferenceEquals(obj, null) || obj.IsDestroyed;

	public static bool operator ==(Object left, Object right) {
		bool leftNull = IsNullOrDestroyed(left);
		bool rightNull = IsNullOrDestroyed(right);
		if (leftNull && rightNull) return true;
		if (leftNull || rightNull) return false;
		return ReferenceEquals(left, right);
	}

	public static bool operator !=(Object left, Object right) => !(left == right);

	public override bool Equals(object obj) => obj is Object other && this == other;
	public override int GetHashCode() => RuntimeHelpers.GetHashCode(this);
	public int GetInstanceID() => RuntimeHelpers.GetHashCode(this);
}

public class MonoBehaviour : Object {
	public Transform transform { get; set; } = new();
}

public class Transform : Object {
	public Transform parent { get; private set; }
	public Vector3 position { get; set; }
	public Vector3 forward { get; set; }
	public Vector3 localPosition { get; set; }
	public Quaternion localRotation { get; set; } = Quaternion.identity;
	public Vector3 localScale { get; set; } = Vector3.one;
	public Matrix4x4 worldToLocalMatrix { get; set; } = Matrix4x4.identity;
	public Matrix4x4 localToWorldMatrix { get; set; } = Matrix4x4.identity;

	public void SetParent(Transform p, bool worldPositionStays) => parent = p;
	public bool IsChildOf(Transform other) => parent == other || this == other;
	public Vector3 TransformPoint(Vector3 pos) => localToWorldMatrix.MultiplyPoint3x4(pos);
	public Vector3 TransformDirection(Vector3 dir) => localToWorldMatrix.MultiplyVector(dir);
	public T GetComponent<T>() where T : class => this as T;
}

public class Camera : MonoBehaviour {
	public static Camera main { get; set; }
}

public static class Input {
	public static Vector2 mouseScrollDelta { get; set; }
}

public static class Application {
	public static bool isBatchMode { get; set; }
}

public static class Physics {
	public static Func<Vector3, Vector3, float, bool> RaycastOverride;

	public static bool Raycast(Vector3 origin, Vector3 direction, float maxDistance) =>
		RaycastOverride != null && RaycastOverride(origin, direction, maxDistance);
}

public static class Animator {
	public static int StringToHash(string name) {
		if (name == null) return 0;
		unchecked {
			int hash = (int)2166136261;
			for (int i = 0; i < name.Length; i++) {
				hash ^= name[i];
				hash *= 16777619;
			}
			return hash;
		}
	}
}

public sealed class WaitForSecondsRealtime {
	public float WaitTime { get; }
	public WaitForSecondsRealtime(float time) => WaitTime = time;
}

public class AudioClip : Object {
	public int samples { get; private set; }
	public int channels { get; private set; }
	public int frequency { get; private set; }
	public bool Stream { get; private set; }
	public float[] Data { get; private set; } = Array.Empty<float>();

	public string Name => name;
	public int LengthSamples => samples;
	public int Channels => channels;
	public int Frequency => frequency;
	public float[] Samples => Data;

	public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool stream) =>
		new() { name = name, samples = lengthSamples, channels = channels, frequency = frequency, Stream = stream };

	public bool SetData(float[] data, int offsetSamples) {
		if (data == null || offsetSamples < 0) return false;
		Data = (float[])data.Clone();
		return true;
	}
}
