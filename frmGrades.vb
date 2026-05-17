Imports System.Data

Public Class frmGrades

    Private Sub frmGrades_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Material.BindMaterialsCombo(ComboBox1)
        If ComboBox1.Items.Count > 0 Then
            RefreshGradesList()
        End If
    End Sub

    Private Function GetSelectedMaterialId() As Integer
        Return Material.GetMaterialIdFromCombo(ComboBox1)
    End Function

    Private Sub RefreshGradesList()
        DataGridView1.DataSource = Nothing

        Dim materialId = GetSelectedMaterialId()
        If materialId < 0 Then Exit Sub

        Dim source = Material.GetStudentsGrades(materialId)
        Dim display As New DataTable()
        display.Columns.Add("ID", GetType(Integer))
        display.Columns.Add("Full Name", GetType(String))
        display.Columns.Add("Grade", GetType(Double))
        display.Columns.Add("Passed ?", GetType(String))

        For Each row As DataRow In source.Rows
            Dim fullName = String.Format("{0} {1} {2} {3}",
                row("firstName"), row("secondName"), row("thirdName"), row("lastName")).Trim()
            Dim grade = Convert.ToDouble(row("grade"))
            display.Rows.Add(Convert.ToInt32(row("ID")), fullName, grade,
                             If(grade >= 50, "Yes", "No"))
        Next

        DataGridView1.AutoGenerateColumns = True
        DataGridView1.DataSource = display

        If DataGridView1.Columns.Contains("Full Name") Then
            DataGridView1.Columns("Full Name").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        End If
        If DataGridView1.Columns.Contains("ID") Then
            DataGridView1.Columns("ID").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
        End If
    End Sub

    Private Function GetSelectedStudentId() As Integer
        If DataGridView1.CurrentRow Is Nothing OrElse DataGridView1.CurrentRow.IsNewRow Then
            Return -1
        End If
        Dim cellVal = DataGridView1.CurrentRow.Cells("ID").Value
        If cellVal Is Nothing OrElse IsDBNull(cellVal) Then Return -1
        Return Convert.ToInt32(cellVal)
    End Function

    ''' <summary>
    ''' Ensures a click on any cell selects that row for toolbar actions.
    ''' </summary>
    Private Sub DataGridView1_CellClick(sender As Object,
                                        e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex < 0 OrElse e.RowIndex >= DataGridView1.Rows.Count Then Exit Sub

        Dim row = DataGridView1.Rows(e.RowIndex)
        DataGridView1.ClearSelection()
        row.Selected = True

        Dim colIdx = e.ColumnIndex
        If colIdx < 0 OrElse colIdx >= DataGridView1.ColumnCount Then
            colIdx = GetFirstVisibleColumnIndex(DataGridView1)
        End If
        If colIdx >= 0 Then
            DataGridView1.CurrentCell = row.Cells(colIdx)
        End If
    End Sub

    Private Shared Function GetFirstVisibleColumnIndex(dgv As DataGridView) As Integer
        For i = 0 To dgv.Columns.Count - 1
            If dgv.Columns(i).Visible Then Return i
        Next
        Return If(dgv.Columns.Count > 0, 0, -1)
    End Function

    Private Function PromptForGrade(currentGrade As String) As Double?
        Dim input = InputBox("Enter grade (0-100):", "Grade", currentGrade)
        If String.IsNullOrWhiteSpace(input) Then Return Nothing

        Dim grade As Double
        If Not Double.TryParse(input, grade) OrElse grade < 0 OrElse grade > 100 Then
            MessageBox.Show("Please enter a valid grade between 0 and 100.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return Nothing
        End If
        Return grade
    End Function

    Private Sub SaveGradeForSelection()
        Dim studentId = GetSelectedStudentId()
        Dim materialId = GetSelectedMaterialId()
        If studentId < 0 Then
            MessageBox.Show("Please select a student.", "Grades",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If materialId < 0 Then Exit Sub

        Dim currentGrade = "0"
        If DataGridView1.CurrentRow IsNot Nothing AndAlso DataGridView1.Columns.Contains("Grade") Then
            currentGrade = Convert.ToString(DataGridView1.CurrentRow.Cells("Grade").Value)
        End If

        Dim gradeValue = PromptForGrade(currentGrade)
        If Not gradeValue.HasValue Then Exit Sub

        Dim std As New Student(studentId)
        If std.SetGrade(materialId, gradeValue.Value) Then
            RefreshGradesList()
        Else
            MessageBox.Show("Could not save grade.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        SaveGradeForSelection()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        SaveGradeForSelection()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim studentId = GetSelectedStudentId()
        Dim materialId = GetSelectedMaterialId()
        If studentId < 0 Then
            MessageBox.Show("Please select a student.", "Grades",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If materialId < 0 Then Exit Sub

        Dim std As New Student(studentId)
        If std.RemoveGrade(materialId) Then
            RefreshGradesList()
        Else
            MessageBox.Show("Could not remove grade.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) _
        Handles ComboBox1.SelectedIndexChanged
        RefreshGradesList()
    End Sub

End Class
