using System;
using UnityEngine;

namespace AmanhaEuEstudo.Flow
{
    // Order of the machine buttons in the gym: puller, treadmill, dumbbells.
    public enum GymExerciseKind
    {
        Puller,
        Treadmill,
        Dumbbells,
    }

    // Instruction shown before the exercise. "{0}" and "{1}" are the targets of the exercise.
    [Serializable]
    public class GymExerciseTexts
    {
        [TextArea] public string firstLine;
        [TextArea] public string secondLine;
        [Tooltip("Written above the bar while playing: {0} seconds left, {1} progress, {2} target, {3} mistakes.")]
        public string status;
    }

    // Hold to lift, release to lower.
    [Serializable]
    public class PullerSettings
    {
        [Min(1)] public int repetitions = 8;
        [Min(0.1f)] public float riseSpeed = 0.7f;
        [Min(0.1f)] public float fallSpeed = 0.7f;
        [Range(0.5f, 0.95f)] public float topZone = 0.75f;
        [Range(0.05f, 0.5f)] public float bottomZone = 0.25f;
        public GymExerciseTexts texts = new GymExerciseTexts
        {
            firstLine = "SEGURE <color=#FFD21F>ESPAÇO</color> PARA SUBIR\nE SOLTE PARA DESCER",
            secondLine = "FAÇA {0} REPETIÇÕES ENTRE AS\nFAIXAS. NÃO BATA NO TOPO",
            status = "{0}s   REPETIÇÕES {1}/{2}",
        };
    }

    // Alternate the two feet to keep the speed inside a zone that moves.
    [Serializable]
    public class TreadmillSettings
    {
        [Min(1f)] public float secondsInZone = 15f;
        [Range(0f, 1f)] public float startSpeed = 0.2f;
        [Min(0.01f)] public float stepGain = 0.09f;
        [Min(0f)] public float stumbleLoss = 0.2f;
        [Min(0f)] public float decay = 0.3f;
        [Range(0.1f, 0.6f)] public float zoneSize = 0.3f;
        [Tooltip("Centers of the zone, one after the other.")]
        public float[] zoneCenters = { 0.5f, 0.7f, 0.4f, 0.65f, 0.55f };
        [Min(1f)] public float secondsPerZone = 6f;
        [Min(0.01f)] public float zoneSpeed = 0.25f;
        public GymExerciseTexts texts = new GymExerciseTexts
        {
            firstLine = "ALTERNE <color=#FFD21F>A</color> E <color=#FFD21F>D</color> PARA CORRER\nNA FAIXA VERDE",
            secondLine = "FIQUE {0}s NA FAIXA. REPETIR\nA TECLA FAZ VOCÊ TROPEÇAR",
            status = "{0}s   NA FAIXA {1}/{2}s",
        };
    }

    // A marker goes up and down: press when it crosses the zone.
    [Serializable]
    public class DumbbellSettings
    {
        [Min(1)] public int hits = 8;
        [Min(1)] public int allowedMisses = 3;
        [Min(0.1f)] public float startSpeed = 0.6f;
        [Min(0f)] public float speedPerHit = 0.06f;
        [Range(0.1f, 0.9f)] public float zoneCenter = 0.65f;
        [Range(0.05f, 0.5f)] public float zoneSize = 0.2f;
        public GymExerciseTexts texts = new GymExerciseTexts
        {
            firstLine = "APERTE <color=#FFD21F>ESPAÇO</color> QUANDO A\nLINHA ESTIVER NO VERDE",
            secondLine = "FAÇA {0} ACERTOS. COM\n{1} ERROS, O TREINO ACABA",
            status = "{0}s   ACERTOS {1}/{2}   ERROS {3}",
        };
    }

    // Balance and texts of the three exercises. The values above apply while the asset does not exist.
    [CreateAssetMenu(fileName = ResourceName, menuName = "Amanhã eu estudo/Gym Exercises")]
    public class GymExercisesConfig : ScriptableObject
    {
        public const string ResourceName = "gym_exercises";

        [Min(5f)] public float duration = 30f;
        [Min(0f)] public float instructionDuration = 5f;
        public PullerSettings puller = new PullerSettings();
        public TreadmillSettings treadmill = new TreadmillSettings();
        public DumbbellSettings dumbbells = new DumbbellSettings();

        public static GymExercisesConfig LoadOrDefault()
        {
            var asset = Resources.Load<GymExercisesConfig>(ResourceName);
            return asset != null ? asset : CreateInstance<GymExercisesConfig>();
        }

        public GymExerciseRules CreateRules(GymExerciseKind kind)
        {
            switch (kind)
            {
                case GymExerciseKind.Treadmill: return new TreadmillRules(treadmill, duration);
                case GymExerciseKind.Dumbbells: return new DumbbellRules(dumbbells, duration);
                default: return new PullerRules(puller, duration);
            }
        }

        public GymExerciseTexts TextsOf(GymExerciseKind kind)
        {
            switch (kind)
            {
                case GymExerciseKind.Treadmill: return treadmill.texts;
                case GymExerciseKind.Dumbbells: return dumbbells.texts;
                default: return puller.texts;
            }
        }
    }
}
