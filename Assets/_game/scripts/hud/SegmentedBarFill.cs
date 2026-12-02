using UnityEngine;
using UnityEngine.UI;

namespace AmanhaEuEstudo.UI
{
    [ExecuteAlways]
    public sealed class SegmentedBarFill : MonoBehaviour
    {
        [SerializeField] private Image[] cells;
        [SerializeField, Min(0)] private int spacing = 3;
        [SerializeField] private Rect area = new Rect(.35f,.32f,.59f,.28f);
        [SerializeField] private Color color = Color.white;
        [SerializeField, Range(0,1)] private float amount = .5f;
        public void Configure(Rect normalizedArea, Color fillColor)
        {
            area = normalizedArea; color = fillColor; Refresh();
        }
        public void SetAmount(float value) { amount = Mathf.Clamp01(value); Refresh(); }
        public void SetAmount(float value, Color tint)
        {
            amount = Mathf.Clamp01(value); color = tint; Refresh();
        }
        public void BuildCells()
        {
            if (cells != null && cells.Length == SegmentedBarMath.Count) return;
            cells = new Image[SegmentedBarMath.Count];
            for (int i=0;i<cells.Length;i++)
            {
                var host = new GameObject($"Segment{i+1:00}",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));
                host.transform.SetParent(transform,false);
                cells[i] = host.GetComponent<Image>();
                cells[i].raycastTarget=false;
                cells[i].type=Image.Type.Simple;
                cells[i].fillMethod=Image.FillMethod.Horizontal;
                cells[i].fillOrigin=(int)Image.OriginHorizontal.Left;

            }
            Refresh();
        }
        private void OnEnable() { Refresh(); }
        private void OnRectTransformDimensionsChange() { Refresh(); }
        private void Refresh()
        {
            if(cells==null || cells.Length!=SegmentedBarMath.Count)return;
            var parent=(RectTransform)transform;
            var size=parent.rect.size;
            float width=size.x*area.width, height=size.y*area.height;
            // One fixed, whole-unit gap across all bars; do not distribute fractional leftover space.
            float gap=Mathf.Min(Mathf.Max(0,spacing),Mathf.Max(0,Mathf.Floor(width/(SegmentedBarMath.Count-1))));
            float side=Mathf.Max(0,Mathf.Floor(Mathf.Min(height,(width-gap*(SegmentedBarMath.Count-1))/SegmentedBarMath.Count)));
            float stride=side+gap;
            float used=side*SegmentedBarMath.Count+gap*(SegmentedBarMath.Count-1);
            float left=Mathf.Round(size.x*area.x+(width-used)*.5f);
            for(int i=0;i<cells.Length;i++)
            {
                if(cells[i]==null)continue;
                var rt=cells[i].rectTransform;rt.anchorMin=rt.anchorMax=Vector2.zero;rt.pivot=new Vector2(0,.5f);
                rt.anchoredPosition=new Vector2(left+i*stride,size.y*(area.y+area.height*.5f));
                rt.sizeDelta=new Vector2(side*SegmentedBarMath.Fill(amount,i),side);
                cells[i].color=color;
                cells[i].fillAmount=SegmentedBarMath.Fill(amount,i);
            }
        }
    }
}
