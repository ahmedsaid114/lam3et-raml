namespace ResinArt.Services.Payments;

/// <summary>
/// الواجهة اللي أي بوابة دفع بتتفق عليها. دلوقتي مفيش مزوّد متوصل،
/// والطلب بيكمل على واتساب مع العربون. لما يتفتح حساب Paymob أو Fawry،
/// بيتعمل كلاس جديد بيورث الواجهة دي وبس، من غير أي تغيير في صفحات الموقع.
/// </summary>
public interface IPaymentProvider
{
    string Name { get; }

    /// <summary>هل المزوّد متظبط وجاهز يشتغل؟ لو false، الطلب بيكمل على مسار واتساب.</summary>
    bool IsEnabled { get; }

    /// <summary>بتنشئ عملية دفع للعربون أو للمبلغ الكامل وترجع رابط الدفع.</summary>
    Task<PaymentResult> CreatePaymentAsync(PaymentRequest request, CancellationToken cancellationToken = default);
}

public record PaymentRequest(
    string OrderNumber,
    decimal Amount,
    string Currency,
    string CustomerName,
    string Phone,
    string Purpose);

public enum PaymentStatus
{
    NotConfigured = 0,
    Pending = 1,
    Paid = 2,
    Failed = 3
}

public record PaymentResult(
    PaymentStatus Status,
    string? RedirectUrl = null,
    string? ProviderReference = null,
    string? Message = null);
