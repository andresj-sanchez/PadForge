using System.IO;
using System.Xml.Serialization;
using PadForge.Common.Input;
using PadForge.Services;
using Xunit;

namespace PadForge.Tests
{
    [Collection("SettingsManagerStatics")]
    public class NativeDefaultTests
    {
        [Fact]
        public void DefaultReleasesOutputsWithoutOverwritingSlotChoices()
        {
            var slots = SettingsManager.SlotEnabled;
            var native = SettingsManager.NativeDefaultActive;
            try
            {
                SettingsManager.SlotEnabled = new[] { true, false };
                foreach (var id in new string[] { null, "game", "", "second", null })
                {
                    SettingsManager.NativeDefaultActive = InputService.UseNativeDefault(true, id);
                    Assert.Equal(!string.IsNullOrEmpty(id), SettingsManager.IsSlotOutputEnabled(0));
                    Assert.False(SettingsManager.IsSlotOutputEnabled(1));
                }
                Assert.Equal(new[] { true, false }, SettingsManager.SlotEnabled);
                Assert.False(InputService.UseNativeDefault(false, null));
                Assert.False(InputService.UseNativeDefault(false, "game"));
            }
            finally
            {
                SettingsManager.SlotEnabled = slots;
                SettingsManager.NativeDefaultActive = native;
            }
        }

        [Fact]
        public void ExistingSettingsKeepTheirBehaviorAndOptInSurvivesReload()
        {
            var xml = new XmlSerializer(typeof(AppSettingsData));
            var settings = (AppSettingsData)xml.Deserialize(new StringReader("<AppSettingsData />"));
            Assert.False(settings.NativeDefault);
            settings.NativeDefault = true;
            using var buffer = new StringWriter();
            xml.Serialize(buffer, settings);
            var restored = (AppSettingsData)xml.Deserialize(new StringReader(buffer.ToString()));
            Assert.True(restored.NativeDefault);
        }
    }
}
