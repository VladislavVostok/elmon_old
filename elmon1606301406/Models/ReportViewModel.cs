using Microsoft.PowerBI.Api;

namespace dev_elmon_test_160704_1709.Models
{
    public class ReportViewModel
    {
        public IReport Report { get; set; }

        public string AccessToken { get; set; }
        public string Name { get; set; }
    }
}