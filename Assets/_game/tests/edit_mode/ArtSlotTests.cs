using System.Collections.Generic;
using AmanhaEuEstudo.Art;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace AmanhaEuEstudo.Tests
{
    // Art slots: resolution with and without sprite, unique ids and the views that show them.
    public class ArtSlotTests
    {
        private readonly List<Object> created = new List<Object>();
        private ArtCatalog catalog;
        private Sprite art;
        private Sprite old;

        [SetUp]
        public void SetUp()
        {
            catalog = ScriptableObject.CreateInstance<ArtCatalog>();
            created.Add(catalog);
            art = NewSprite(4, 4);
            old = NewSprite(2, 2);
            catalog.slots.Add(new ArtSlot { id = "filled", sprite = art });
            catalog.slots.Add(new ArtSlot
            {
                id = "empty", size = new Vector2Int(30, 12), placeholderColor = Color.red, legacySprite = old,
            });
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var o in created) Object.DestroyImmediate(o);
            created.Clear();
        }

        private Sprite NewSprite(int width, int height)
        {
            var texture = new Texture2D(width, height);
            var sprite = Sprite.Create(texture, new Rect(0, 0, width, height), Vector2.zero);
            created.Add(sprite);
            created.Add(texture);
            return sprite;
        }

        private Image NewImage()
        {
            var host = new GameObject("image", typeof(RectTransform), typeof(Image));
            created.Insert(0, host);
            return host.GetComponent<Image>();
        }

        [TestCase(true, true, true, ArtSource.Sprite)]
        [TestCase(true, false, false, ArtSource.Sprite)]
        [TestCase(false, true, true, ArtSource.Legacy)]
        [TestCase(false, true, false, ArtSource.Placeholder)]
        [TestCase(false, false, true, ArtSource.Placeholder)]
        public void Choose_PrefersTheSpriteThenTheOptionalLegacy(bool sprite, bool legacy, bool showLegacy,
            ArtSource expected)
        {
            Assert.AreEqual(expected, ArtSlotRules.Choose(sprite, legacy, showLegacy));
        }

        [Test]
        public void Ids_MustBeUniqueAndFilled()
        {
            Assert.IsEmpty(ArtSlotRules.IdProblems(new[] { "a", "b" }));
            Assert.AreEqual(2, ArtSlotRules.IdProblems(new[] { "a", "a", " " }).Count);
            catalog.slots.Add(new ArtSlot { id = "filled" });
            Assert.AreEqual(1, catalog.ValidateIds().Count);
        }

        [Test]
        public void SlotWithSprite_ResolvesToIt()
        {
            Assert.AreSame(art, catalog.ResolveSprite("filled"));
            Assert.IsTrue(catalog.HasArt("filled"));
        }

        [Test]
        public void EmptySlot_ShowsAPointFilteredPlaceholderOfTheSuggestedSize()
        {
            var sprite = catalog.ResolveSprite("empty");
            Assert.AreNotSame(old, sprite);
            Assert.AreEqual(30, (int)sprite.rect.width);
            Assert.AreEqual(12, (int)sprite.rect.height);
            Assert.AreEqual(FilterMode.Point, sprite.texture.filterMode);
            Assert.AreEqual((Color32)Color.red, (Color32)sprite.texture.GetPixel(0, 0));
            Assert.AreSame(sprite, catalog.ResolveSprite("empty"), "placeholders are cached");
            Assert.IsFalse(catalog.HasArt("empty"));
        }

        [Test]
        public void EmptySlot_ShowsTheLegacySpriteOnlyWhenAsked()
        {
            catalog.showLegacyWhenEmpty = true;
            Assert.AreSame(old, catalog.ResolveSprite("empty"));
        }

        [Test]
        public void UnknownSlot_StillShowsSomething()
        {
            Assert.IsNotNull(catalog.ResolveSprite("missing"));
        }

        [Test]
        public void SlotImage_ShowsTheArtWithoutStoringASprite()
        {
            var image = NewImage();
            var slot = image.gameObject.AddComponent<ArtSlotImage>();

            slot.SetSlot(catalog, "filled");

            Assert.AreSame(art, image.overrideSprite);
            var serialized = new UnityEditor.SerializedObject(image);
            Assert.IsNull(serialized.FindProperty("m_Sprite").objectReferenceValue);
        }

        [Test]
        public void SlotImage_CanTakeTheSizeOfTheSlot()
        {
            var image = NewImage();
            var slot = image.gameObject.AddComponent<ArtSlotImage>();
            slot.SetSlot(catalog, "empty");
            slot.SizeToSlot();
            Assert.AreEqual(new Vector2(30, 12), image.rectTransform.sizeDelta);
        }

        [Test]
        public void Binding_UsesTheOldSpriteWhileNoSlotIsSet()
        {
            var image = NewImage();
            ArtBinding.Apply(image, default, old);
            Assert.AreSame(old, image.sprite);
            Assert.IsTrue(default(ArtRef).ShowsArt(old));
            Assert.IsFalse(default(ArtRef).ShowsArt(null));
        }

        [Test]
        public void Binding_PrefersTheSlot()
        {
            var image = NewImage();
            ArtBinding.Apply(image, new ArtRef(catalog, "filled"), old);
            Assert.AreSame(art, image.sprite);
            Assert.IsTrue(new ArtRef(catalog, "filled").ShowsArt(null));
            Assert.IsFalse(new ArtRef(catalog, "empty").ShowsArt(old));
        }

        [Test]
        public void Binding_HandsTheSlotToTheSlotImage()
        {
            var image = NewImage();
            var slot = image.gameObject.AddComponent<ArtSlotImage>();
            ArtBinding.Apply(image, new ArtRef(catalog, "filled"), old);
            Assert.AreEqual("filled", slot.SlotId);
            Assert.AreSame(art, image.overrideSprite);
        }
    }
}
