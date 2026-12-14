Option Explicit On
Option Strict On

Partial Public Class _Default
    Inherits System.Web.UI.Page

    Protected Sub btnShowMessage_Click(sender As Object, e As EventArgs) Handles btnShowMessage.Click
        MsgBox1.ShowMessage("This is a test message from MsgBoxTest.")
    End Sub

    Protected Sub btnShowConfirmation_Click(sender As Object, e As EventArgs) Handles btnShowConfirmation.Click
        MsgBox1.ShowConfirmation("Do you want to continue?", "sample", True, True)
    End Sub

    Protected Sub MsgBox1_YesChoosed(sender As Object, key As String) Handles MsgBox1.YesChoosed
        lblResult.Text = "You chose Yes. Key: " & Server.HtmlEncode(key)
    End Sub

    Protected Sub MsgBox1_NoChoosed(sender As Object, key As String) Handles MsgBox1.NoChoosed
        lblResult.Text = "You chose No. Key: " & Server.HtmlEncode(key)
    End Sub
End Class
