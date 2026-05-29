Imports MySql.Data.MySqlClient

Public Class DashboardForm

    Private conString As String = "server=127.0.0.1;port=3306;uid=root;pwd=;database=library_db;AllowUserVariables=True;UseAffectedRows=True;"

    Private Sub btnBookEntry_Click(sender As Object, e As EventArgs) Handles btnBookEntry.Click
        BookEntryForm.Show()
        Me.Hide()
    End Sub

    Private Sub btnStudents_Click(sender As Object, e As EventArgs) Handles btnStudents.Click
        StudentForm.Show()
        Me.Hide()
    End Sub

    Private Sub btnBorrow_Click(sender As Object, e As EventArgs) Handles btnBorrow.Click
        BorrowBooks.Show()
        Me.Hide()
    End Sub

    Private Sub btnReturn_Click(sender As Object, e As EventArgs) Handles btnReturn.Click
        ReturnBooks.Show()
        Me.Hide()
    End Sub

    Private Sub DashboardForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnExportReport_Click(sender As Object, e As EventArgs) Handles btnExportReport.Click
        Try
            Using conn As New MySqlConnection(conString)
                conn.Open()
                Dim query As String = "SELECT * FROM transactions"
                Dim adapter As New MySqlDataAdapter(query, conn)
                Dim table As New DataTable()
                adapter.Fill(table)

                Dim filePath As String = "Library_Report_" & DateTime.Now.ToString("yyyyMMdd") & ".csv"

                Using sw As New System.IO.StreamWriter(filePath)
                    For Each col As DataColumn In table.Columns
                        sw.Write(col.ColumnName & ",")
                    Next
                    sw.WriteLine()

                    For Each row As DataRow In table.Rows
                        For i As Integer = 0 To table.Columns.Count - 1
                            sw.Write(row(i).ToString() & ",")
                        Next
                        sw.WriteLine()
                    Next
                End Using

                MessageBox.Show("Report generated successfully!")
            End Using
        Catch ex As Exception
            MessageBox.Show("Error generating report: " & ex.Message)
        End Try
    End Sub

    Private ReadOnly Property Row(i As Integer) As Object
        Get
            Throw New NotImplementedException()
        End Get
    End Property
End Class
