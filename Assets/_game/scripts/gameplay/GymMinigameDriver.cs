using System.Collections;
using AmanhaEuEstudo.Core;
using UnityEngine.SceneManagement;
namespace AmanhaEuEstudo.Gameplay
{
    public sealed class GymMinigameDriver : MinigameDriver
    {
        private MinigameAcademia game;
        private string player;
        public override bool RunsDuringInstruction=>false;
        public override bool Initialize(GameFlowController flow,Scene scene,PendingMinigame pending)
        {game=SceneSearch.First<MinigameAcademia>(scene);player=flow.PlayerName;game.ConfigureManaged();game.OnMinigameCompleted+=Result;return true;}
        public override bool ApplySkin(MinigameSkin skin){game.BindSkin(skin);return true;}
        public override IEnumerator Prepare(){yield return game.PrepareMachines(player);}
        public override void BeginPlay(){game.IniciarMinigame();}
        private void Result(MinigameResult result){Publish(MinigameOutcome.Gym(game.CompletedWorkout),result.NormalizedScore);}
        private void OnDestroy(){if(game!=null)game.OnMinigameCompleted-=Result;}
    }
}
