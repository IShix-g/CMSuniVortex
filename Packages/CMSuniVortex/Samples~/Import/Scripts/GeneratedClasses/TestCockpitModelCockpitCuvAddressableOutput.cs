
using System;
using CMSuniVortex.Cockpit;

namespace CMSuniVortex.Tests
{
    // [CuvIgnore] // Enabling this attribute will exclude it from the Client drop-down.
    // [DisplayName("YourCustomName")] // Enabling this attribute changes the name on the client drop-down.
    [Serializable]
    public sealed class TestCockpitModelCockpitCuvAddressableOutput : CockpitCuvAddressableOutput<TestCockpitModel, TestCockpitModelCockpitCuvModelList, TestCockpitModelCockpitCuvAddressableReference> {}
}