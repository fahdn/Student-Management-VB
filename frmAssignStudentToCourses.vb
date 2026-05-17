Public Class frmAssignStudentToMaterials

    Private Sub frmAssignStudentToMaterials_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Material.BindMaterialsCombo(ComboBox1)
        If ComboBox1.Items.Count > 0 Then
            RefreshLists()
        End If
    End Sub

    Private Function GetCurrentMaterial() As Material
        Dim materialId = Material.GetMaterialIdFromCombo(ComboBox1)
        If materialId < 0 Then Return Nothing
        Return New Material(materialId)
    End Function

    Private Sub RefreshLists()
        ListBox1.Items.Clear()
        ListBox2.Items.Clear()

        Dim mat = GetCurrentMaterial()
        If mat Is Nothing Then Exit Sub

        Dim unassigned = mat.GetStudentsNotInMaterial()
        For Each row As DataRow In unassigned.Rows
            ListBox1.Items.Add(New StudentListItem(
                Convert.ToInt32(row("ID")),
                Student.GetDisplayNameFromRow(row)))
        Next

        Dim enrolled = mat.GetStudents()
        For Each row As DataRow In enrolled.Rows
            ListBox2.Items.Add(New StudentListItem(
                Convert.ToInt32(row("ID")),
                Student.GetDisplayNameFromRow(row)))
        Next
    End Sub

    Private Function GetSelectedStudentId(listBox As ListBox) As Integer
        If listBox.SelectedItem Is Nothing Then Return -1
        Return DirectCast(listBox.SelectedItem, StudentListItem).StudentId
    End Function

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim mat = GetCurrentMaterial()
        If mat Is Nothing Then Exit Sub

        Dim studentId = GetSelectedStudentId(ListBox1)
        If studentId < 0 Then
            MessageBox.Show("Please select a student from the left list.", "Assign",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If Not mat.AssignStudent(studentId) Then
            MessageBox.Show("Student is already assigned to this material.", "Assign",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
        RefreshLists()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim mat = GetCurrentMaterial()
        If mat Is Nothing Then Exit Sub

        Dim studentId = GetSelectedStudentId(ListBox2)
        If studentId < 0 Then
            MessageBox.Show("Please select a student from the right list.", "Unassign",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        mat.RemoveStudent(studentId)
        RefreshLists()
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) _
        Handles ComboBox1.SelectedIndexChanged
        RefreshLists()
    End Sub

    Private Class StudentListItem
        Public ReadOnly StudentId As Integer
        Private ReadOnly _displayName As String

        Public Sub New(studentId As Integer, displayName As String)
            Me.StudentId = studentId
            _displayName = displayName
        End Sub

        Public Overrides Function ToString() As String
            Return _displayName
        End Function
    End Class

End Class
