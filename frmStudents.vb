Public Class frmStudents

    Private Sub RefreshGrid()
        DataGridView1.DataSource = Student.GetAllStudents()
    End Sub

    Private Function GetSelectedStudentId() As Integer
        If DataGridView1.SelectedRows.Count = 0 Then Return -1
        Return Convert.ToInt32(DataGridView1.SelectedRows(0).Cells("ID").Value)
    End Function

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim studentId = GetSelectedStudentId()
        If studentId < 0 Then
            MessageBox.Show("Please select a student to update.", "Update Student",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim frmAdd As New frmAddStudent With {.EditStudentId = studentId}
        If frmAdd.ShowDialog() = DialogResult.OK Then
            RefreshGrid()
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim studentId = GetSelectedStudentId()
        If studentId < 0 Then
            MessageBox.Show("Please select a student to delete.", "Delete Student",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim result = MessageBox.Show("Delete this student and all related records?",
                                     "Confirm Delete",
                                     MessageBoxButtons.YesNo,
                                     MessageBoxIcon.Question)
        If result <> DialogResult.Yes Then Exit Sub

        Dim std As New Student(studentId)
        If std.Delete() Then
            RefreshGrid()
        Else
            MessageBox.Show("Could not delete student.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dim frmAdd As New frmAddStudent()
        If frmAdd.ShowDialog() = DialogResult.OK Then
            RefreshGrid()
        End If
    End Sub

    Private Sub frmStudents_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RefreshGrid()
    End Sub

End Class
