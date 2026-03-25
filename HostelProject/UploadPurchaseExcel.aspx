<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="UploadPurchaseExcel.aspx.cs" Inherits="UploadPurchaseExcel" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="content">
        <div class="box box-primary">
            <div class="box-header">
                <div class="col-md-6">
                    <h3 class="box-title">Upload Purchase File</h3>
                </div>
                </div>
            <div class="box-footer box-danger">
                <div class="row">
                    <div class="col-md-2 text-center">
                        <h5>Upload Excel File</h5>
                    </div>
                    <div class="col-md-4">
                        <asp:FileUpload ID="fileuploadimage" CssClass="form-control" runat="server" />
                    </div>
                    <div class="col-md-offset-2">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ForeColor="Red" ControlToValidate="fileuploadimage" Display="Dynamic"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <br />
                <div class="row">
                    <div class="col-md-2 col-md-offset-2">
                        <asp:Button ID="btnsave" CssClass="btn btn-info" runat="server" Text="Upload & Insert" OnClick="btnsave_Click" />
                    </div>
                </div>
                 <br />
                <div class="row">
                     <asp:GridView ID="gvdata" runat="server" CssClass="table table-hover">
                        </asp:GridView>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

