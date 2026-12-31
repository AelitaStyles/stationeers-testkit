// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

#pragma warning disable S101, S1104 // Stationeers networking API stubs

using System;
using System.IO;
using System.Text;

namespace Assets.Scripts.Networking {
	public static class NetworkManager {
		public static bool IsClient { get; set; }
		public static bool IsServer { get; set; }
	}

	public static class NetworkClient {
		public static void Interact(Assets.Scripts.Objects.Interactable interactable, int state) {
			if (interactable != null) {
				interactable.State = state;
			}
		}
	}

	/// <summary>
	/// Standalone <c>RocketBinaryWriter</c> test stub supporting both an internal
	/// <see cref="MemoryStream"/> (<see cref="ToArray"/>) and an externally supplied <see cref="Stream"/>.
	/// </summary>
	public sealed class RocketBinaryWriter : IDisposable {
		private readonly MemoryStream _ownedStream;
		private readonly BinaryWriter _writer;

		public RocketBinaryWriter() {
			_ownedStream = new MemoryStream();
			_writer = new BinaryWriter(_ownedStream, Encoding.UTF8, leaveOpen: false);
		}

		public RocketBinaryWriter(Stream stream) {
			_writer = new BinaryWriter(stream, Encoding.UTF8, leaveOpen: true);
		}

		public void WriteBoolean(bool value) => _writer.Write(value);
		public void WriteByte(byte value) => _writer.Write(value);
		public void WriteInt32(int value) => _writer.Write(value);
		public void WriteInt64(long value) => _writer.Write(value);
		public void WriteSingle(float value) => _writer.Write(value);
		public void WriteString(string value) => _writer.Write(value ?? string.Empty);

		public byte[] ToArray() {
			_writer.Flush();
			return _ownedStream != null ? _ownedStream.ToArray() : Array.Empty<byte>();
		}

		public void Dispose() => _writer.Dispose();
	}

	/// <summary>
	/// Standalone <c>RocketBinaryReader</c> test stub supporting both a <see cref="byte"/> array
	/// and an externally supplied <see cref="Stream"/>.
	/// </summary>
	public sealed class RocketBinaryReader : IDisposable {
		private readonly BinaryReader _reader;

		public RocketBinaryReader(byte[] data) {
			_reader = new BinaryReader(new MemoryStream(data), Encoding.UTF8, leaveOpen: false);
		}

		public RocketBinaryReader(Stream stream) {
			_reader = new BinaryReader(stream, Encoding.UTF8, leaveOpen: true);
		}

		public bool ReadBoolean() => _reader.ReadBoolean();
		public byte ReadByte() => _reader.ReadByte();
		public int ReadInt32() => _reader.ReadInt32();
		public long ReadInt64() => _reader.ReadInt64();
		public float ReadSingle() => _reader.ReadSingle();
		public string ReadString() => _reader.ReadString();

		public void Dispose() => _reader.Dispose();
	}
}

namespace LaunchPadBooster.Networking {
	public interface INetworkMessage {
		void Serialize(Assets.Scripts.Networking.RocketBinaryWriter writer);
		void Deserialize(Assets.Scripts.Networking.RocketBinaryReader reader);
		void Process(long clientId);
	}
}
