Imports System.Web.UI

Namespace FuncionesVariasF15.Mensajes
    Public Class Notificador

        Public Enum TipoMensaje
            Exito
            Advertencia
            Err
            Informacion
        End Enum

        Public Shared Sub MostrarMensaje(pagina As Page, mensaje As String, tipo As TipoMensaje)
            Dim script As String = "mostrarNotificacion('" & mensaje & "', '" & tipo.ToString().ToLower() & "');"
            pagina.ClientScript.RegisterStartupScript(pagina.GetType(), "msg", script, True)
        End Sub

    End Class
End Namespace


