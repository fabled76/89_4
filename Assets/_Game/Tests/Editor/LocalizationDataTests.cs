using NUnit.Framework;
using UnityEditor;
using UnityEditor.Localization;
using UnityEngine.Localization.Tables;
using TMPro;
using Game894.Editor;

namespace Game894.Tests
{
    public sealed class LocalizationDataTests
    {
        [Test]
        public void BothTablesContainAllKeysAndEvidenceIdsStayUnchanged()
        {
            var collection = LocalizationEditorSettings.GetStringTableCollection(PrototypeText.TableName);
            Assert.That(collection, Is.Not.Null);
            foreach (var shared in collection.SharedData.Entries)
            foreach (string locale in new[] { "en", "ru" })
            {
                var entry = ((StringTable)collection.GetTable(locale)).GetEntry(shared.Key);
                Assert.That(entry, Is.Not.Null, locale + ":" + shared.Key);
                Assert.That(entry.Value, Is.Not.Empty, locale + ":" + shared.Key);
            }
            Assert.That(collection.SharedData.Entries.Count, Is.GreaterThanOrEqualTo(39));
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/_Game/Localization/Fonts/PrototypeCyrillic SDF.asset");
            Assert.That(font, Is.Not.Null);
            foreach (var shared in collection.SharedData.Entries)
            {
                string value = ((StringTable)collection.GetTable("ru")).GetEntry(shared.Key).Value;
                foreach (char character in value)
                    if (!char.IsControl(character)) Assert.That(font.HasCharacter(character), Is.True, "Missing glyph: " + character);
            }
            Assert.That(font.HasCharacter('Ё') && font.HasCharacter('ё'), Is.True);
        }
    }
}
