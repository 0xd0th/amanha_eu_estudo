using AmanhaEuEstudo.Flow;
using AmanhaEuEstudo.UI;
using NUnit.Framework;

namespace AmanhaEuEstudo.Tests
{
    public class FlowTextTests
    {
        private const string Fallback = "Estudante";

        [Test]
        public void Apply_ReplacesEveryPlayerToken()
        {
            Assert.AreEqual("E AÍ, Ana! TUDO BEM, Ana?",
                PlayerNameText.Apply("E AÍ, [JOGADOR]! TUDO BEM, [JOGADOR]?", "Ana"));
        }

        [Test]
        public void Apply_TextWithoutToken_IsUnchanged()
        {
            Assert.AreEqual("ESTUDAR", PlayerNameText.Apply("ESTUDAR", "Ana"));
        }

        [Test]
        public void Apply_NullTextOrName_DoesNotThrow()
        {
            Assert.AreEqual(string.Empty, PlayerNameText.Apply(null, "Ana"));
            Assert.AreEqual("OI, !", PlayerNameText.Apply("OI, [JOGADOR]!", null));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        [TestCase("<>")]
        public void Sanitize_EmptyName_UsesFallback(string raw)
        {
            Assert.AreEqual(Fallback, PlayerNameText.Sanitize(raw, Fallback, 12));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        [TestCase("<>")]
        [TestCase("\u200B")]
        public void EmptyName_IsNotFilled(string raw)
        {
            Assert.IsFalse(PlayerNameText.IsFilled(raw));
        }

        [TestCase("A")]
        [TestCase("  Ana  ")]
        public void TypedName_IsFilled(string raw)
        {
            Assert.IsTrue(PlayerNameText.IsFilled(raw));
        }

        [Test]
        public void Sanitize_TrimsRemovesRichTextBracketsAndLimitsLength()
        {
            Assert.AreEqual("bAna", PlayerNameText.Sanitize("  <b>Ana\n ", Fallback, 12));
            Assert.AreEqual("Maximiliano", PlayerNameText.Sanitize("Maximiliano da Silva", Fallback, 12));
        }

        [Test]
        public void Profile_StoresTheSanitizedName()
        {
            var profile = new PlayerProfile();
            profile.SetName("  Ana  ", Fallback, 12);
            Assert.AreEqual("Ana", profile.Name);
        }

        [TestCase(0f, 0.25f)]
        [TestCase(0.5f, 0.625f)]
        [TestCase(1f, 1f)]
        [TestCase(2f, 1f)]
        public void BarFill_StartsAfterTheIcon(float amount, float expected)
        {
            Assert.AreEqual(expected, BarFill.Remap(amount, 0.25f), 0.0001f);
        }

        [Test]
        public void BarFill_WithoutIcon_IsTheAmount()
        {
            Assert.AreEqual(0.4f, BarFill.Remap(0.4f, 0f), 0.0001f);
        }
    }
}
