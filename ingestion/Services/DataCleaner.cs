using ingestion.Models;

namespace ingestion.Services;

public class DataCleaner
{
    public BillingRecord Clean(CmsRecord record)
    {
        return new BillingRecord
        {
            ProviderName = record.ProviderLastName?.Trim(),

            ProviderState = record.ProviderState,

            ProcedureCode = record.HcpcsCode,

            AvgSubmittedCharge =
                decimal.TryParse(record.AvgSubmittedCharge, out var charge)
                    ? charge
                    : 0,

            AvgMedicarePayment =
                decimal.TryParse(record.AvgMedicarePayment, out var payment)
                    ? payment
                    : 0,

            TotalServices =
                int.TryParse(record.LineServiceCount, out var services)
                    ? services
                    : 0
        };
    }
}

