using QRCoder;

namespace server.Services;

public interface IQrCodeService
{
    string GenerateSvg(string payload);
}

public sealed class QrCodeService : IQrCodeService
{
    public string GenerateSvg(string payload)
    {
        if (string.IsNullOrWhiteSpace(payload))
            throw new ArgumentException(
                "QR code payload cannot be empty.",
                nameof(payload));

        using var generator = new QRCodeGenerator();

        using var qrData = generator.CreateQrCode(
            payload,
            QRCodeGenerator.ECCLevel.Q);

        var svgQrCode = new SvgQRCode(qrData);

        return svgQrCode.GetGraphic(5);
    }
}