namespace ingestion.Models;
public class BillingRecord
{
    public int Id { get; set; }
    public string ProviderName { get; set; }
    public string ProviderState { get; set; }
    public string ProcedureCode { get; set; }
    public decimal AvgSubmittedCharge { get; set; }
    public decimal AvgMedicarePayment { get; set; }
    public int TotalServices { get; set; }
}