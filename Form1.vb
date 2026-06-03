Public Class Form1

    ' ==========================================
    ' PART B: EXIT BUTTON LOGIC (Button4)
    ' ==========================================
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        ' Closes the application form smoothly
        Me.Close()
    End Sub

    ' ==========================================
    ' PART C: RESET BUTTON LOGIC (Button3)
    ' ==========================================
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        ' Clears all text input fields using the built-in Clear function
        TextBox1.Clear() ' Customer Name
        TextBox2.Clear() ' Address
        TextBox3.Clear() ' City
        TextBox4.Clear() ' State
        TextBox5.Clear() ' Zip
        TextBox6.Clear() ' Vehicle Info
        TextBox7.Clear() ' Large Multiline Summary Box

        ' Resets all selection RadioButtons to unchecked
        RadioButton1.Checked = False ' Auto
        RadioButton2.Checked = False ' Truck
        RadioButton3.Checked = False ' Commercial

        RadioButton4.Checked = False ' Gray
        RadioButton5.Checked = False ' Yellow
        RadioButton6.Checked = False ' Green
        RadioButton7.Checked = False ' Blue

        ' Resets CheckBox back to its default state
        CheckBox1.Checked = True

        ' Automatically places your cursor back into the first name field
        TextBox1.Focus()
    End Sub

    ' ==========================================
    ' PART A: DISPLAY BUTTON LOGIC (Button2)
    ' ==========================================
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim customerName As String = TextBox1.Text
        Dim vehicleType As String = ""
        Dim vehicleColor As String = ""

        ' Check which Vehicle Type RadioButton is chosen
        If RadioButton1.Checked Then
            vehicleType = "Auto"
        ElseIf RadioButton2.Checked Then
            vehicleType = "Truck"
        ElseIf RadioButton3.Checked Then
            vehicleType = "Commercial Truck"
        End If

        ' Check which Color RadioButton is chosen
        If RadioButton4.Checked Then
            vehicleColor = "GMC "
        ElseIf RadioButton5.Checked Then
            vehicleColor = "Yellow "
        ElseIf RadioButton6.Checked Then
            vehicleColor = "Green "
        ElseIf RadioButton7.Checked Then
            vehicleColor = "Blue "
        End If

        ' Create the full string title and display it in the vehicle info box
        Dim completeVehicleInfo As String = vehicleColor & vehicleType
        TextBox6.Text = completeVehicleInfo

        ' Construct the multi-line paragraph text matching your prompt exactly
        Dim messageSummary As String = ""
        messageSummary &= "Congratulations " & customerName & "!" & Environment.NewLine
        messageSummary &= "Discount repair parts for your selected " & completeVehicleInfo & " "
        messageSummary &= "are available by contacting us at 800-555-1925."

        TextBox7.Text = messageSummary
    End Sub

    ' ==========================================
    ' PART D: PRINT BUTTON LOGIC (Button1)
    ' ==========================================
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' Displays a simple popup message confirming the print action for the lab
        MessageBox.Show("Sending customer report to printer...", "Print Document", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' CheckBox logic to hide or show the large summary block
    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked = True Then
            TextBox7.Visible = True
        Else
            TextBox7.Visible = False
        End If
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class