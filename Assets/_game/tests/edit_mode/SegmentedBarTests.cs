using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.UI;
using NUnit.Framework;
namespace AmanhaEuEstudo.Tests
{
    public class SegmentedBarTests
    {
        [TestCase(0,0,0)] [TestCase(5,0,.5f)] [TestCase(10,0,1)]
        [TestCase(10,1,0)] [TestCase(25,2,.5f)] [TestCase(99,9,.9f)]
        [TestCase(100,9,1)] [TestCase(-10,0,0)] [TestCase(110,9,1)]
        public void EachCellHoldsTenPoints(float value,int cell,float expected)
            => Assert.That(SegmentedBarMath.Fill(value/100f,cell),Is.EqualTo(expected).Within(.00001f));
        [TestCase(StatType.Psychological, "#F3898B")]
        [TestCase(StatType.Intelligence, "#102B42")]
        [TestCase(StatType.Health, "#490100")]
        public void PrefabHasTenCellsAndPreservesEmptyArtwork(StatType stat, string hex)
        {
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_game/prefabs/ui/StatBar.prefab");
            var config=AssetDatabase.LoadAssetAtPath<HudConfig>("Assets/_game/data/game_rules/HudConfig.asset");
            var instance=Object.Instantiate(prefab);
            try
            {
                var view=instance.GetComponent<StatBarView>();view.Configure(config,stat,0,100);
                var segment=instance.GetComponentInChildren<SegmentedBarFill>();
                var cells=segment.GetComponentsInChildren<Image>();Assert.AreEqual(10,cells.Length);
                ColorUtility.TryParseHtmlString(hex,out var expected);
                view.SetInstant(25);
                Assert.That(cells[2].rectTransform.rect.width,Is.EqualTo(cells[0].rectTransform.rect.width*.5f).Within(.001f));
                Assert.AreEqual(0,cells[3].rectTransform.rect.width);
                foreach(var cell in cells)Assert.AreEqual(expected,cell.color);
                view.SetInstant(-10);Assert.AreEqual(0,view.DisplayedValue);
                foreach(var cell in cells)Assert.AreEqual(0,cell.rectTransform.rect.width);
                var back=instance.transform.Find("Frame/Background").GetComponent<Image>();
                Assert.IsTrue(back.enabled);Assert.AreEqual(Color.white,back.color);Assert.IsNotNull(back.sprite);
                view.SetInstant(110);Assert.AreEqual(100,view.DisplayedValue);
                foreach(var cell in cells)Assert.That(cell.rectTransform.rect.width,Is.EqualTo(cell.rectTransform.rect.height).Within(.001f));
            }
            finally {Object.DestroyImmediate(instance);}
        }
        [TestCase(StatType.Psychological,212)] [TestCase(StatType.Intelligence,212)] [TestCase(StatType.Health,212)]
        [TestCase(StatType.Psychological,400)] [TestCase(StatType.Intelligence,400)] [TestCase(StatType.Health,400)]
        public void EveryBarUsesTheSameFixedGap(StatType stat, int width)
        {
            var instance=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_game/prefabs/ui/StatBar.prefab"));
            try
            {
                ((RectTransform)instance.transform).sizeDelta=new Vector2(width,104);
                var view=instance.GetComponent<StatBarView>();
                view.Configure(AssetDatabase.LoadAssetAtPath<HudConfig>("Assets/_game/data/game_rules/HudConfig.asset"),stat,0,100);
                view.SetInstant(100);
                var cells=instance.GetComponentInChildren<SegmentedBarFill>().GetComponentsInChildren<Image>();
                var positions=new Vector2[10];
                Assert.Greater(cells[0].rectTransform.rect.width,0);
                for(int i=0;i<10;i++)positions[i]=cells[i].rectTransform.anchoredPosition;
                for(int i=1;i<10;i++)
                {
                    float gap=positions[i].x-positions[i-1].x-cells[i-1].rectTransform.rect.width;
                    Assert.That(gap,Is.EqualTo(3).Within(.0001f));
                }
                view.SetInstant(25);
                for(int i=0;i<10;i++)Assert.AreEqual(positions[i],cells[i].rectTransform.anchoredPosition);
            }
            finally {Object.DestroyImmediate(instance);}
        }
        [Test]
        public void CellValuesSumToTheClippedStatus()
        {
            for(int value=-5;value<=105;value++)
            {
                float sum=0;
                for(int i=0;i<10;i++)sum+=SegmentedBarMath.Fill(value/100f,i)*10;
                Assert.That(sum,Is.EqualTo(System.Math.Min(100,System.Math.Max(0,value))).Within(.0001f));
            }
        }
    }
}
