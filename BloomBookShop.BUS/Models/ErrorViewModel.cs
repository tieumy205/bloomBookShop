namespace BloomBookShop.BUS.Models
{
    // Dữ liệu dữ liệu.
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
