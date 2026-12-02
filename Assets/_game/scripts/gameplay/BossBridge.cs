using System.Collections;
using AmanhaEuEstudo.Art;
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
        private TutorialConfig tutorial;

        // Called right after the scene loads, before the Start of its scripts.
        public static void TryAttach(Scene scene, GameRoot root)
        {
            var flow = root.Flow;
            if (SceneSearch.First<ComputerExamController>(scene) != null) return;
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
            combat.bossMaxHealth *= ExamDifficulty.Multiplier(config.rules, manager.Balance,
                manager.Match.Get(Core.Meter.Study));
            ShowBossArt(scene);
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

        private void ShowBossArt(Scene scene)
        {
            if (!config.bossArt.IsSet) return;
            var target = SceneSearch.Transform(scene, config.bossObjectName);
            var image = target != null ? target.GetComponent<Image>() : null;
            if (image == null) return;
            var slot = image.GetComponent<ArtSlotImage>();
            if (slot == null) slot = image.gameObject.AddComponent<ArtSlotImage>();
            slot.SetSlot(config.bossArt.catalog, config.bossArt.slotId);
        }

        // Import only the exam tutorial; keep nova-mecanica's boss art, UI and combat rules.
        private IEnumerator Explain()
        {
            yield return new WaitUntil(() => !flow.IsBlocked);
            if (finished || !flow.BeginTutorial()) yield break;
            var texts = new BossHudTexts();
            tutorial = ScriptableObject.CreateInstance<TutorialConfig>();
            tutorial.title = texts.tutorialTitle;
            tutorial.startLabel = texts.tutorialStart;
            tutorial.pages = new TutorialPage[texts.tutorial.Length];
            int study = flow.Manager.Match.Get(Core.Meter.Study);
            for (int i = 0; i < texts.tutorial.Length; i++)
            {
                var page = texts.tutorial[i];
                tutorial.pages[i] = new TutorialPage(page.title, string.Format(page.text, study,
                    Mathf.CeilToInt(combat.bossMaxHealth), Mathf.CeilToInt(combat.maxHealth),
                    Mathf.CeilToInt(combat.maxFocus)), false);
            }
            var view = TutorialView.Show(tutorial, combat.healthText != null ? combat.healthText.font : null);
            yield return new WaitUntil(() => view == null);
            flow.EndTutorial();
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
