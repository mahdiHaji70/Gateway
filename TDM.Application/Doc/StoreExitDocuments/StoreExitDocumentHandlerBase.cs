using TDM.Application.Common.Exceptions;
using TDM.Application.Common.Interfaces;

namespace TDM.Application.Doc.StoreExitDocuments
{
    public abstract class StoreExitDocumentHandlerBase
    {
        private readonly ICurrentUserService _currentUserService;
        private readonly IUserTerminalRepository _userTerminalRepository;

        protected StoreExitDocumentHandlerBase(
            ICurrentUserService currentUserService,
            IUserTerminalRepository userTerminalRepository)
        {
            _currentUserService = currentUserService;
            _userTerminalRepository = userTerminalRepository;
        }

        protected async Task<string> GetCurrentTerminalCodeAsync()
        {
            if (string.IsNullOrWhiteSpace(_currentUserService.NationalId))
                throw new UnauthorizedAccessException("The authenticated user has no national ID.");

            var userTerminal = await _userTerminalRepository.GetByNationalId(_currentUserService.NationalId);
            var terminalCode = userTerminal?.Terminal?.Code?.Trim();
            if (string.IsNullOrWhiteSpace(terminalCode))
                throw new NotFoundException("Terminal assigned to current user");

            if (terminalCode.Length != 3 || terminalCode.Any(character => !char.IsDigit(character)))
                throw new InvalidOperationException("The current user's terminal code must contain exactly three digits.");

            return terminalCode;
        }

        protected static void EnsureReceiptBelongsToTerminal(string? receiptTerminalCode, string terminalCode)
        {
            if (!string.Equals(receiptTerminalCode?.Trim(), terminalCode, StringComparison.OrdinalIgnoreCase))
                throw new NotFoundException("Store exit document");
        }
    }
}
