using TDM.Domain.Entities;

namespace TDM.Application.Doc.Voyages.Commands.SendVoyageLoadingCompletion
{
    public static class SendVoyageLoadingCompletionRequestMapper
    {
        public static SendVoyageLoadingCompletionRequest Map(Voyage voyage, string terminalCode)
        {
            return new SendVoyageLoadingCompletionRequest
            {
                TerminalCode = terminalCode,
                NoticeNo = voyage.NoticeNo
            };
        }
    }
}
