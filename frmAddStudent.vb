Public Class frmAddStudent

    Public Property EditStudentId As Integer = 0

    Private Sub frmAddStudent_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If EditStudentId > 0 Then
            Text = "Update Student"
            Button5.Text = "Update"
            Dim std As New Student(EditStudentId)
            TextBox1.Text = std.FirstName
            TextBox2.Text = std.SecondName
            TextBox3.Text = std.ThirdName
            TextBox4.Text = std.LastName
            DateTimePicker1.Value = std.DOB
            If Not String.IsNullOrEmpty(std.Gender) Then
                ComboBox1.SelectedItem = std.Gender
            End If
        End If
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        If String.IsNullOrWhiteSpace(TextBox1.Text) OrElse
           String.IsNullOrWhiteSpace(TextBox4.Text) Then
            MessageBox.Show("First name and last name are required.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If ComboBox1.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a gender.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim std As New Student()
        std.FirstName = TextBox1.Text.Trim()
        std.SecondName = TextBox2.Text.Trim()
        std.ThirdName = TextBox3.Text.Trim()
        std.LastName = TextBox4.Text.Trim()
        std.Gender = ComboBox1.SelectedItem.ToString()
        std.DOB = DateTimePicker1.Value

        Dim success As Boolean
        If EditStudentId > 0 Then
            std.ID = EditStudentId
            success = std.Update()
        Else
            success = std.Insert()
        End If

        If success Then
            DialogResult = DialogResult.OK
            Close()
        Else
            MessageBox.Show("Could not save student.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        DialogResult = DialogResult.Cancel
        Close()
    End Sub

End Class
