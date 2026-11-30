using AmanhaEuEstudo.Core;
using UnityEngine.SceneManagement;
namespace AmanhaEuEstudo.Gameplay
{
    public sealed class StandardMinigameDriver : MinigameDriver
    {
        private MinigameBase game;
        public override bool Initialize(GameFlowController flow,Scene scene,PendingMinigame pending)
        {game=SceneSearch.First<MinigameBase>(scene);game.OnMinigameCompleted+=Result;return true;}
        public override bool ApplySkin(MinigameSkin skin)
        {
            if(!(game is MinigameAula lesson))return false;
            lesson.textoInstrucao=null;lesson.textoTempo=skin.TimeText;lesson.textoScore=skin.ScoreText;lesson.barraFoco=skin.Slider;return true;
        }
        private void Result(MinigameResult result){Publish(MinigameOutcome.None,result.NormalizedScore);}
        private void OnDestroy(){if(game!=null)game.OnMinigameCompleted-=Result;}
    }
}
