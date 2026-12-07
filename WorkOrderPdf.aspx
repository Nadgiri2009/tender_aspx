<%@ Page Language="C#" AutoEventWireup="true" CodeFile="WorkOrderPdf.aspx.cs" Inherits="WorkOrderPdfPage" %>
<!DOCTYPE html>
<html lang="en"><head runat="server"><meta charset="utf-8" /><title>Work Order &amp; Tender Agreement</title>
<style>
body{font-family:"Times New Roman",serif;color:#000;margin:0;background:#eee}.sheet{width:210mm;min-height:297mm;margin:10px auto;background:#fff;padding:18mm 16mm}
.hd{text-align:center;border-bottom:3px double #000;padding-bottom:8px;margin-bottom:14px}.hd h1{margin:0;font-size:20px}.hd h2{margin:4px 0 0;font-size:14px;font-weight:normal}
h3{text-align:center;text-decoration:underline;margin:14px 0}table{width:100%;border-collapse:collapse;margin:10px 0}td,th{border:1px solid #000;padding:6px 8px;font-size:13px;text-align:left;vertical-align:top}th{width:34%;background:#f2f2f2}
.sig{display:flex;justify-content:space-between;margin-top:70px;font-size:13px}.sig div{width:44%;text-align:center;border-top:1px solid #000;padding-top:6px}
.hash{font-family:Consolas,monospace;font-size:11px;word-break:break-all}.np{text-align:center;margin:10px}.np button{padding:8px 20px;font-size:14px;cursor:pointer}
@media print{body{background:#fff}.sheet{margin:0;width:auto;min-height:0;padding:0}.np{display:none}@page{size:A4;margin:14mm}}
</style></head>
<body><form id="f" runat="server">
<div class="np"><button type="button" onclick="window.print()">Print / Save as PDF</button> &nbsp; <a href="Dashboard.aspx">Back</a></div>
<div class="sheet"><asp:Literal ID="litBody" runat="server" /></div>
</form></body></html>
