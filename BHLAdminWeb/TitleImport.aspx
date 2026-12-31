<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="True" CodeBehind="TitleImport.aspx.cs" Inherits="MOBOT.BHL.AdminWeb.TitleImport" %>
<%@ Register Src="/Controls/ErrorControl.ascx" TagName="ErrorControl" TagPrefix="mobot" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContentPlaceHolder" runat="server">
	<asp:HiddenField ID="ReferrerUrl" Value="/" runat="server" />
    <br />
    <a href="/TitleSearch.aspx">&lt; Go to Title Search/Import</a><br />
    <a href="/Report/TitleImportHistory">&lt; View Title Import History</a><br />
    <br />
	<span class="pageHeader">Title Import</span><hr />
	<mobot:ErrorControl runat="server" id="errorControl"></mobot:ErrorControl>
	<br />
	<asp:Button ID="importButton" runat="server" Text="Import Batch" OnClick="importButton_Click" /> &nbsp;
	<asp:Button ID="cancelButton" runat="server" Text="Cancel Batch" OnClick="cancelButton_Click" /> 
    <div style="overflow:auto;height:600px;width:1000px;border-style:none;">
	    <asp:GridView ID="titlesList" runat="server" 
	        AutoGenerateColumns="False" CellPadding="5" GridLines="None" 
	        AlternatingRowStyle-BackColor="#F7FAFB" RowStyle-BackColor="white"
		    Width="100%" CssClass="boxTable" OnRowCommand="creatorsList_RowCommand"
		    DataKeyNames="MarcID">
		    <Columns>
		        <asp:TemplateField ItemStyle-Width="50px" ItemStyle-VerticalAlign="Top">
		            <ItemTemplate>
		                <a href="#" onclick="window.open('marcdetails.aspx?id=<%# Eval("MarcID") %>', '', 'width=600,height=600,location=0,status=0,scrollbars=1');">Details</a>
		            </ItemTemplate>
		        </asp:TemplateField>
			    <asp:TemplateField HeaderText="MARC Title" ItemStyle-VerticalAlign="Top" HeaderStyle-Width="40%">
				    <ItemTemplate>
					    <%# Eval( "TitlePart1" ) %>
					    <%# Eval( "TitlePart2" ) != "" ? " " + Eval("TitlePart2") : ""%>
					    <%# Eval("Responsible") != "" ? " " + Eval("Responsible") : ""%>
					    <%# Eval( "Number" ) != "" ? " " + Eval("Number") : ""%>
					    <%# Eval( "Part" ) != "" ? " " + Eval("Part") : ""%>
				    </ItemTemplate>
			    </asp:TemplateField>
			    <asp:TemplateField HeaderText="BHL Title ID" ItemStyle-VerticalAlign="Top" HeaderStyle-Wrap="false">
			        <ItemTemplate>
						<%# Convert.ToInt32(Eval("BhlTitleId")) == 0 
							? "" 
							: "<a rel=\"noopener noreferrer\" target=\"_blank\" href=\"/TitleEdit.aspx?id=" + Eval("BhlTitleId") + "\">" + Eval("BhlTitleId") + "</a>" %>
			        </ItemTemplate>
			    </asp:TemplateField>
			    <asp:TemplateField HeaderText="BHL Title" ItemStyle-VerticalAlign="Top" HeaderStyle-Width="40%">
			        <ItemTemplate>
			            <%# Eval("BhlShortTitle") %>
			        </ItemTemplate>
			    </asp:TemplateField>
			    <asp:TemplateField HeaderText="Status" ItemStyle-VerticalAlign="Top">
			        <ItemTemplate>
			            <%# Eval("StatusDescription") %>
			        </ItemTemplate>
			    </asp:TemplateField>
				<asp:TemplateField ItemStyle-VerticalAlign="Top">
					<ItemTemplate>
						<asp:LinkButton 
							ID="btnRemove" 
							runat="server" 
							Text="Remove" 
							CommandName="RemoveButton"
							CommandArgument='<%# Container.DataItemIndex %>'
							Visible='<%# Eval("MarcImportStatusID").ToString() != "30" && Eval("MarcImportStatusID").ToString() != "99" %>' />
					</ItemTemplate>
				</asp:TemplateField>
		    </Columns>
		    <HeaderStyle HorizontalAlign="Left" CssClass="SearchResultsHeader" />
	    </asp:GridView>
    </div>
</asp:Content>
