Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtDisplay.Text = "0"
    End Sub

    Dim operacion As String
    Dim primerNumero As Double
    Dim segundoNumero As Double
    Dim resultado As Double
    Dim nuevoNumero As Boolean = True

    Private Sub BtnNumero_Click(sender As Object, e As EventArgs) Handles Btn0.Click, Btn1.Click, Btn2.Click,
        Btn3.Click, Btn4.Click, Btn5.Click, Btn6.Click, Btn7.Click, Btn8.Click, Btn9.Click

        Dim boton As Button = CType(sender, Button)

        If txtDisplay.Text = "0" Or nuevoNumero Then
            txtDisplay.Text = boton.Text
            nuevoNumero = False
        Else
            txtDisplay.Text &= boton.Text
        End If
    End Sub

    Private Sub Btnsumar_Click(sender As Object, e As EventArgs) Handles Btnsumar.Click
        Dim boton As Button = CType(sender, Button)
        primerNumero = Val(txtDisplay.Text)
        operacion = "+"
        nuevoNumero = True
    End Sub

    Private Sub Btnrestar_Click(sender As Object, e As EventArgs) Handles Btnrestar.Click
        Dim boton As Button = CType(sender, Button)
        primerNumero = Val(txtDisplay.Text)
        operacion = "-"
        nuevoNumero = True
    End Sub

    Private Sub Btnmultiplicar_Click(sender As Object, e As EventArgs) Handles Btnmultiplicar.Click
        Dim boton As Button = CType(sender, Button)
        primerNumero = Val(txtDisplay.Text)
        operacion = "*"
        nuevoNumero = True
    End Sub

    Private Sub Btndividir_Click(sender As Object, e As EventArgs) Handles Btndividir.Click
        Dim boton As Button = CType(sender, Button)
        primerNumero = Val(txtDisplay.Text)
        operacion = "/"
        nuevoNumero = True
    End Sub

    Private Sub Btnresultado_Click(sender As Object, e As EventArgs) Handles Btnresultado.Click
        segundoNumero = Val(txtDisplay.Text)

        Select Case operacion
            Case "+"
                resultado = primerNumero + segundoNumero
            Case "-"
                resultado = primerNumero - segundoNumero
            Case "*"
                resultado = primerNumero * segundoNumero
            Case "/"
                If segundoNumero = 0 Then
                    MessageBox.Show("Error: División por cero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If
                resultado = primerNumero / segundoNumero
        End Select

        txtDisplay.Text = resultado.ToString()
        nuevoNumero = True
    End Sub

    Private Sub Btnborrar_Click(sender As Object, e As EventArgs) Handles Btnborrar.Click
        txtDisplay.Text = "0"
        primerNumero = 0
        segundoNumero = 0
        resultado = 0
        operacion = ""
        nuevoNumero = True
    End Sub

    Private Sub BtnborrarUltimo_Click(sender As Object, e As EventArgs) Handles Btnborrar.Click
        If txtDisplay.Text.Length > 1 Then
            txtDisplay.Text = txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1)
        Else
            txtDisplay.Text = "0"
        End If
    End Sub

End Class