<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        txtDisplay = New TextBox()
        Btnborrar = New Button()
        Btndividir = New Button()
        Btn0 = New Button()
        Btn1 = New Button()
        Btn2 = New Button()
        Btn3 = New Button()
        Btn4 = New Button()
        Btn5 = New Button()
        Btn6 = New Button()
        Btn7 = New Button()
        Btn8 = New Button()
        Btn9 = New Button()
        Btnresultado = New Button()
        Btnmultiplicar = New Button()
        Btnrestar = New Button()
        Btnsumar = New Button()
        PictureBox1 = New PictureBox()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtDisplay
        ' 
        txtDisplay.Location = New Point(25, 74)
        txtDisplay.Name = "txtDisplay"
        txtDisplay.Size = New Size(146, 23)
        txtDisplay.TabIndex = 0
        ' 
        ' Btnborrar
        ' 
        Btnborrar.Location = New Point(23, 103)
        Btnborrar.Name = "Btnborrar"
        Btnborrar.Size = New Size(115, 33)
        Btnborrar.TabIndex = 1
        Btnborrar.Text = "borrar"
        Btnborrar.UseVisualStyleBackColor = True
        ' 
        ' Btndividir
        ' 
        Btndividir.Location = New Point(144, 103)
        Btndividir.Name = "Btndividir"
        Btndividir.Size = New Size(25, 33)
        Btndividir.TabIndex = 2
        Btndividir.Text = "/"
        Btndividir.UseVisualStyleBackColor = True
        ' 
        ' Btn0
        ' 
        Btn0.Location = New Point(23, 247)
        Btn0.Name = "Btn0"
        Btn0.Size = New Size(35, 30)
        Btn0.TabIndex = 3
        Btn0.Text = "0"
        Btn0.UseVisualStyleBackColor = True
        ' 
        ' Btn1
        ' 
        Btn1.Location = New Point(25, 213)
        Btn1.Name = "Btn1"
        Btn1.Size = New Size(35, 28)
        Btn1.TabIndex = 4
        Btn1.Text = "1"
        Btn1.UseVisualStyleBackColor = True
        ' 
        ' Btn2
        ' 
        Btn2.Location = New Point(64, 211)
        Btn2.Name = "Btn2"
        Btn2.Size = New Size(36, 33)
        Btn2.TabIndex = 5
        Btn2.Text = "2"
        Btn2.UseVisualStyleBackColor = True
        ' 
        ' Btn3
        ' 
        Btn3.Location = New Point(106, 211)
        Btn3.Name = "Btn3"
        Btn3.Size = New Size(32, 33)
        Btn3.TabIndex = 6
        Btn3.Text = "3"
        Btn3.UseVisualStyleBackColor = True
        ' 
        ' Btn4
        ' 
        Btn4.Location = New Point(23, 176)
        Btn4.Name = "Btn4"
        Btn4.Size = New Size(35, 29)
        Btn4.TabIndex = 7
        Btn4.Text = "4"
        Btn4.UseVisualStyleBackColor = True
        ' 
        ' Btn5
        ' 
        Btn5.Location = New Point(64, 176)
        Btn5.Name = "Btn5"
        Btn5.Size = New Size(36, 29)
        Btn5.TabIndex = 8
        Btn5.Text = "5"
        Btn5.UseVisualStyleBackColor = True
        ' 
        ' Btn6
        ' 
        Btn6.Location = New Point(106, 176)
        Btn6.Name = "Btn6"
        Btn6.Size = New Size(32, 29)
        Btn6.TabIndex = 9
        Btn6.Text = "6"
        Btn6.UseVisualStyleBackColor = True
        ' 
        ' Btn7
        ' 
        Btn7.Location = New Point(25, 142)
        Btn7.Name = "Btn7"
        Btn7.Size = New Size(33, 28)
        Btn7.TabIndex = 10
        Btn7.Text = "7"
        Btn7.UseVisualStyleBackColor = True
        ' 
        ' Btn8
        ' 
        Btn8.Location = New Point(64, 142)
        Btn8.Name = "Btn8"
        Btn8.Size = New Size(36, 28)
        Btn8.TabIndex = 11
        Btn8.Text = "8"
        Btn8.UseVisualStyleBackColor = True
        ' 
        ' Btn9
        ' 
        Btn9.Location = New Point(106, 142)
        Btn9.Name = "Btn9"
        Btn9.Size = New Size(32, 28)
        Btn9.TabIndex = 12
        Btn9.Text = "9"
        Btn9.UseVisualStyleBackColor = True
        ' 
        ' Btnresultado
        ' 
        Btnresultado.Location = New Point(64, 247)
        Btnresultado.Name = "Btnresultado"
        Btnresultado.Size = New Size(105, 30)
        Btnresultado.TabIndex = 13
        Btnresultado.Text = "="
        Btnresultado.UseVisualStyleBackColor = True
        ' 
        ' Btnmultiplicar
        ' 
        Btnmultiplicar.Location = New Point(144, 142)
        Btnmultiplicar.Name = "Btnmultiplicar"
        Btnmultiplicar.Size = New Size(25, 29)
        Btnmultiplicar.TabIndex = 14
        Btnmultiplicar.Text = "X"
        Btnmultiplicar.UseVisualStyleBackColor = True
        ' 
        ' Btnrestar
        ' 
        Btnrestar.Location = New Point(144, 177)
        Btnrestar.Name = "Btnrestar"
        Btnrestar.Size = New Size(25, 28)
        Btnrestar.TabIndex = 15
        Btnrestar.Text = "-"
        Btnrestar.UseVisualStyleBackColor = True
        ' 
        ' Btnsumar
        ' 
        Btnsumar.Location = New Point(144, 211)
        Btnsumar.Name = "Btnsumar"
        Btnsumar.Size = New Size(25, 30)
        Btnsumar.TabIndex = 16
        Btnsumar.Text = "+"
        Btnsumar.UseVisualStyleBackColor = True
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = My.Resources.Resources.Captura_de_pantalla_2025_09_05_201655
        PictureBox1.Location = New Point(12, 2)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(180, 66)
        PictureBox1.TabIndex = 17
        PictureBox1.TabStop = False
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(204, 288)
        Controls.Add(PictureBox1)
        Controls.Add(Btnsumar)
        Controls.Add(Btnrestar)
        Controls.Add(Btnmultiplicar)
        Controls.Add(Btnresultado)
        Controls.Add(Btn9)
        Controls.Add(Btn8)
        Controls.Add(Btn7)
        Controls.Add(Btn6)
        Controls.Add(Btn5)
        Controls.Add(Btn4)
        Controls.Add(Btn3)
        Controls.Add(Btn2)
        Controls.Add(Btn1)
        Controls.Add(Btn0)
        Controls.Add(Btndividir)
        Controls.Add(Btnborrar)
        Controls.Add(txtDisplay)
        Name = "Form1"
        Text = "Form1"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtDisplay As TextBox
    Friend WithEvents Btnborrar As Button
    Friend WithEvents Btndividir As Button
    Friend WithEvents Btn0 As Button
    Friend WithEvents Btn1 As Button
    Friend WithEvents Btn2 As Button
    Friend WithEvents Btn3 As Button
    Friend WithEvents Btn4 As Button
    Friend WithEvents Btn5 As Button
    Friend WithEvents Btn6 As Button
    Friend WithEvents Btn7 As Button
    Friend WithEvents Btn8 As Button
    Friend WithEvents Btn9 As Button
    Friend WithEvents Btnresultado As Button
    Friend WithEvents Btnmultiplicar As Button
    Friend WithEvents Btnrestar As Button
    Friend WithEvents Btnsumar As Button
    Friend WithEvents PictureBox1 As PictureBox

End Class
