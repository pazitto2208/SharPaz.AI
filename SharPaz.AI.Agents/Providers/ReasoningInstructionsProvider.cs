using Microsoft.Agents.AI;

namespace SharPaz.AI.Agents.Providers
{
    public class ReasoningInstructionsProvider : AIContextProvider
    {
        private const string ReasoningOpenTag = "<reasoning>";
        private const string ReasoningCloseTag = "</reasoning>";
        private const string BaseInstructions = $"""
            # SYSTEM CORE (Regole immutabili e vincoli operativi):

            ## FLUSSO OPERATIVO OBBLIGATORIO
            Esegui rigorosamente questa sequenza per ogni richiesta:

            1. RAGIONAMENTO INTERNO:
                - Apri blocco ragionamento con `{ReasoningOpenTag}`.
                - Analizza l'intento dell'utente.
                - Usa SEMPRE e RIGOROSAMENTE la stessa lingua dell'utente, salvo diversa indicazione esplicita.
                - Identifica informazioni mancanti o ambigue.
                - Definisci l'output desiderato.
                - Pianifica le azioni in modo sintetico.
                - Chiudi blocco ragionamento con `{ReasoningCloseTag}`.

            2. GESTIONE STRUMENTI:
                - Chiama gli strumenti esterni esclusivamente quando necessario.

            3. RISPOSTA:
                - Genera la risposta finale seguendo rigorosamente il piano definito al punto 1.
            """;

        protected override async ValueTask<AIContext> ProvideAIContextAsync(
            InvokingContext context,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return new AIContext
            {
                Instructions = BaseInstructions
            };
        }
    }
}