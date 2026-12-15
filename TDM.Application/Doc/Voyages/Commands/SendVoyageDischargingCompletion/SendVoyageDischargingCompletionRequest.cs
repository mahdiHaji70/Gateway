namespace TDM.Application.Doc.Voyages.Commands.SendVoyageDischargingCompletion
{
    public class SendVoyageDischargingCompletionRequest
    {
        public string TerminalCode { get; set; } = null!;
        public string NoticeNo { get; set; } = null!;
    }
}
