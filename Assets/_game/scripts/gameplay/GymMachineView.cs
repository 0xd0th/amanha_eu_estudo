using AmanhaEuEstudo.Flow;
using UnityEngine;
using UnityEngine.UI;
namespace AmanhaEuEstudo.Gameplay
{
    public sealed class GymMachineView : MonoBehaviour
    {
        [SerializeField] private GameObject introLayer,machineLayer;
        [SerializeField] private TubeBarView tube;
        [SerializeField] private Image machineBackground;
        [SerializeField] private GameObject machineForeground;
        private Sprite defaultBackground;
        private void Awake(){if(machineBackground!=null)defaultBackground=machineBackground.sprite;}
        public void ShowMachine(TubeStyle style,Slider source,float red,float target,Sprite background=null)
        {
            if(introLayer!=null)introLayer.SetActive(false);
            if(machineLayer!=null)machineLayer.SetActive(true);
            if(machineBackground!=null)
            {
                machineBackground.sprite=background!=null?background:defaultBackground;
                var fitter=machineBackground.GetComponent<AspectRatioFitter>();
                if(fitter!=null&&machineBackground.sprite!=null)
                    fitter.aspectRatio=machineBackground.sprite.rect.width/machineBackground.sprite.rect.height;
            }
            // Complete backgrounds already include the exercise POV; keep the old hands only for the puller.
            if(machineForeground!=null)machineForeground.SetActive(background==null);
            if(tube!=null)tube.Apply(style,source,red,target);
        }
    }
}
