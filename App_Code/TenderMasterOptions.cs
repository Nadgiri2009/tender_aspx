using System.Collections.Generic;

public sealed class TenderMasterOption
{
    public string Code { get; private set; }
    public string Name { get; private set; }

    public TenderMasterOption(string code, string name)
    {
        Code = code;
        Name = name;
    }
}

public static class TenderMasterOptions
{
    static readonly TenderMasterOption[] methods = new TenderMasterOption[]
    {
        new TenderMasterOption("OPEN_E_TENDER", "Open e-Tender"),
        new TenderMasterOption("LIMITED", "Limited Tender"),
        new TenderMasterOption("SINGLE", "Single Tender"),
        new TenderMasterOption("RFQ", "Request for Quotation")
    };

    static readonly TenderMasterOption[] categories = new TenderMasterOption[]
    {
        new TenderMasterOption("WORKS", "Works"),
        new TenderMasterOption("GOODS", "Goods"),
        new TenderMasterOption("SERVICES", "Services"),
        new TenderMasterOption("CONSULTANCY", "Consultancy")
    };

    public static IEnumerable<TenderMasterOption> Methods { get { return methods; } }
    public static IEnumerable<TenderMasterOption> Categories { get { return categories; } }
}
