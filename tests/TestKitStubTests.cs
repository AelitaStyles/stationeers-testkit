// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System.IO;
using Assets.Scripts.Networking;
using Assets.Scripts.Objects;
using UnityEngine;
using Xunit;

namespace Stationeers.TestKit.Tests;

public sealed class TestKitStubTests {
	[Fact]
	public void UnityObject_OverloadedNullEqualityTreatsDestroyedAsNull() {
		Thing thing = new() { ReferenceId = 42 };
		Assert.False(thing == null);
		UnityEngine.Object.Destroy(thing);
		Assert.True(thing.IsDestroyed);
		Assert.True(thing.Destroyed);
		Assert.True(thing == null);
	}

	[Fact]
	public void RocketBinaryWriterAndReader_RoundTripAllSupportedPrimitives() {
		byte[] payload;
		using (RocketBinaryWriter writer = new()) {
			writer.WriteBoolean(true);
			writer.WriteByte(0xAB);
			writer.WriteInt32(123456);
			writer.WriteInt64(9876543210L);
			writer.WriteSingle(3.5f);
			writer.WriteString("stationeers");
			payload = writer.ToArray();
		}

		using RocketBinaryReader reader = new(payload);
		Assert.True(reader.ReadBoolean());
		Assert.Equal((byte)0xAB, reader.ReadByte());
		Assert.Equal(123456, reader.ReadInt32());
		Assert.Equal(9876543210L, reader.ReadInt64());
		Assert.Equal(3.5f, reader.ReadSingle());
		Assert.Equal("stationeers", reader.ReadString());

		using MemoryStream stream = new();
		using (RocketBinaryWriter streamWriter = new(stream)) {
			streamWriter.WriteString("stream-ok");
		}
		stream.Position = 0;
		using RocketBinaryReader streamReader = new(stream);
		Assert.Equal("stream-ok", streamReader.ReadString());
	}

	[Fact]
	public void AudioClip_ExposesBothLowercaseAndPascalCaseMetadata() {
		AudioClip clip = AudioClip.Create("beep", 4, 1, 44100, stream: false);
		Assert.True(clip.SetData(new[] { 0.1f, -0.1f, 0.2f, -0.2f }, 0));
		Assert.Equal("beep", clip.Name);
		Assert.Equal(4, clip.samples);
		Assert.Equal(4, clip.LengthSamples);
		Assert.Equal(44100, clip.Frequency);
		Assert.Equal(4, clip.Samples.Length);
	}
}
