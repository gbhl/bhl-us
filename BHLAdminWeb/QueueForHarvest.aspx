<%@ Page Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="QueueForHarvest.aspx.cs" Inherits="MOBOT.BHL.AdminWeb.QueueForHarvest" 
    ValidateRequest="false" %>
<asp:Content ID="HeaderContent" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="<%= ResolveUrl("~/Content/bootstrap.min.css") %>" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContentPlaceHolder" runat="server">
    <style>
        .chk-align {
            vertical-align:top;
            padding-left:5px;
        }
        .formField {
            padding-top:0px;
        }
    </style>
    <br />
    <a href="/IAHarvestDashboard.aspx">&lt; Return to IA Harvest Dashboard</a><br />
	<br />
	<span class="pageHeader">Queue Item For Download (from Internet Archive)</span><hr />
	<br />	
    <div class="form-horizontal">
        <div class="form-group">
            <label class="custom-control-label col-md-12" for="txtIdentifier">Internet Archive Identifier</label>
            <div class="formField col-md-12">
                <asp:TextBox ID="txtIdentifier" ClientIDMode="Static" runat="server" MaxLength="200" Width="200" CssClass="text-box single-line"></asp:TextBox>
            </div>
        </div>
        <div class="form-group">
            <div class="col-md-12">
                <label class="custom-control-label" for="txtTitleID">MARC Missing Approved</label>
                <asp:CheckBox CssClass="formField chk-align" ID="chkNoMarcOk" ClientIDMode="Static" runat="server" />
            </div>
            <div class="formField col-md-12">
                Check this box to move the item to production even if no MARC record is available
            </div>
        </div>
        <div class="form-group">
            <label class="custom-control-label col-md-12" for="txtTitleID">Related Title ID (optional)</label>
            <div class="formField col-md-12">
                <asp:TextBox ID="txtTitleID" ClientIDMode="Static" runat="server" MaxLength="200" Width="200" CssClass="text-box single-line" Enabled="false"></asp:TextBox><br />
                Enter the BHL Title identifier to which this Item should be associated
            </div>
        </div>
        <div>
            <asp:Button ID="btnQueue" runat="server" Text="Queue Item" onclick="btnQueue_Click" />
        </div>
	    <br />
        <asp:Label ID="lblError" runat="server"></asp:Label>
	    <br />
    </div>
    <script>
        const checkbox = document.getElementById('chkNoMarcOk');
        const textbox = document.getElementById('txtTitleID');

        checkbox.addEventListener('change', function () {
            textbox.disabled = !this.checked;
        });
    </script>
</asp:Content>
