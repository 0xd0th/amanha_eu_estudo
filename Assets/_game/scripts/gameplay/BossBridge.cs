using System.Collections;
using AmanhaEuEstudo.Flow;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace AmanhaEuEstudo.Gameplay
{
    // Connects the combat of the exam scene to the match, without editing that scene: baseline of the
    // player, boss health by study, and one terminal result.
    public class BossBridge : MonoBehaviour
    {
        private GameFlowController flow;
        private BossConfig config;
        private TurnBasedManager combat;
        private bool armed;
        private bool finished;
        private BossHudView view;
        private TutorialConfig tutorial;
        private int study;

        // Called right after the scene loads, before the Start of its scripts.
        public static void TryAttach(Scene scene, GameRoot root)
        {
            var flow = root.Flow;
            if (!flow.IsExamRunning || scene.name != flow.Boss.examScene) return;
            var host = new GameObject("BossBridge");
            SceneManager.MoveGameObjectToScene(host, scene);
            host.AddComponent<BossBridge>().Init(flow, scene);
        }

        private void Init(GameFlowController newFlow, Scene scene)
        {
            flow = newFlow;
            config = flow.Boss;
            combat = SceneSearch.First<TurnBasedManager>(scene);
            if (combat == null)
            {
                Debug.LogError($"No combat found in {scene.name}; going back to the menu.", this);
                StartCoroutine(AbortWhenReady());
                return;
            }

            PreparePlayer();
            var manager = flow.Manager;
            study = manager.Match.Get(Core.Meter.Study);
            combat.bossMaxHealth *= ExamDifficulty.Multiplier(config.rules, manager.Balance, study);
            ShowScreen(scene);
        }

        // Replaces the canvas of the scene, which is laid out for a fixed small window, keeping its art.
        private void ShowScreen(Scene scene)
        {
            var background = SpriteOf(scene, "Fundo");
            var boss = config.bossArt.IsSet && config.bossArt.catalog.HasArt(config.bossArt.slotId)
                ? config.bossArt.catalog.ResolveSprite(config.bossArt.slotId)
                : SpriteOf(scene, config.bossObjectName);
            foreach (var canvas in SceneSearch.All<Canvas>(scene)) canvas.enabled = false;

            var host = new GameObject("BossHud", typeof(RectTransform));
            SceneManager.MoveGameObjectToScene(host, scene);
            view = host.AddComponent<BossHudView>();
            view.Build(combat, config.hud, background, boss);
        }

        private static Sprite SpriteOf(Scene scene, string objectName)
        {
            var target = SceneSearch.Transform(scene, objectName);
            var image = target != null ? target.GetComponent<Image>() : null;
            return image != null ? image.sprite : null;
        }

        // The combat reads PlayerStatus in its Start; the scene has none.
        private void PreparePlayer()
        {
            var status = PlayerStatus.Instance != null
                ? PlayerStatus.Instance
                : new GameObject("PlayerStatus").AddComponent<PlayerStatus>();
            status.vitalityPercentage = config.vitality;
            status.strengthPercentage = config.strength;
            status.intelligencePercentage = config.intelligence;
        }

        // Every time the exam is entered. The combat only moves on an action, so nothing runs meanwhile.
        private IEnumerator Explain()
        {
            yield return new WaitUntil(() => !flow.IsBlocked);
            var texts = config.hud;
            if (finished || texts.tutorial == null || texts.tutorial.Length == 0) yield break;

            tutorial = ScriptableObject.CreateInstance<TutorialConfig>();
            tutorial.title = texts.tutorialTitle;
            tutorial.startLabel = texts.tutorialStart;
            tutorial.pages = new TutorialPage[texts.tutorial.Length];
            for (int i = 0; i < texts.tutorial.Length; i++)
            {
                var page = texts.tutorial[i];
                tutorial.pages[i] = new TutorialPage(page.title, string.Format(page.text, study,
                    Mathf.CeilToInt(combat.bossMaxHealth), Mathf.CeilToInt(combat.maxHealth),
                    Mathf.CeilToInt(combat.maxFocus)), false);
            }
            TutorialView.Show(tutorial, combat.healthText != null ? combat.healthText.font : null);
        }

        private void OnDestroy()
        {
            if (tutorial != null) Destroy(tutorial);
        }

        private IEnumerator AbortWhenReady()
        {
            yield return new WaitUntil(() => !flow.IsBlocked);
            flow.AbortExam();
        }

        // After the buttons and the delayed boss turn of this frame.
        private void LateUpdate()
        {
            if (finished || combat == null) return;
            // Both health values are zero until the combat starts.
            if (!armed)
            {
                armed = combat.currentHealth > 0f && combat.bossCurrentHealth > 0f;
                // The values of the match are known now: explain the fight before the first action.
                if (armed) StartCoroutine(Explain());
                return;
            }
            var outcome = BattleWatch.Check(combat.currentHealth, combat.bossCurrentHealth);
            if (outcome != BattleOutcome.None) Finish(outcome);
        }

        // Cancels the pending boss turn and the message queue, and removes the actions.
        private void Finish(BattleOutcome outcome)
        {
            finished = true;
            combat.CancelInvoke();
            combat.StopAllCoroutines();
            if (combat.mainActionsPanel != null) combat.mainActionsPanel.SetActive(false);
            if (combat.skillsPanel != null) combat.skillsPanel.SetActive(false);
            combat.UpdateHUD();
            if (view != null) view.End();
            if (combat.battleLogText != null)
                combat.battleLogText.text = outcome == BattleOutcome.Victory ? config.victoryLog : config.defeatLog;
            StartCoroutine(Publish(outcome));
        }

        private IEnumerator Publish(BattleOutcome outcome)
        {
            yield return new WaitForSecondsRealtime(config.resultDelay);
            yield return new WaitUntil(() => !flow.IsBlocked);
            flow.FinishExam(outcome);
        }
    }
}
