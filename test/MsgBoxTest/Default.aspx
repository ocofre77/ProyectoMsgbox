<%@ Page Language="C#" AutoEventWireup="false" CodeBehind="Default.aspx.vb" Inherits="MsgBoxTest._Default" %>
<%@ Register Assembly="MsgBox" Namespace="MsgBox" TagPrefix="msg" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>MsgBox component test</title>
</head>
<body>
    <form id="form1" runat="server">
        <h1>MsgBox component test</h1>
        <p>
            <asp:Button ID="btnShowMessage" runat="server" Text="Show message" />
            <asp:Button ID="btnShowConfirmation" runat="server" Text="Show confirmation" />
        </p>
        <asp:Label ID="lblResult" runat="server" />
        <msg:MsgBox ID="MsgBox1" runat="server" />
    </form>
</body>
</html>
