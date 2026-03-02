Imports System.Windows.Forms
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports MySql.Data.MySqlClient
Imports Org.BouncyCastle.Crypto.Engines
Imports Microsoft.SqlServer.Server
Imports Org.BouncyCastle.Asn1.Cmp
Imports Mysqlx.XDevAPI

Public Class LoginForm
    Dim sqlconn As New MySqlConnection("Datasource=localhost;port=3306;username=root;password=rustan123@;Database=rustan")

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnexit.Click
        Dim iExit As DialogResult

        iExit = MessageBox.Show("confirm if you want to Exit", "TBI System Payroll", MessageBoxButtons.YesNo, CType(CType(MessageBoxIcon.Question, MessageBoxButtons), MessageBoxIcon))

        If iExit = DialogResult.Yes Then

            Application.Exit()
        Else iExit = DialogResult.No

        End If

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnlogin.Click
        Dim query As String = "SELECT * FROM rustan.admin WHERE 'username' = @username AND 'password' = @password", connection
        Dim command As New MySqlCommand(query, sqlconn)
        command.Parameters.AddWithValue("@username", user.Text)
        command.Parameters.AddWithValue("@password", pass.Text)

        Dim adapter As New MySqlDataAdapter(command)
        Dim table As New DataTable()
        adapter.Fill(table)
        If table.Rows.Count = 0 Then
            MessageBox.Show("Invalid User Or Password")
        Else
            MessageBox.Show("Logged In")
            Me.Hide()
            MainForm.Show()

        End If

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles user.TextChanged


    End Sub

    Private Sub PictureBox1_Click_1(sender As Object, e As EventArgs) Handles PictureBox1.Click

    End Sub

    Private Sub pass_TextChanged(sender As Object, e As EventArgs) Handles pass.TextChanged

    End Sub
End Class