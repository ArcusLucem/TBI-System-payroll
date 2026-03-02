
Imports System.ComponentModel
Imports System.DirectoryServices.ActiveDirectory
Imports System.Drawing
Imports System.Drawing.Text
Imports System.Runtime.InteropServices.ComTypes
Imports System.Runtime.Remoting.Channels
Imports System.Windows.Forms
Imports Microsoft.VisualBasic.ApplicationServices
Imports Microsoft.VisualBasic.Devices
Imports MySql.Data.MySqlClient
Imports Mysqlx
Imports Mysqlx.XDevAPI.Relational
Imports Org.BouncyCastle.Asn1.Misc
Imports Org.BouncyCastle.Bcpg
Imports Org.BouncyCastle.Cms
Imports Org.BouncyCastle.Tls


Partial Public Class MainForm
    Dim sqlConn As New MySqlConnection
    Dim sqlCmd As New MySqlCommand
    Dim sqlRd As MySqlDataReader
    Dim sqldt As New DataTable
    Dim sqldata As New MySqlDataAdapter

    Dim server As String = "localhost"
    Dim username As String = "root"
    Dim password As String = "rustan123@"
    Dim database As String = "rustan"

    Private bitmap As Bitmap

    Public Sub updateTable()
        sqlConn.ConnectionString = "Server =" & server & ";User Id=" & username & ";password =" & password & ";database=" & database

        sqlConn.Open()
        sqlCmd.Connection = sqlConn
        sqlCmd.CommandText = "SELECT * FROM rustan.payroll"
        sqlRd = sqlCmd.ExecuteReader
        sqldt.Load(sqlRd)
        sqlRd.Close()
        sqlConn.Close()
        DataGridView1.DataSource = sqldt

    End Sub




    Private Sub Hidepanels()
        Panel2.Visible = False
        Panel4.Visible = False
        Panel5.Visible = False
        Panel6.Visible = False
        Panel3.Visible = False
        Panel7.Visible = False

    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Hidepanels()
        Panel2.Visible = True
    End Sub

    Private Function query() As MySqlCommand
        Throw New NotImplementedException()
    End Function

    Private Sub Button5_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Hidepanels()
        Panel4.Visible = True

    End Sub
    Private Sub getData()

    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs)


    End Sub

    Private Sub Panel5_Paint(sender As Object, e As Windows.Forms.PaintEventArgs)

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Hidepanels()
        Panel5.Visible = True

    End Sub

    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs) Handles Panel2.Paint


    End Sub

    Private Sub Panel5_Paint_1(sender As Object, e As PaintEventArgs) Handles Panel5.Paint

    End Sub

    Private Sub Button7_Click_1(sender As Object, e As EventArgs) Handles Button7.Click
        sqlConn.ConnectionString = "Server =" & server & ";User Id=" & username & ";password =" & password & ";database=" & database
        Try
            sqlConn.Open()
            Dim query As String = "Select (username,password) From rustan.admin 'username' = @username and 'password' = @password"
            Dim sqlCmd As New MySqlCommand(query, sqlConn)

            sqlCmd.Parameters.AddWithValue("@username", TextBox1.Text)
            sqlCmd.Parameters.AddWithValue("@password", TextBox2.Text)

            sqlCmd.ExecuteNonQuery()

            MessageBox.Show("Account Successfully Set")

            TextBox1.Clear()
            TextBox2.Clear()

            sqlConn.Close()


        Catch ex As Exception
            MessageBox.Show(ex.Message)
            sqlConn.Close()
        End Try
    End Sub


    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        updateTable()
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub Label9_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Button8_Click_1(sender As Object, e As EventArgs)

        Dim salary As Decimal
        If Not Decimal.TryParse(DateStart.Text, salary) Then
            MessageBox.Show("please enter a valid salary")
            Exit Sub
        End If

        sqlConn.ConnectionString = "Server =" + server + ";" + "User Id=" + username + ";" _
          + "password =" + password + ";" + "database=" + database

        Dim sqlquery As String = "Insert into rustan.payroll(ApplicantNumber, FullName, PhoneNumber, Adress, EmailAdress, Position, Salary)
