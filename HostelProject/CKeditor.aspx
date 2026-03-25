<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="CKeditor.aspx.cs" Inherits="CKeditor" %>

<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CK" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">    
    <div class="content">
        <style>
            @media (min-width: 920px) {
                .modalwidth {
                    width: 900px;
                    left: -90px;
                }
            }

            @media (max-width: 768px) {
                .modalwidth {
                    width: 100%;
                }
            }
        </style>
        <div>
   <CK:CKEditorControl ID="CKEditor1" BasePath="//" runat="server">
   </CK:CKEditorControl>
</div>
             <script src="ckeditor/ckeditor.js" type="text/javascript"></script>
                     <h4 class="modal-title"> Welcome Message Master</h4>
                       
                    <div class="modal-body">            
                         <asp:TextBox  class="ckeditor1" ID="CkeditorTextBox" runat="server" TextMode="MultiLine" Columns="80" Rows="10">
        Hi
      </asp:TextBox>
                      </div>                    
                       <div class="modal-footer" style="background-color: antiquewhite">
                                <asp:Button ID="btnSubmit" runat="server" Text="Save" CssClass="btn btn-primary" CausesValidation="false"
                                    OnClick="btnSubmit_Click" />
                            <button type="button" class="btn btn-danger" data-dismiss="modal">Close</button>
                           <asp:Label ID="lbltext" runat="server" Text="label"></asp:Label>
                            </div>
                         </div>                      
        
<script type="text/javascript">
        $(document).ready(function () {
            
    });
    </script>

       <script>
           function showmodal() {
               $('#myModal').modal('show');
           }
    </script>
</asp:Content>

