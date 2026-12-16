using CoffeeShop.Domain.Entities;

namespace CoffeeShop.Application.Common;

public class AppSettings
{
    private readonly string _registerId = WorkSession.DefaultRegisterId;

    public string RegisterId
    {
        get => _registerId;
        init
        {
            var registerId = (value ?? string.Empty).Trim().ToUpperInvariant();
            if (registerId.Length is < 1 or > 32
                || !char.IsAsciiLetterOrDigit(registerId[0])
                || registerId.Any(c => !char.IsAsciiLetterOrDigit(c) && c is not '-' and not '_'))
            {
                throw new ArgumentException("Mã két phải có 1–32 ký tự, bắt đầu bằng chữ cái hoặc chữ số, và chỉ gồm chữ cái, chữ số, dấu gạch ngang hoặc gạch dưới.");
            }

            _registerId = registerId;
        }
    }

    public bool EnforceStaffSchedule { get; set; } = true;
    public string StoreName { get; set; } = "Nguyễn Văn Coffee";
    public string StoreAddress { get; set; } = "Hải Phòng, Việt Nam";
    public string WifiInfo { get; set; } = "Wifi: nguyenvan_coffee / Pass: 12345678";
    public string BankCode { get; set; } = "MB";
    public string BankAccountNo { get; set; } = "0123456789";
    public string BankAccountName { get; set; } = "NGUYEN VAN COFFEE";
    public string? CustomQrImagePath { get; set; }
}
