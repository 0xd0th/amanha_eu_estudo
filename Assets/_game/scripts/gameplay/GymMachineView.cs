using AmanhaEuEstudo.Flow;
using UnityEngine;
using UnityEngine.UI;
namespace AmanhaEuEstudo.Gameplay
{
    public sealed class GymMachineView : MonoBehaviour
    {
        [SerializeField] private GameObject introLayer,machineLayer;
        [SerializeField] private TubeBarView tube;
        public void ShowMachine(TubeStyle style,Slider source,float red,float target)
        {
            if(introLayer!=null)introLayer.SetActive(false);
            if(machineLayer!=null)machineLayer.SetActive(true);
            if(tube!=null)tube.Apply(style,source,red,target);
        }
    }
}