values(@ApplicantNumber, @FullName, @PhoneNumber, @Adress, @EmailAdress, @Position, @Salary)"

        sqlCmd = New MySqlCommand(sqlquery, sqlConn)
        sqlCmd.Parameters.AddWithValue("@ApplicantNumber", CInt(idnumber.Value))
        sqlCmd.Parameters.AddWithValue("@FullName", Full_name.Text)
        sqlCmd.Parameters.AddWithValue("@EmailAdress", Email_ad.Text)
        sqlCmd.Parameters.AddWithValue("Position", Position.Text)
        sqlCmd.Parameters.AddWithValue("@Salary", salary)

        sqlConn.Open()
        sqlCmd.ExecuteNonQuery()
        updateTable()
        MessageBox.Show("Employee added Successfully")
    End Sub

    Private Sub Home_Click(sender As Object, e As EventArgs) Handles Home.Click
        Hidepanels()
        Panel6.Visible = True
    End Sub



    Private Sub Button15_Click(sender As Object, e As EventArgs)
        Hidepanels()
        Panel4.Visible = True
    End Sub
    Private Sub Button17_Click(sender As Object, e As EventArgs) Handles Button17.Click
        Food_Allowance.Clear()
        Email_ad.Clear()
        Position.SelectedItem = Nothing
        idnumber.Value = 0
        Full_name.Clear()
        Salary_per_hr.Clear()
        Gender.SelectedItem = Nothing
    End Sub

    Private Sub TextBox22_TextChanged(sender As Object, e As EventArgs) Handles Salary_per_hr.TextChanged

    End Sub

    Private Sub Button19_Click(sender As Object, e As EventArgs) Handles Exit3.Click
        Hidepanels()
        Panel6.Visible = True



    End Sub

    Private Sub Button14_Click(sender As Object, e As EventArgs) Handles Button14.Click
        Dim iExit As DialogResult

        iExit = MessageBox.Show("confirm if you want to Exit", "TBI System Payroll", MessageBoxButtons.YesNo, CType(CType(MessageBoxIcon.Question, MessageBoxButtons), MessageBoxIcon))

        If iExit = DialogResult.Yes Then

            Application.Exit()
        Else iExit = DialogResult.No

        End If
    End Sub

    Private Sub Panel8_Paint(sender As Object, e As PaintEventArgs)

    End Sub

    Private Sub Button8_Click_2(sender As Object, e As EventArgs)
        Hidepanels()
        Panel6.Visible = True

    End Sub

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Exit1.Click
        Hidepanels()
        Panel6.Visible = True

    End Sub

    Private Sub Button9_Click_1(sender As Object, e As EventArgs)
        Hidepanels()
        Panel6.Visible = True
    End Sub

    Private Sub Button15_Click_1(sender As Object, e As EventArgs) Handles Exit2.Click
        Hidepanels()
        Panel6.Visible = True
    End Sub

    Private Sub DateStart_ValueChanged(sender As Object, e As EventArgs) Handles DateStart.ValueChanged

    End Sub

    Private Sub TextBox20_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub Panel7_Paint(sender As Object, e As PaintEventArgs)

    End Sub

    Private Sub Label25_Click(sender As Object, e As EventArgs) Handles Label25.Click

    End Sub

    Private Sub Cleartext_Click(sender As Object, e As EventArgs) Handles Cleartext.Click
        Allowance.Clear()
        Hours.Clear()
        EmpIDName.Clear()
        EmployeeName.SelectedItem = Nothing
        TaxDeduct.Clear()
        Gross.Clear()
        NetSalary.Clear()

    End Sub

    Private Sub SaveOvertime_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Panel4_Paint(sender As Object, e As PaintEventArgs) Handles Panel4.Paint

    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click

    End Sub

    Private Sub Label11_Click(sender As Object, e As EventArgs) Handles Label11.Click

    End Sub

    Private Sub NetSalary_TextChanged(sender As Object, e As EventArgs) Handles NetSalary.TextChanged

    End Sub

    Private Sub Label29_Click(sender As Object, e As EventArgs) Handles Label29.Click

    End Sub

    Private Sub Label13_Click(sender As Object, e As EventArgs) Handles Label13.Click

    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        Hidepanels()
        Panel7.Visible = True
    End Sub

    Private Sub TextBox7_TextChanged(sender As Object, e As EventArgs) Handles tax_deduct.TextChanged

    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Hidepanels()
        Panel6.Visible = True

    End Sub

    Private Sub Panel3_Paint(sender As Object, e As PaintEventArgs) Handles Panel3.Paint

    End Sub

    Private Sub Button5_Click_1(sender As Object, e As EventArgs) Handles Button5.Click
        emp_id.Clear()
        hrs.Clear()
        hrs_rate.Clear()
        basic_salary.Clear()
        fd_allowance.Clear()
        gross_salary.Clear()
        tax_deduct.Clear()
        net_salary.Clear()
        pay_date.Clear()
        period_date1.Clear()
        period_date2.Clear()
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        Hidepanels()
        Panel3.Visible = True
    End Sub

    Private Sub Button11_Click_1(sender As Object, e As EventArgs) Handles Button11.Click
        Hidepanels()
        Panel6.Visible = True
    End Sub

    Private Sub Label40_Click(sender As Object, e As EventArgs) Handles Label40.Click

    End Sub

    Private Sub Label45_Click(sender As Object, e As EventArgs) Handles Label45.Click

    End Sub

    Private Sub Label46_Click(sender As Object, e As EventArgs) Handles Label46.Click

    End Sub

    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click

    End Sub

    Private Sub Panel7_Paint_1(sender As Object, e As PaintEventArgs) Handles Panel7.Paint

    End Sub
End Class