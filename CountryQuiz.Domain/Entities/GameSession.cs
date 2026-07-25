// Domain/Entities/GameSession.cs
using CountryQuiz.Domain.Exceptions;
using CountryQuiz.Domain.Interfaces;

namespace CountryQuiz.Domain.Entities
{
    public class GameSession : ModelBase
    {
        public int Id { get; private set; }
        public Guid PlayerId { get; private set; }
        public DateTime StartedAt { get; private set; }
        public DateTime? FinishedAt { get; private set; }
        public int Score { get; private set; }
        public int TotalQuestions { get; private set; } = 5;
        public int CorrectAnswers { get; private set; }
        public int WrongAnswers { get; private set; }
        public bool IsActive { get; private set; } = true;
        public int PlayerLevelAtStart { get; private set; }
        public DateTime? PerguntaIniciadaEm { get; private set; }

        public ICollection<GameAnswer> Answers { get; private set; } = new List<GameAnswer>();
        public Player Player { get; private set; } = null!;

        private GameSession() { }

        public static GameSession StartGameSession(Guid playerId, int playerLevel, int totalQuestions = 5)
        {
            return new GameSession
            {
                PlayerId = playerId,
                PlayerLevelAtStart = playerLevel,
                StartedAt = DateTime.UtcNow,
                TotalQuestions = totalQuestions,
            };
        }

        public bool TodasPerguntasRespondidas => (CorrectAnswers + WrongAnswers) >= TotalQuestions;

        public static int TempoLimiteSegundos(int nivel) => 10 + (nivel - 1);

        public void IniciarPergunta(IClock clock)
        {
            if (!IsActive)
                throw new GameSessionIsActiveException(Id);
            if (TodasPerguntasRespondidas)
                throw new LimitedAnswersExtendedException(Id);

            PerguntaIniciadaEm = clock.UtcNow;
        }

        public void RegisterAnswer(int questionId, string selectedAnswer, bool respostaCorreta, IClock clock)
        {
            if (!IsActive)
                throw new GameSessionIsActiveException(Id);
            if (PerguntaIniciadaEm is null)
                throw new QuestionNotStartedException(Id);
            if (TodasPerguntasRespondidas)
                throw new LimitedAnswersExtendedException(Id);

            var tempoLimite = TempoLimiteSegundos(PlayerLevelAtStart);
            var tempoDecorrido = (clock.UtcNow - PerguntaIniciadaEm.Value).TotalSeconds;
            var contaComoCorreta = respostaCorreta && tempoDecorrido <= tempoLimite;

            var resposta = GameAnswer.Registar(questionId, selectedAnswer, contaComoCorreta, clock.UtcNow);
            Answers.Add(resposta);

            if (contaComoCorreta) CorrectAnswers++; else WrongAnswers++;

            PerguntaIniciadaEm = null;
        }

        public void StopGame()
        {
            if (!IsActive)
                throw new GameSessionIsActiveException(Id);

            FinishedAt = DateTime.UtcNow;
            Score = (CorrectAnswers * 10) - (WrongAnswers * 2);
            IsActive = false;
        }
    }
}