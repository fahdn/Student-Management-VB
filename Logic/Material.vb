Imports System.Data.SqlClient
Imports System.Windows.Forms

Public Class Material

    Private Const LenMaterialName As Integer = 255

    Public Property ID As Integer
    Public Property MaterialName As String

    Public Sub New()
    End Sub

    Public Sub New(materialId As Integer)
        Load(materialId)
    End Sub

    Private Sub Load(materialId As Integer)

        Using con As SqlConnection = DatabaseHelper.GetConnection()

            Dim sql As String =
                "SELECT * FROM materials WHERE ID = @ID"

            Using cmd As New SqlCommand(sql, con)

                cmd.Parameters.AddWithValue("@ID", materialId)

                con.Open()

                Using reader As SqlDataReader = cmd.ExecuteReader()

                    If reader.Read() Then

                        ID = Convert.ToInt32(reader("ID"))
                        MaterialName = reader("material_name").ToString()

                    End If

                End Using

            End Using

        End Using

    End Sub

    ' =========================
    ' Assign student
    ' =========================
    Public Function AssignStudent(studentId As Integer) As Boolean

        Dim student As New Student(studentId)
        Return student.AssignToMaterial(ID)

    End Function

    ' =========================
    ' Remove student
    ' =========================
    Public Function RemoveStudent(studentId As Integer) As Boolean

        Dim student As New Student(studentId)
        Return student.RemoveFromMaterial(ID)

    End Function

    ' =========================
    ' Add attendance
    ' =========================
    Public Function AddAttendance(studentId As Integer,
                                  attendanceDate As Date) As Boolean

        Dim student As New Student(studentId)
        Return student.AddAttendance(ID, attendanceDate)

    End Function

    ' =========================
    ' Get all students in material
    ' =========================
    Public Function GetStudents() As DataTable

        Dim dt As New DataTable()

        Using con As SqlConnection = DatabaseHelper.GetConnection()

            Dim sql As String =
                "SELECT s.*
                 FROM students s
                 INNER JOIN material_students ms
                 ON s.ID = ms.student_id
                 WHERE ms.material_id = @material_id"

            Using cmd As New SqlCommand(sql, con)

                cmd.Parameters.AddWithValue("@material_id", ID)

                Using da As New SqlDataAdapter(cmd)

                    da.Fill(dt)

                End Using

            End Using

        End Using

        Return dt

    End Function

    ' =========================
    ' Get attendance by date
    ' =========================
    Public Function GetAttendance(attendanceDate As Date) As DataTable

        Dim dt As New DataTable()

        Using con As SqlConnection = DatabaseHelper.GetConnection()

            Dim sql As String =
                "SELECT s.*
                 FROM students s
                 INNER JOIN student_attendence sa
                 ON s.ID = sa.student_id
                 WHERE sa.material_id = @material_id
                 AND sa.[date] = @date"

            Using cmd As New SqlCommand(sql, con)

                cmd.Parameters.AddWithValue("@material_id", ID)
                cmd.Parameters.AddWithValue("@date", attendanceDate)

                Using da As New SqlDataAdapter(cmd)

                    da.Fill(dt)

                End Using

            End Using

        End Using

        Return dt

    End Function

    ' =========================
    ' Get all materials
    ' =========================
    Public Shared Function GetAllMaterials() As DataTable

        Dim dt As New DataTable()

        Using con As SqlConnection = DatabaseHelper.GetConnection()

            Dim sql As String =
                "SELECT * FROM materials
             ORDER BY material_name"

            Using da As New SqlDataAdapter(sql, con)

                da.Fill(dt)

            End Using

        End Using

        Return dt

    End Function

    ' =========================
    ' Get students attendance status
    ' =========================
    Public Shared Function GetStudentsAttendanceStatus(
                        materialId As Integer,
                        attendanceDate As Date) As DataTable

        Dim dt As New DataTable()

        Using con As SqlConnection = DatabaseHelper.GetConnection()

            Dim sql As String =
                "SELECT
                s.ID,
                s.firstName + ' ' + s.secondName + ' ' +  s.thirdName + ' ' + s.lastName as 'Full Name',

                CASE WHEN sa.ID IS NULL
                    THEN 'NOT ATTENDED'
                    ELSE 'ATTENDED' END AS attendance_status

            FROM
                (students s
                INNER JOIN material_students ms
                    ON s.ID = ms.student_id)

                LEFT JOIN student_attendence sa
                    ON s.ID = sa.student_id
                    AND sa.material_id = ms.material_id
                    AND sa.[date] = @date

            WHERE
                ms.material_id = @material_id

            ORDER BY
                s.firstName, s.lastName"

            Using cmd As New SqlCommand(sql, con)

                cmd.Parameters.AddWithValue("@date", attendanceDate)
                cmd.Parameters.AddWithValue("@material_id", materialId)

                Using da As New SqlDataAdapter(cmd)

                    da.Fill(dt)

                End Using

            End Using

        End Using

        Return dt

    End Function

    ' =========================
    ' Get students with grades
    ' =========================
    Public Shared Function GetStudentsGrades(
                        materialId As Integer) As DataTable

        Dim dt As New DataTable()

        Using con As SqlConnection = DatabaseHelper.GetConnection()

            Dim sql As String =
                "SELECT
                s.ID,
                s.firstName,
                s.secondName,
                s.thirdName,
                s.lastName,

                CASE WHEN g.grade IS NULL
                    THEN -1
                    ELSE g.grade END AS grade

            FROM
                (students s
                INNER JOIN material_students ms
                    ON s.ID = ms.student_id)

                LEFT JOIN grades g
                    ON s.ID = g.student_id
                    AND g.material_id = ms.material_id

            WHERE
                ms.material_id = @material_id

            ORDER BY
                s.firstName, s.lastName"

            Using cmd As New SqlCommand(sql, con)

                cmd.Parameters.AddWithValue("@material_id", materialId)

                Using da As New SqlDataAdapter(cmd)

                    da.Fill(dt)

                End Using

            End Using

        End Using

        Return dt

    End Function

    ' =========================
    ' Insert material
    ' =========================
    Public Function Insert() As Boolean
        Using con As SqlConnection = DatabaseHelper.GetConnection()

            Dim sql As String =
                "INSERT INTO materials (material_name) OUTPUT INSERTED.ID VALUES (@material_name)"
            Using cmd As New SqlCommand(sql, con)
                DatabaseHelper.AddNvarchar(cmd, "@material_name", MaterialName, LenMaterialName)
                con.Open()

                Dim result = cmd.ExecuteScalar()
                If result Is Nothing OrElse IsDBNull(result) Then
                    Return False
                End If

                ID = Convert.ToInt32(result)
                Return True
            End Using

        End Using

    End Function

    ' =========================
    ' Update material
    ' =========================
    Public Function Update() As Boolean
        If ID <= 0 Then Return False

        Using con As SqlConnection = DatabaseHelper.GetConnection()

            Dim sql As String = "UPDATE materials SET material_name = @material_name WHERE ID = @ID"
            Using cmd As New SqlCommand(sql, con)
                DatabaseHelper.AddNvarchar(cmd, "@material_name", MaterialName, LenMaterialName)
                cmd.Parameters.AddWithValue("@ID", ID)
                con.Open()
                Return cmd.ExecuteNonQuery() > 0
            End Using

        End Using

    End Function

    ' =========================
    ' Delete material
    ' =========================
    Public Function Delete() As Boolean
        If ID <= 0 Then Return False

        Using con As SqlConnection = DatabaseHelper.GetConnection()
            con.Open()




            Using cmd As New SqlCommand("DELETE FROM materials WHERE ID = @ID", con)
                cmd.Parameters.AddWithValue("@ID", ID)
                Return cmd.ExecuteNonQuery() > 0
            End Using

        End Using

    End Function

    ' =========================
    ' Students not enrolled in this material
    ' =========================
    Public Function GetStudentsNotInMaterial() As DataTable

        Dim dt As New DataTable()

        Using con As SqlConnection = DatabaseHelper.GetConnection()

            Dim sql As String =
                "SELECT s.*
                 FROM students s
                 WHERE s.ID NOT IN (
                    SELECT student_id FROM material_students WHERE material_id = @material_id
                 )
                 ORDER BY s.firstName, s.lastName"

            Using cmd As New SqlCommand(sql, con)
                cmd.Parameters.AddWithValue("@material_id", ID)
                Using da As New SqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using

        End Using

        Return dt

    End Function

    Public Function RemoveAttendance(studentId As Integer, attendanceDate As Date) As Boolean
        Dim student As New Student(studentId)
        Return student.RemoveAttendance(ID, attendanceDate)
    End Function

    Public Shared Function GetMaterialIdFromCombo(combo As ComboBox) As Integer
        If combo.SelectedIndex < 0 Then Return -1

        Dim selected = combo.SelectedValue
        If selected IsNot Nothing AndAlso Not IsDBNull(selected) Then
            If TypeOf selected Is DataRowView Then
                Return Convert.ToInt32(DirectCast(selected, DataRowView)("ID"))
            End If
            Return Convert.ToInt32(selected)
        End If

        If TypeOf combo.SelectedItem Is DataRowView Then
            Return Convert.ToInt32(DirectCast(combo.SelectedItem, DataRowView)("ID"))
        End If

        Return -1
    End Function

    Public Shared Sub BindMaterialsCombo(combo As ComboBox)
        Dim materials = GetAllMaterials()
        combo.DataSource = Nothing
        combo.DisplayMember = "material_name"
        combo.ValueMember = "ID"
        combo.DataSource = materials
        If combo.Items.Count > 0 Then
            combo.SelectedIndex = 0
        End If
    End Sub

End Class