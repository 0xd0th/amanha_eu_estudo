using System;
using System.Collections.Generic;

namespace AmanhaEuEstudo.Flow
{
    [Serializable]
    public struct HubBubble
    {
        public string choiceId;
        public string text;
        public string subtext;

        public HubBubble(string choiceId, string text, string subtext = "")
        {
            this.choiceId = choiceId;
            this.text = text;
            this.subtext = subtext;
        }
    }

    // A phone app that starts a choice. The first id available right now wins.
    [Serializable]
    public struct AppLink
    {
        public string appId;
        public string[] choiceIds;

        public AppLink(string appId, params string[] choiceIds)
        {
            this.appId = appId;
            this.choiceIds = choiceIds;
        }
    }

    // What the hub offers, given the choices the Core says are available.
    public static class HubOptions
    {
        public static List<HubBubble> VisibleBubbles(IReadOnlyList<HubBubble> configured,
            ICollection<string> availableChoiceIds)
        {
            var result = new List<HubBubble>();
            if (configured == null || availableChoiceIds == null) return result;
            foreach (var bubble in configured)
                if (availableChoiceIds.Contains(bubble.choiceId)) result.Add(bubble);
            return result;
        }

        public static int PageCount(int itemCount, int perPage)
        {
            if (itemCount <= 0 || perPage <= 0) return 0;
            return (itemCount + perPage - 1) / perPage;
        }

        // The page index wraps around, so "more" can simply keep adding one.
        public static List<T> Page<T>(IReadOnlyList<T> items, int page, int perPage)
        {
            var result = new List<T>();
            int pages = PageCount(items?.Count ?? 0, perPage);
            if (pages == 0) return result;
            int index = ((page % pages) + pages) % pages;
            for (int i = index * perPage; i < items.Count && result.Count < perPage; i++) result.Add(items[i]);
            return result;
        }

        // The choice an app starts right now, or null.
        public static string ChoiceForApp(string appId, IReadOnlyList<AppLink> links,
            ICollection<string> availableChoiceIds)
        {
            if (links == null || availableChoiceIds == null) return null;
            foreach (var link in links)
            {
                if (link.appId != appId || link.choiceIds == null) continue;
                foreach (string id in link.choiceIds)
                    if (availableChoiceIds.Contains(id)) return id;
            }
            return null;
        }

        private static bool IsLinked(string appId, IReadOnlyList<AppLink> links)
        {
            if (links == null) return false;
            foreach (var link in links)
                if (link.appId == appId) return true;
            return false;
        }

        // Apps lit on the phone: activity apps only while their choice is available; the others
        // (settings, exit...) whenever the period profile lists them.
        public static List<string> LitApps(IEnumerable<string> profileAppIds, IReadOnlyList<AppLink> links,
            ICollection<string> availableChoiceIds)
        {
            var result = new List<string>();
            if (profileAppIds == null) return result;
            foreach (string appId in profileAppIds)
            {
                if (IsLinked(appId, links) && ChoiceForApp(appId, links, availableChoiceIds) == null) continue;
                result.Add(appId);
            }
            return result;
        }
    }
}
