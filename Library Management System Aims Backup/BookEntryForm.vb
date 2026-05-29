Imports MySql.Data.MySqlClient

Public Class BookEntryForm
    Private connString As String = "server=127.0.0.1;port=3306;uid=root;pwd=;database=library_db;AllowUserVariables=True;UseAffectedRows=True;"

    Private Sub BookEntryForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If GetBookCount() = 0 Then
            InsertRawData()
        End If
        LoadDataIntoGrid()
    End Sub

    Private Sub InsertRawData()
        Dim rawBooks As String() = {
        "710|Information System Concepts For Management|Henry C. Lucas Jr.|1978|IS101",
        "716|Management Information System|Kenneth Laudon|1996|IS101",
        "699|Management Information System|James Hicks Jr.|1984|IS101",
        "712|Information System|Paige Balzan|2011|IS102",
        "715|Management Information System|David Kroenke|1989|IS102",
        "705|Business Driven Information System|Paige Balzan|2008|IS201",
        "1034|Management Information System|Kenneth C. Laudon & Jane P. Laudon|1999|IS101"
    }

        Try
            Using conn As New MySqlConnection(connString)
                conn.Open()
                For Each book In rawBooks
                    Dim data() As String = book.Split("|"c)
                    Dim query As String = "INSERT INTO books (accession_number, title, author, copyright, course_code, quantity) VALUES (@acc, @title, @auth, @copy, @code, 1)"
                    Using cmd As New MySqlCommand(query, conn)
                        cmd.Parameters.AddWithValue("@acc", data(0))
                        cmd.Parameters.AddWithValue("@title", data(1))
                        cmd.Parameters.AddWithValue("@auth", data(2))
                        cmd.Parameters.AddWithValue("@copy", data(3))
                        cmd.Parameters.AddWithValue("@code", data(4))
                        cmd.ExecuteNonQuery()
                    End Using
                Next
            End Using
        Catch ex As Exception
            MessageBox.Show("Data Seed Error: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadDataIntoGrid()
        Try
            Using conn As New MySqlConnection(connString)
                Dim query As String = "SELECT accession_number AS 'Accession No.', title AS 'Title', author AS 'Author', copyright AS 'Copyright Date', course_code AS 'Course Code', quantity AS 'Quantity' FROM books"
                Dim adapter As New MySqlDataAdapter(query, conn)
                Dim dt As New DataTable()
                adapter.Fill(dt)
                dgvBooks.Columns.Clear()
                dgvBooks.DataSource = dt
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading grid: " & ex.Message)
        End Try
    End Sub

    Private Sub dgvBooks_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvBooks.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvBooks.Rows(e.RowIndex)
            txtAccession.Text = row.Cells(0).Value.ToString()
            txtTitle.Text = row.Cells(1).Value.ToString()
            txtAuthor.Text = row.Cells(2).Value.ToString()
            txtCopyright.Text = row.Cells(3).Value.ToString()
            txtCourseCode.Text = row.Cells(4).Value.ToString()
        End If
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Try
            Using conn As New MySqlConnection(connString)
                conn.Open()
                Dim query As String = "INSERT INTO books (accession_number, title, author, copyright, course_code, quantity) VALUES (@acc, @title, @auth, @copy, @code, 1)"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@acc", txtAccession.Text.Trim())
                    cmd.Parameters.AddWithValue("@title", txtTitle.Text.Trim())
                    cmd.Parameters.AddWithValue("@auth", txtAuthor.Text.Trim())
                    cmd.Parameters.AddWithValue("@copy", txtCopyright.Text.Trim())
                    cmd.Parameters.AddWithValue("@code", txtCourseCode.Text.Trim())
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            LoadDataIntoGrid()
            MessageBox.Show("Book added successfully!")
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        Try
            Using conn As New MySqlConnection(connString)
                conn.Open()
                Dim query As String = "UPDATE books SET title=@title, author=@auth, copyright=@copy, course_code=@code WHERE accession_number=@acc"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@acc", txtAccession.Text.Trim())
                    cmd.Parameters.AddWithValue("@title", txtTitle.Text.Trim())
                    cmd.Parameters.AddWithValue("@auth", txtAuthor.Text.Trim())
                    cmd.Parameters.AddWithValue("@copy", txtCopyright.Text.Trim())
                    cmd.Parameters.AddWithValue("@code", txtCourseCode.Text.Trim())
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            LoadDataIntoGrid()
            MessageBox.Show("Book updated successfully!")
        Catch ex As Exception
            MessageBox.Show("Error updating: " & ex.Message)
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If MessageBox.Show("Delete this record?", "Confirm", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            Try
                Using conn As New MySqlConnection(connString)
                    conn.Open()
                    Dim query As String = "DELETE FROM books WHERE accession_number=@acc"
                    Using cmd As New MySqlCommand(query, conn)
                        cmd.Parameters.AddWithValue("@acc", txtAccession.Text.Trim())
                        cmd.ExecuteNonQuery()
                    End Using
                End Using
                LoadDataIntoGrid()
            Catch ex As Exception
                MessageBox.Show("Error deleting: " & ex.Message)
            End Try
        End If
    End Sub

    Private Function GetBookCount() As Integer
        Dim count As Integer = 0
        Try
            Using conn As New MySqlConnection(connString)
                Dim cmd As New MySqlCommand("SELECT COUNT(*) FROM books", conn)
                conn.Open()
                count = Convert.ToInt32(cmd.ExecuteScalar())
            End Using
        Catch ex As Exception
            count = 0
        End Try
        Return count
    End Function

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        DashboardForm.Show()
        Me.Close()
    End Sub

    Private Sub Label8_Click(sender As Object, e As EventArgs) Handles Label8.Click
        DashboardForm.Show()
        Me.Close()
    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click
        DashboardForm.Show()
        Me.Close()
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged

    End Sub

    Private Sub dgvBooks_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvBooks.CellContentClick

    End Sub
End Class