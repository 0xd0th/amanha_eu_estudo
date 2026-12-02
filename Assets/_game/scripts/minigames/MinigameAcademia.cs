using System.Collections;
using AmanhaEuEstudo.Flow;
using AmanhaEuEstudo.Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Gym session coordinator: owns selection and delegates gameplay to the chosen exercise prefab.
public class MinigameAcademia : MinigameBase
{
    public TMP_Text textoInstrucao,textoTempo,textoScore;
    public Slider sliderProgresso;
    [SerializeField] private GymConfig config;
    [SerializeField] private GymIntroView introductionPrefab;
    [SerializeField] private GymExerciseMinigame[] exercisePrefabs;
    private GymExerciseMinigame exercise;
    private MinigameSkin skin;
    private GymMachineView machineView;
    private bool managed,published;
    public bool CompletedWorkout=>exercise!=null&&exercise.CompletedWorkout;
    public void ConfigureManaged(){managed=true;}
    public void BindSkin(MinigameSkin value)
    {skin=value;machineView=value.GetComponent<GymMachineView>();}
    private void Start(){if(!managed)StartCoroutine(Standalone());}
    private IEnumerator Standalone()
    {
        yield return PrepareMachines("JOGADOR");
        yield return new WaitForSeconds(3);
        IniciarMinigame();
    }
    public IEnumerator PrepareMachines(string playerName)
    {
        if(config==null||introductionPrefab==null||exercisePrefabs==null||exercisePrefabs.Length!=config.machines.Length)
            throw new System.InvalidOperationException("Academia: configure introdução, máquinas e prefabs dos exercícios.");
        int selected=-1;
        var intro=Instantiate(introductionPrefab,transform);
        intro.Show(config,playerName,index=>selected=index);
        yield return new WaitUntil(()=>selected>=0);
        Destroy(intro.gameObject);
        if(selected>=exercisePrefabs.Length||exercisePrefabs[selected]==null)
            throw new System.InvalidOperationException("Academia: exercício selecionado não configurado.");
        exercise=Instantiate(exercisePrefabs[selected],transform);
        exercise.Bind(skin!=null?skin.Slider:sliderProgresso,skin!=null?skin.TimeText:textoTempo,skin!=null?skin.ScoreText:textoScore);
        exercise.OnMinigameCompleted+=HandleResult;
        if(machineView!=null)machineView.ShowMachine(config.machines[selected].tube,skin.Slider,exercise.RedThreshold,exercise.TargetThreshold,config.machines[selected].background);
    }
    public override void IniciarMinigame()
    {if(exercise==null)return;published=false;exercise.IniciarMinigame();}
    public override void FinalizarMinigame(){if(exercise!=null)exercise.FinalizarMinigame();}
    private void HandleResult(MinigameResult result)
    {if(published)return;published=true;OnMinigameCompleted?.Invoke(result);}
    private void OnDestroy(){if(exercise!=null)exercise.OnMinigameCompleted-=HandleResult;}
}
