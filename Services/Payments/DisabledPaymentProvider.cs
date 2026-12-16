namespace ResinArt.Services.Payments;

/// <summary>
/// المزوّد الافتراضي: مقفول. بيرجع NotConfigured وبيخلي الطلب يكمل على واتساب.
/// عشان تفعّل بوابة دفع: اعمل كلاس بيورث IPaymentProvider، سجّله في Program.cs،
/// وحط Payments:Provider في appsettings.
/// </summary>
public class DisabledPaymentProvider : IPaymentProvider
{
    public string Name => "none";
    public bool IsEnabled => false;

    public Task<PaymentResult> CreatePaymentAsync(PaymentRequest request, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(new PaymentResult(
            PaymentStatus.NotConfigured,
            Message: "بوابة الدفع مش متظبطة. الطلب بيكمل بالعربون على واتساب."));
    }
}
