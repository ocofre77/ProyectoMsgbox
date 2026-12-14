Option Explicit Off
Option Strict On

Imports System.ComponentModel
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.Text

Public Class MsgBox
    'Heredo de WebControl
    Inherits System.Web.UI.WebControls.WebControl
    'Implemento IPostBackEventHandler para poder enviar mensajes desde el código JavaScript
    Implements IPostBackEventHandler

    'Acá se guarda el mensaje a mostrar
    Private _Message As String
    'Acá se guarda la clave para poder identificar a que mensaje se responde.
    Private _Key As String
    'Acá guardamos si se desea disparar el evento en el Si
    Private _PostBackOnYes As Boolean
    'Y aquí si se desea disparar el evento en el No
    Private _PostBackOnNo As Boolean

    'Definimos los eventos que puede disparar este control
    Public Event YesChoosed(ByVal sender As Object, ByVal Key As String)
    Public Event NoChoosed(ByVal sender As Object, ByVal Key As String)

    'Este método se utiliza para mostrar un mensaje de confirmación.
    Public Sub ShowConfirmation(ByVal Message As String, ByVal Key As String, _
    ByVal PostBackOnYes As Boolean, ByVal PostBackOnNo As Boolean)
        'El ÑaÑa es para identificar que es un mensaje de confirmación (ver Render)
        _Message = "ÑaÑa" & Message
        _Key = Key
        _PostBackOnYes = PostBackOnYes
        _PostBackOnNo = PostBackOnNo
    End Sub

    'Este método se usa para mostrar un mensaje simple
    Public Sub ShowMessage(ByVal Message As String)
        _Message = Message
    End Sub

    'Preparamos el control para enviar la función javascript
    Protected Overrides Sub OnPreRender(ByVal e As EventArgs)
        If Not MyBase.Page.ClientScript.IsClientScriptBlockRegistered("MsgBox") Then
            'Registro todo el script del control
            Page.ClientScript.RegisterClientScriptBlock(Me.GetType(), "MsgBox", FuncionJava1())
        End If
    End Sub

    Private Function FuncionJava1() As String
        'Acá esta la clave de todo este ejemplo...

        'Si no se dispara el evento en el Si, se vacía la variable.
        Dim miPostBackOnYes As String = "MsgBoxTextoMensaje="""";"
        'Si no se dispara el evento en el No, se vacia la variable.
        Dim miPostBackOnNo As String = "MsgBoxTextoMensaje="""";"

        'Dependiendo lo que se elija, hacemos referencia o no, a la función que ejecuta el postback.
        'Además recordamos quien esta disparando el evento. (_Key)
        If _PostBackOnYes Then
            'El .Net Framework guarda en miPostBackOnYes la llamada a la función
            'javascript que dispara el evento
            miPostBackOnYes = Page.ClientScript.GetPostBackEventReference(Me, "Yes" & _Key)
        End If
        If _PostBackOnNo Then
            'El .Net Framework guarda en miPostBackOnNo la llamada a la función
            'javascript que dispara el evento
            miPostBackOnNo = Page.ClientScript.GetPostBackEventReference(Me, "No_" & _Key)
        End If

        'Al cargar la pï¿½gina, la funciï¿½n verifica si hay un mensaje para mostrar.
        'Si lo hay, muestra el cartel o la confirmaciï¿½n y luego vacï¿½a la variable.
        'En el caso de confirmación se dispara la función java guardada en
        'miPostBackOnYes ó en miPostBackOnNo
        Return "<script language=""javascript""> " & _
           "var MsgBoxTipoMensaje; " & _
           "var MsgBoxTextoMensaje; " & _
           "if (window.addEventListener) { window.addEventListener(""load"", MsgBoxMostrarMensaje, false); } " & _
           "else if (window.attachEvent) { window.attachEvent(""onload"", MsgBoxMostrarMensaje); } " & _
           "else { window.onload = MsgBoxMostrarMensaje; } " & _
           "function MsgBoxMostrarMensaje() { " & _
           "if (MsgBoxTextoMensaje) { " & _
           "if (MsgBoxTextoMensaje != """") { " & _
           "if (MsgBoxTipoMensaje==2) {" & _
           " alert(MsgBoxTextoMensaje); " & _
           "} else {" & _
           "if (confirm(MsgBoxTextoMensaje)) { " & _
           miPostBackOnYes & _
           "} else { " & _
           miPostBackOnNo & _
           "}} MsgBoxTextoMensaje=""""; " & _
           " }}} </script>"
    End Function

    Protected Overrides Sub Render(ByVal writer As System.Web.UI.HtmlTextWriter)
        'Dibujamos el control
        If ModoDisenio(Me) Then
            'Si estamos en tiempo diseño. Muestro el nombre del control.
            writer.Write(Me.ID)
        Else
            'Estamos en tiempo de ejecución. Envió el script con el contenido
            'de las variables de JavaScript que corresponda

            If _Message <> String.Empty Then
                'Antes de hacer nada reemplazo los Enter por espacios,
                'las comillas dobles por comillas simples.
                'Sino lo hacemos, no sale el cartel en el navegador.
                'Dim cadena As String = String.Empty
                'cadena = EncodeJsString(_Message)

                Dim miSB As System.Text.StringBuilder = New System.Text.StringBuilder(_Message)
                miSB.Replace(Microsoft.VisualBasic.vbCr, " "c)
                miSB.Replace(Microsoft.VisualBasic.vbLf, " "c)
                miSB.Replace("""", "'"c)


                'Verifico el tipo de mensaje
                If miSB.ToString.StartsWith("ÑaÑa") Then
                    'Es un mensaje de confirmación. (confirm)
                    'Envío solo el valor de las variables de JavaScript, la función
                    ' se ejecutará cuando tome el foco la pagina. (Ver OnPreRender)
                    Me.Page.Response.Write("<script>MsgBoxTipoMensaje=1; MsgBoxTextoMensaje=""" + _
           miSB.ToString.Substring(4) + """;</script>")
                Else
                    'Es un mensaje común. (alert)
                    'Envío solo el valor de las variables de JavaScript, la función
                    ' se ejecutará cuando tome el foco la pagina. (Ver OnPreRender)
                    Me.Page.Response.Write("<script>MsgBoxTipoMensaje=2; MsgBoxTextoMensaje=""" + _
           miSB.ToString + """;</script>")
                End If
                miSB = Nothing
            End If
        End If
    End Sub

    'Función privada para verificar si el control esta en modo diseño.
    Private Shared Function ModoDisenio(ByVal QueControl As _
    System.Web.UI.WebControls.WebControl) As Boolean
        Dim DesignMode As Boolean = False
        Try
            DesignMode = QueControl.Site.DesignMode
        Catch : End Try
        Return DesignMode
    End Function

    'Este método se ejecuta cuando el usuario clic en aceptar o cancelar.
    Public Sub RaisePostBackEvent(ByVal eventArgument As String) _
    Implements IPostBackEventHandler.RaisePostBackEvent
        Select Case eventArgument.Substring(0, 3)
            Case "Yes"
                'Si eligió Aceptar la primera parte del argumento es Yes (Ver FuncionJava1)
                'Disparo el evento en la página. Le envío en "Key" quien hizo la llamada
                RaiseEvent YesChoosed(Me, eventArgument.Substring(3))
            Case "No_"
                'Si eligió Aceptar la primera parte del argumento es No_ (Ver FuncionJava1)
                'Disparo el evento en la página. Le envío en "Key" quien hizo la llamada
                RaiseEvent NoChoosed(Me, eventArgument.Substring(3))
        End Select
    End Sub


    Public Shared Function EncodeJsString(ByVal s As String) As String
        Dim sb As New StringBuilder()
        sb.Append("""")
        For Each ch As Char In s
            Select Case ch
                Case CChar("\""")
                    sb.Append("\\\""")
                    Exit Select
                Case CChar("\\")
                    sb.Append("\\\\")
                    Exit Select
                Case CChar("\b")
                    sb.Append("\\b")
                    Exit Select
                Case CChar("\f")
                    sb.Append("\\f")
                    Exit Select
                Case CChar("\n")
                    sb.Append("\\n")
                    Exit Select
                Case CChar("\r")
                    sb.Append("\\r")
                    Exit Select
                Case CChar("\t")
                    sb.Append("\\t")
                    Exit Select
                Case Else
                    Dim i As Integer = Asc(ch)
                    If i < 32 OrElse i > 127 Then
                        sb.AppendFormat("\u{0:X04}", i)
                    Else
                        sb.Append(ch)
                    End If
                    Exit Select
            End Select
        Next
        sb.Append("""")
        Return sb.ToString()

    End Function


End Class

