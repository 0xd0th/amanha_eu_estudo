using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace AmanhaEuEstudo.Gameplay
{
    // Redirects "voltar ao menu" of the existing PauseManager to the game flow ("SALVAR O JOGO?"),
    // at runtime, without changing its script or scene.
    public static class PauseMenuAdapter
    {
        public static void Attach(Scene scene, GameRoot root)
        {
            if (SceneSearch.First<PauseManager>(scene) == null) return;
            foreach (var button in SceneSearch.All<Button>(scene))
            {
                var click = button.onClick;
                for (int i = 0; i < click.GetPersistentEventCount(); i++)
                {
                    var pause = click.GetPersistentTarget(i) as PauseManager;
                    if (pause == null ||
                        click.GetPersistentMethodName(i) != nameof(PauseManager.VoltarAoMenuPrincipal)) continue;
                    click.SetPersistentListenerState(i, UnityEventCallState.Off);
                    click.AddListener(() => HandleReturn(root, pause));
                }
            }
        }

        private static void HandleReturn(GameRoot root, PauseManager pause)
        {
            // Off while the question is open, so Esc does not resume the game underneath.
            pause.enabled = false;
            root.Flow.RequestReturnToMenu(() => root.StartCoroutine(Reenable(pause)));
        }

        // Next frame: the same Esc that dismissed the question must not reach the pause script.
        private static IEnumerator Reenable(PauseManager pause)
        {
            yield return null;
            if (pause != null) pause.enabled = true;
        }
    }
}
