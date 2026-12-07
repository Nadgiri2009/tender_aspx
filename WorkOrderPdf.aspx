<%@ Page Language="C#" AutoEventWireup="true" CodeFile="WorkOrderPdf.aspx.cs" Inherits="WorkOrderPdfPage" %>
<!DOCTYPE html>
<html lang="en"><head runat="server"><meta charset="utf-8" /><title>Work Order &amp; Tender Agreement</title><link rel="icon" type="image/png" href="SMC.png" />
<style>
body{font-family:"Times New Roman",serif;color:#000;margin:0;background:#eee}.sheet{width:210mm;min-height:297mm;margin:10px auto;background:#fff;padding:18mm 16mm}
.hd{text-align:center;border-bottom:3px double #000;padding-bottom:8px;margin-bottom:14px}.hd-logo{display:block;width:68px;height:68px;object-fit:contain;margin:0 auto 6px}.hd h1{margin:0;font-size:20px}.hd h2{margin:4px 0 0;font-size:14px;font-weight:normal}
h3{text-align:center;text-decoration:underline;margin:14px 0}table{width:100%;border-collapse:collapse;margin:10px 0}td,th{border:1px solid #000;padding:6px 8px;font-size:13px;text-align:left;vertical-align:top}th{width:34%;background:#f2f2f2}
.sig{display:flex;justify-content:space-between;margin-top:70px;font-size:13px}.sig div{width:44%;text-align:center;border-top:1px solid #000;padding-top:6px}
.hash{font-family:Consolas,monospace;font-size:11px;word-break:break-all}.np{text-align:center;margin:10px}.np button{padding:8px 20px;font-size:14px;cursor:pointer}
td,th{overflow-wrap:anywhere}
.sample-banner{margin:12px 0;padding:12px;border:2px solid #a5261c;background:#fff0ee;color:#8f1b13;text-align:center;font-family:Arial,sans-serif;font-size:13px;font-weight:bold;letter-spacing:.04em}
@media(max-width:760px){.sheet{width:100%;min-height:0;margin:0;padding:16px 12px}.hd h1{font-size:18px}.sig{gap:12px;margin-top:40px}.sig div{width:50%}}
@media print{body{background:#fff}.sheet{margin:0;width:auto;min-height:0;padding:0}.np{display:none}@page{size:A4;margin:14mm}}
</style></head>
<body><form id="f" runat="server">
<div class="np"><button type="button" onclick="window.print()">Print / Save as PDF</button> &nbsp; <a href="Dashboard.aspx">Back</a></div>
<div class="sheet"><asp:Literal ID="litBody" runat="server" /></div>
</form></body></html>
