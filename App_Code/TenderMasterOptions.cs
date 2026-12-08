using System;
using System.Collections.Generic;
using System.Data;

public sealed class TenderMasterOption
{
    public string Code { get; private set; }
    public string Name { get; private set; }
    public bool IsActive { get; private set; }

    public TenderMasterOption(string code, string name, bool isActive)
    {
        Code = code;
        Name = name;
        IsActive = isActive;
    }
}

public static class TenderMasterOptions
{
    public static IList<TenderMasterOption> GetMethods(bool includeInactive)
    {
        return Read(
            "SELECT MethodCode AS OptionCode, MethodName AS OptionName, IsActive " +
            "FROM dbo.TenderMethods WHERE (@IncludeInactive=1 OR IsActive=1) ORDER BY SortOrder, MethodName",
            includeInactive);
    }

    public static IList<TenderMasterOption> GetCategories(bool includeInactive)
    {
        return Read(
            "SELECT CategoryCode AS OptionCode, CategoryName AS OptionName, IsActive " +
            "FROM dbo.TenderCategories WHERE (@IncludeInactive=1 OR IsActive=1) ORDER BY SortOrder, CategoryName",
            includeInactive);
    }

    static IList<TenderMasterOption> Read(string sql, bool includeInactive)
    {
        DataTable data = DbHelper.Query(sql, DbHelper.P("@IncludeInactive", includeInactive));
        List<TenderMasterOption> options = new List<TenderMasterOption>();
        foreach (DataRow row in data.Rows)
            options.Add(new TenderMasterOption(
                Convert.ToString(row["OptionCode"]),
                Convert.ToString(row["OptionName"]),
                Convert.ToBoolean(row["IsActive"])));
        return options;
    }
}
