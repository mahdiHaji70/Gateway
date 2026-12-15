using TDM.Domain.Entities;

namespace TDM.Application.Doc.Voyages.Commands.SendVoyageDischargingCompletion
{
    public static class SendVoyageDischargingCompletionRequestMapper
    {
        public static SendVoyageDischargingCompletionRequest Map(Voyage voyage, string terminalCode)
        {
            return new SendVoyageDischargingCompletionRequest
            {
                TerminalCode = terminalCode,
                NoticeNo = voyage.NoticeNo
            };
        }
    }
}
