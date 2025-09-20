Namespace FuncionesVariasF15.Academico
    Public Class Academico

        Public Shared Function SemestreActual(anio As Integer, ciclo As Integer) As String
            If ciclo = 1 Then
                Return anio & " - Semestre 1"
            Else
                Return anio & " - Semestre 2"
            End If
        End Function

    End Class
End Namespace
