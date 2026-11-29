using System.Collections.Generic;
using System.Linq;
using AmanhaEuEstudo.Flow;
using NUnit.Framework;

namespace AmanhaEuEstudo.Tests
{
    public class HubOptionsTests
    {
        private static readonly AppLink[] Links =
        {
            new AppLink("college", "go_to_college", "go_tired"),
            new AppLink("gym", "gym"),
            new AppLink("instagram", "memes"),
            new AppLink("tiktok", "memes"),
            new AppLink("transport", "nightclub"),
        };

        private static readonly string[] Profile =
        {
            "college", "gym", "transport", "instagram", "tiktok", "settings", "exit",
        };

        private static HashSet<string> Available(params string[] ids) => new HashSet<string>(ids);

        [Test]
        public void ChoiceForApp_MapsEachAppToItsChoice()
        {
            var available = Available("gym", "memes", "nightclub");
            Assert.AreEqual("gym", HubOptions.ChoiceForApp("gym", Links, available));
            Assert.AreEqual("memes", HubOptions.ChoiceForApp("instagram", Links, available));
            Assert.AreEqual("memes", HubOptions.ChoiceForApp("tiktok", Links, available));
            Assert.AreEqual("nightclub", HubOptions.ChoiceForApp("transport", Links, available));
        }

        [Test]
        [Category("Legacy")]
        public void ChoiceForApp_CollegeFollowsExhaustion()
        {
            Assert.AreEqual("go_to_college",
                HubOptions.ChoiceForApp("college", Links, Available("go_to_college")));
            Assert.AreEqual("go_tired",
                HubOptions.ChoiceForApp("college", Links, Available("go_tired", "skip_and_sleep")));
        }

        [Test]
        public void ChoiceForApp_UnavailableOrUnknown_IsNull()
        {
            Assert.IsNull(HubOptions.ChoiceForApp("gym", Links, Available("memes")));
            Assert.IsNull(HubOptions.ChoiceForApp("exit", Links, Available("gym")));
        }

        [Test]
        public void LitApps_DimsActivitiesWithoutChoice_KeepsSystemApps()
        {
            var lit = HubOptions.LitApps(Profile, Links, Available("go_to_college"));
            CollectionAssert.AreEqual(new[] { "college", "settings", "exit" }, lit);
        }

        [Test]
        public void LitApps_OnlyWhatTheProfileLists()
        {
            var lit = HubOptions.LitApps(new[] { "exit" }, Links, Available("go_to_college", "gym"));
            CollectionAssert.AreEqual(new[] { "exit" }, lit);
        }

        [Test]
        public void VisibleBubbles_KeepsConfiguredOrder_OnlyAvailable()
        {
            var configured = new[]
            {
                new HubBubble("gym", "ACADEMIA"), new HubBubble("study", "ESTUDAR"),
                new HubBubble("memes", "MEMES"),
            };

            var visible = HubOptions.VisibleBubbles(configured, Available("memes", "gym"));

            CollectionAssert.AreEqual(new[] { "gym", "memes" }, visible.Select(b => b.choiceId));
        }

        [Test]
        public void Page_SplitsAndWrapsAround()
        {
            var items = new[] { 1, 2, 3 };
            Assert.AreEqual(2, HubOptions.PageCount(items.Length, 2));
            CollectionAssert.AreEqual(new[] { 1, 2 }, HubOptions.Page(items, 0, 2));
            CollectionAssert.AreEqual(new[] { 3 }, HubOptions.Page(items, 1, 2));
            CollectionAssert.AreEqual(new[] { 1, 2 }, HubOptions.Page(items, 2, 2));
        }

        [Test]
        public void Page_Empty_IsEmpty()
        {
            Assert.AreEqual(0, HubOptions.PageCount(0, 2));
            CollectionAssert.IsEmpty(HubOptions.Page(new int[0], 3, 2));
        }
    }
}
