
using System;
using System.ComponentModel;
using CMSuniVortex;
using CMSuniVortex.Cockpit;
using Newtonsoft.Json;

namespace Test
{
    // [CuvIgnore] // Enabling this attribute will exclude it from the Client drop-down.
    // [DisplayName("YourCustomName")] // Enabling this attribute changes the name on the client drop-down.
    [Serializable]
    public sealed class CatAddressableDetailsLocalizeCockpitCuvAddressableClient : CockpitCuvAddressableLocalizedClient<CatAddressableDetailsLocalize, CatAddressableDetailsLocalizeCockpitCuvModelList>
    {
        protected override JsonConverter<CatAddressableDetailsLocalize> CreateConverter()
            => new CuvModelConverter<CatAddressableDetailsLocalize>();
    }
}