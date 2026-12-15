namespace TDM.Application.Doc.Voyages.Commands.SendVoyageLoadingCompletion
{
    public class SendVoyageLoadingCompletionRequest
    {
        public string TerminalCode { get; set; } = null!;
        public string NoticeNo { get; set; } = null!;
    }
}
