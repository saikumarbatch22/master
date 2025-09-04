<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AllControls.aspx.cs" Inherits="master.AllControls" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 32%;
            height: 144px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <%--   Place all the controls --%>

            <table class="auto-style1">
                <tr>
                    <td>
                        <asp:Label ID="lblUsername" runat="server" Text="Username"></asp:Label></td>
                    <td>
                        <asp:TextBox ID="txtUsername" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv" runat="server" ErrorMessage="Please enter Username" ForeColor="Red" ControlToValidate="txtUsername"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblPassword" runat="server" Text="Password"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="txtPassword" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvpass" runat="server" ErrorMessage="Please enter password" ForeColor="Red"
 ControlToValidate="txtPassword"></asp:RequiredFieldValidator>                    </td>
                </tr>
                <tr>
                    <td>
                        <%--<asp:Label ID="lblEmail" runat="server" Text="Email"></asp:Label>--%>
                    </td>
                    <td>
                        <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" />
                    </td>
                </tr>
                <%--<tr>
                    <td></td>
                    <td></td>
                </tr>
                <tr>
                    <td></td>
                    <td></td>
                </tr>
                <tr>
                    <td></td>
                    <td></td>
                </tr>
                <tr>
                    <td></td>
                    <td></td>
                </tr>
                <tr>
                    <td></td>
                    <td></td>
                </tr>
                <tr>
                    <td></td>
                    <td></td>
                </tr>--%>
            </table>

        </div>
    </form>
</body>
</html>
