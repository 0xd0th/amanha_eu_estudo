using AmanhaEuEstudo.Art;
using UnityEngine;

namespace AmanhaEuEstudo.EditorTools
{
    // The list of art slots of the screens that already exist. New screens add their slots here.
    internal static class ArtSlotCatalogDefinitions
    {
        internal struct Definition
        {
            public string id;
            public ArtKind kind;
            public string description;
            public string whereUsed;
            public string frame;
            public Color color;
            // Used when there is no old sprite to take the size from.
            public Vector2Int size;
        }

        private static readonly Color Heart = new Color(0.86f, 0.25f, 0.30f);
        private static readonly Color Brain = new Color(0.90f, 0.45f, 0.75f);
        private static readonly Color People = new Color(0.30f, 0.55f, 0.95f);
        private static readonly Color Room = new Color(0.24f, 0.28f, 0.40f);
        private static readonly Color Person = new Color(0.35f, 0.62f, 0.45f);
        private static readonly Color Symbol = new Color(0.95f, 0.75f, 0.20f);
        private static readonly Color Panel = new Color(0.92f, 0.92f, 0.92f);
        private static readonly Color Dark = new Color(0.35f, 0.35f, 0.42f);

        internal static readonly Definition[] All =
        {
            Ui("hud.bar_fill", "Preenchimento genérico de barra", "HUD", "04", Panel, 64, 16),
            Ui("hud.bar_physical", "Barra do coração (F), com ícone", "HUD", "04, 14", Heart, 212, 56),
            Ui("hud.bar_psychological", "Barra do cérebro (P), com ícone", "HUD", "04, 14", Brain, 212, 56),
            Ui("hud.bar_social", "Barra das pessoas (S), com ícone", "HUD", "04, 14", People, 212, 56),
            Icon("hud.icon_physical", "Ícone do coração", "HUD", "04", Heart),
            Icon("hud.icon_psychological", "Ícone do cérebro", "HUD", "04", Brain),
            Icon("hud.icon_social", "Ícone das pessoas", "HUD", "04", People),
            Icon("hud.calendar", "Calendário vazio", "HUD", "04", Panel),
            Icon("hud.study_pile", "Pilha de livros (estudo)", "HUD", "04, 09", Symbol),
            Character("hud.portrait_0", "Retrato, estado 1", "HUD", "09"),
            Character("hud.portrait_1", "Retrato, estado 2", "HUD", "09"),
            Character("hud.portrait_2", "Retrato, estado 3", "HUD", "09"),

            Ui("ui.choice_bubble", "Balão branco de escolha", "hub e diálogos", "22-28", Panel, 460, 160),
            Ui("ui.dialog_button", "Botão de diálogo", "confirmação", "08", Panel, 250, 120),
            Ui("ui.speech_balloon", "Balão de fala", "academia", "38", Panel, 600, 220),
            Character("ui.hand_phone", "Mão segurando o celular", "telas com celular", "07, 54"),

            Background("title.background", "Fundo da tela inicial", "título", "07"),
            Character("title.hand_phone", "Mão com celular do título", "título", "07"),
            Ui("title.name_field", "Campo do nome", "título", "08", Dark, 600, 100),
            Ui("title.new_game", "Botão NOVO JOGO", "título", "07", Dark, 500, 110),
            Ui("title.continue", "Botão CONTINUAR", "título", "07", Dark, 500, 110),
            Ui("title.start", "Botão INICIAR", "título", "08", Symbol, 500, 110),
            Icon("title.icon_settings", "Engrenagem", "título", "07", Dark),
            Icon("title.icon_exit", "Ícone de saída", "título", "07", Dark),

            Background("home.bg_morning", "Casa de manhã", "02_home", "14, 22-28"),
            Background("home.bg_afternoon", "Fundo da tarde", "02_home", "37"),
            Background("home.bg_night", "Casa à noite", "02_home", "51"),

            Icon("phone.status_psychological", "Indicador do cérebro", "telefone", "14", Brain),
            Icon("phone.status_social", "Indicador das pessoas", "telefone", "14", People),
            Icon("phone.status_physical", "Indicador do coração", "telefone", "14", Heart),
            Icon("phone.app_college", "App faculdade", "telefone", "14", Dark),
            Icon("phone.app_gym", "App academia", "telefone", "14", Dark),
            Icon("phone.app_uber", "App transporte", "telefone", "14", Dark),
            Icon("phone.app_instagram", "App Instagram", "telefone", "14", Dark),
            Icon("phone.app_tiktok", "App TikTok", "telefone", "14", Dark),
            Icon("phone.app_spark", "App Spark", "telefone", "14", Dark),
            Icon("phone.opt_settings", "Atalho de opções", "telefone", "14", Dark),
            Icon("phone.opt_accessibility", "Atalho de acessibilidade", "telefone", "14", Dark),
            Icon("phone.opt_exit", "Atalho de saída", "telefone", "14", Dark),

            Character("gym.trainer", "Treinador", "academia", "38"),
            Icon("gym.machine_treadmill", "Esteira", "academia", "40", Dark),
            Icon("gym.machine_fly", "Voador", "academia", "40", Dark),
            Icon("gym.machine_dumbbell", "Halteres", "academia", "40", Dark),
            Background("gym.room_background", "Salão da academia", "academia", "39"),
            Background("gym.pov_background", "Ponto de vista na máquina", "academia", "50"),
            Character("gym.pov_hands", "Mãos no puxador", "academia", "50"),
            Icon("gym.space_arrow", "Seta da tecla de espaço", "instruções", "52", Symbol),
            Icon("gym.space_key", "Tecla de espaço", "instruções", "52", Panel),
            Ui("gym.tube_0_0", "Barra vertical, máquina 1, parte 1", "academia", "42-49", Dark, 120, 600),
            Ui("gym.tube_0_1", "Barra vertical, máquina 1, parte 2", "academia", "42-49", Dark, 120, 600),
            Ui("gym.tube_1_0", "Barra vertical, máquina 2, parte 1", "academia", "42-49", Dark, 120, 600),
            Ui("gym.tube_1_1", "Barra vertical, máquina 2, parte 2", "academia", "42-49", Dark, 120, 600),
            Ui("gym.tube_2_0", "Barra vertical, máquina 3, parte 1", "academia", "42-49", Dark, 120, 600),
            Ui("gym.tube_2_1", "Barra vertical, máquina 3, parte 2", "academia", "42-49", Dark, 120, 600),

            Ui("aula.focus_fill", "Preenchimento da barra de foco", "aula (fora do fluxo)", "36", Symbol, 400, 40),
            Ui("aula.focus_track", "Trilho da barra de foco", "aula (fora do fluxo)", "36", Dark, 400, 40),
            Background("aula.background", "Sala de computadores", "aula (fora do fluxo)", "36"),
            Icon("aula.monitor", "Monitor", "aula (fora do fluxo)", "36", Dark),
            Character("boss_nakara", "Prof. Nakara. DIVERGÊNCIA: o quadro 63 mostra tronco nu com faixa vermelha; "
                + "o GDD descreve camisa regata e caneta vermelha", "prova e finais", "63"),
            Ui("boss.final_day_background", "Fundo vermelho do dia da avaliação", "antes da prova", "62",
                new Color(0.91f, 0.28f, 0.30f), 1920, 1080),
            Background("ending.victory_background", "Fundo do final de aprovação", "09_ending", "-"),
            Background("ending.defeat_background", "Fundo do final de reprovação", "09_ending", "-"),

            Background("doom.background", "Fundo do doomscrolling", "doomscroll (fora do fluxo)", "54"),
            Icon("doom.symbol", "Símbolo zZ", "doomscroll (fora do fluxo)", "53", Symbol),
        };

        private static Definition Make(string id, ArtKind kind, string description, string whereUsed,
            string frame, Color color, int width, int height)
        {
            return new Definition
            {
                id = id, kind = kind, description = description, whereUsed = whereUsed, frame = frame,
                color = color, size = new Vector2Int(width, height),
            };
        }

        private static Definition Background(string id, string description, string whereUsed, string frame)
        {
            return Make(id, ArtKind.Background, description, whereUsed, frame, Room, 1920, 1080);
        }

        private static Definition Character(string id, string description, string whereUsed, string frame)
        {
            return Make(id, ArtKind.Character, description, whereUsed, frame, Person, 400, 600);
        }

        private static Definition Icon(string id, string description, string whereUsed, string frame, Color color)
        {
            return Make(id, ArtKind.Icon, description, whereUsed, frame, color, 128, 128);
        }

        private static Definition Ui(string id, string description, string whereUsed, string frame, Color color,
            int width, int height)
        {
            return Make(id, ArtKind.Ui, description, whereUsed, frame, color, width, height);
        }
    }
}
