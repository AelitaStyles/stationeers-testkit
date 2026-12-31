# Stationeers TestKit

Shared test harness and standalone Unity/Stationeers stub library imported by all mod and `*kit` `net10.0` unit test projects.

## Key Invariants
- Pins `Microsoft.NET.Test.Sdk` (`17.14.1`), `xunit` (`2.9.3`), and `xunit.runner.visualstudio` (`3.0.2`), sets `TargetFramework=net10.0`, `RollForward=Major`, and `TreatWarningsAsErrors=true`.
- Unity enum stubs (`HideFlags`, `MaterialGlobalIlluminationFlags`) suppress `S2344` directly so `TreatWarningsAsErrors=true` passes with zero warnings.
- Composable opt-in properties (`TestKitUnityCore`, `TestKitUnityGraphics`, `TestKitUnityUi`, `TestKitStationeersCore`, `TestKitStationeersNetworking`) keep pure C# test suites free of unnecessary stub types.
