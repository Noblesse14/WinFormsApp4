Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim computer As String = ""
        Dim radio As String = ""
        Dim hobbies As String = ""

        ' Validate radio buttons
        If RadioButton1.Checked Then
            radio = RadioButton1.Text
        ElseIf RadioButton2.Checked Then
            radio = RadioButton2.Text
        Else
            MsgBox("Please select a radio button")
            Exit Sub
        End If

        ' Validate ComboBox selection
        If ComboBox1.SelectedIndex <> -1 Then
            computer = ComboBox1.Text
        Else
            MsgBox("Please select from the combo box")
            Exit Sub
        End If

        ' Collect selected hobbies from CheckBoxes
        Dim selectedHobbies As New List(Of String)
        ' If CheckBoxes are inside a container like GroupBox or Panel, specify it, e.g., GroupBoxHobbies.Controls
        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is CheckBox Then
                Dim cb As CheckBox = DirectCast(ctrl, CheckBox)
                If cb.Checked Then
                    selectedHobbies.Add(cb.Text)
                End If
            End If
        Next

        If selectedHobbies.Count > 0 Then
            hobbies = String.Join(", ", selectedHobbies)
        Else
            hobbies = "No hobbies selected"
        End If

        ' Display results
        Label1.Text = computer
        Label2.Text = radio
        Label3.Text = hobbies
    End Sub
End Class