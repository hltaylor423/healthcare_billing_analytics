using System.Text.Json.Serialization;

namespace ingestion.Models;
public class CmsRecord
{
    [JsonPropertyName("Rndrng_Prvdr_Last_Org_Name")]
    public string ProviderLastName { get; set; }

    [JsonPropertyName("Rndrng_Prvdr_State_Abrvtn")]
    public string ProviderState { get; set; }

    [JsonPropertyName("HCPCS_Cd")]
    public string HcpcsCode { get; set; }

    [JsonPropertyName("Avg_Sbmtd_Chrg")]
    public string AvgSubmittedCharge { get; set; }

    [JsonPropertyName("Avg_Mdcr_Pymt_Amt")]
    public string AvgMedicarePayment { get; set; }

    [JsonPropertyName("Tot_Srvcs")]
    public string LineServiceCount { get; set; }
}