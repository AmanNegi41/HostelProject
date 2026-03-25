<%@ Page Language="C#" EnableEventValidation="true" AutoEventWireup="true" CodeBehind="OtherPassageCreation.aspx.cs" Inherits="OtherPassageCreation" %>
<%-- Changed TagPrefix to 'CK' to avoid naming conflicts with .NET --%>
<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CK" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <title>ITell</title>
    <link rel="stylesheet" href="https://stackpath.bootstrapcdn.com/bootstrap/4.1.0/css/bootstrap.min.css">
    <script src="https://code.jquery.com/jquery-3.3.1.slim.min.js"></script>
    <script type="text/javascript" src="CkEditor/ckeditor.js"></script>
</head>
<body class="form_back">
    <form id="form1" runat="server">
        <div class="container bg-dark text-white p-4">
            <h4>Other Passage Creation</h4>
            <asp:Label ID="lblShowmsg" runat="server" ForeColor="Red"></asp:Label>
            
            <div class="row">
                <div class="col-md-6">
                    <label>Subject</label>
                    <asp:DropDownList ID="ddlselectsubject" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlselectsubject_SelectedIndexChanged"></asp:DropDownList>
                </div>
                <div class="col-md-6">
                    <label>Lesson Name</label>
                    <asp:TextBox ID="txtlessonname" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
            </div>

            <div class="my-3">
                <asp:RadioButton ID="rblcreatetext" Checked="true" runat="server" Text="Create Text" GroupName="Mode" AutoPostBack="true" OnCheckedChanged="Mode_Changed" />
                <asp:RadioButton ID="rbluploadhtml" runat="server" Text="Upload Html" GroupName="Mode" AutoPostBack="true" OnCheckedChanged="Mode_Changed" />
                <asp:RadioButton ID="rbluploadpdf" runat="server" Text="Upload Pdf" GroupName="Mode" AutoPostBack="true" OnCheckedChanged="Mode_Changed" />
            </div>

            <asp:Panel ID="pnlCKEditor" runat="server">
                <%-- Using the new 'CK' prefix --%>
                <CK:CKEditorControl ID="CKEditor1" BasePath="/ckeditor/" runat="server"></CK:CKEditorControl>
            </asp:Panel>

            <asp:Panel ID="pnlHtml" runat="server" Visible="false">
                <label>Upload Zip</label>
                <asp:FileUpload ID="fileuploadhtml" runat="server" />
            </asp:Panel>

            <asp:Panel ID="pnlPdf" runat="server" Visible="false">
                <label>Upload PDF</label>
                <asp:FileUpload ID="fileuploadpdf" runat="server" />
            </asp:Panel>

            <div class="mt-4">
                <asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" CssClass="btn btn-primary" />
                <asp:HiddenField ID="hfotherpassageinvoiceno" runat="server" />
            </div>
        </div>
    </form>
</body>
</html>