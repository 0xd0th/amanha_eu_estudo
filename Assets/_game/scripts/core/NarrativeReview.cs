using System.Collections.Generic;
using System.Linq;

namespace AmanhaEuEstudo.Core
{
    // Authoring review, separate from the structural validator that allows partial prototypes.
    public static class NarrativeReview
    {
        public static List<string> Review(CatalogData catalog, BalanceRules balance, bool completeSchedule = true)
        {
            var errors = CatalogValidator.Validate(catalog, balance);
            if (catalog == null || balance == null) return errors;
            foreach (var slot in balance.Schedule())
            {
                var current = catalog.EventAt(slot.day,slot.stage);
                if (current == null)
                {
                    if (completeSchedule) errors.Add($"Falta evento: dia {slot.day}, {slot.stage}.");
                    continue;
                }
                foreach (var option in current.alternatives ?? new AlternativeDefinition[0])
                {
                    if (option == null || option.hidden) continue;
                    if (string.IsNullOrWhiteSpace(option.text)) errors.Add($"{current.id}/{option.id}: alternativa sem texto.");
                    if (string.IsNullOrWhiteSpace(option.consequence)) errors.Add($"{current.id}/{option.id}: falta consequência narrativa.");
                }
                if (current.stage != DayStage.Morning) continue;
                var conversation = catalog.ConversationOf(current.day);
                if (conversation == null && completeSchedule) errors.Add($"Dia {current.day}: falta conversa da manhã.");

            }
            int roundSize = (balance.quiz ?? new QuizRoundRules()).questionsPerRound;
            if ((catalog.questions ?? new QuizQuestion[0]).Length < roundSize)
                errors.Add($"O banco precisa de pelo menos {roundSize} perguntas para sortear uma rodada.");
            var questionIds = new HashSet<string>();
            foreach (var question in catalog.questions ?? new QuizQuestion[0])
            {
                if (question == null) { errors.Add("Pergunta nula."); continue; }
                if (string.IsNullOrWhiteSpace(question.id) || !questionIds.Add(question.id)) errors.Add("Pergunta com ID vazio ou repetido.");
                if (!System.Enum.IsDefined(typeof(QuestionDifficulty), question.difficulty)) errors.Add($"{question.id}: dificuldade inválida.");
                if (string.IsNullOrWhiteSpace(question.prompt)) errors.Add($"{question.id}: enunciado vazio.");
                if (question.options == null || question.options.Length < 3 || question.options.Length > 4 || question.options.Any(string.IsNullOrWhiteSpace))
                    errors.Add($"{question.id}: alternativas incompletas.");
                if (question.options == null || question.correct < 0 || question.correct >= question.options.Length)
                    errors.Add($"{question.id}: índice da resposta correta inválido.");
            }
            var days = new HashSet<int>();
            foreach (var conversation in catalog.conversations ?? new ConversationDefinition[0])
            {
                if (conversation == null) { errors.Add("Conversa nula."); continue; }
                if (!days.Add(conversation.day)) errors.Add($"Dia {conversation.day}: conversa duplicada.");
                if (conversation.day < 1 || conversation.day > balance.totalDays) errors.Add("Conversa fora do calendário.");
                foreach (var response in conversation.responses ?? new ResponseDefinition[0])
                    if (response == null || string.IsNullOrWhiteSpace(response.text)) errors.Add($"Dia {conversation.day}: resposta de conversa sem texto.");
            }
            return errors;
        }
    }
}
