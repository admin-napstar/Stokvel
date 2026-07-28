namespace Stokvel.Application.Loans;

public interface ILoanService
{
    Task<IReadOnlyList<LoanListItemDto>> GetAllAsync(CancellationToken ct = default);
    Task<LoanUpsertDto?> GetForEditAsync(Guid id, CancellationToken ct = default);
    Task<Guid> CreateAsync(LoanUpsertDto dto, CancellationToken ct = default);
    Task UpdateAsync(LoanUpsertDto dto, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task CapturePaymentAsync(Guid id, string? notes, CancellationToken ct = default);
    Task ApprovePaymentAsync(Guid id, CancellationToken ct = default);
}
