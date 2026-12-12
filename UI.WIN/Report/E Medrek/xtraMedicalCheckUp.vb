Imports DataAccess
Imports System.Globalization
Imports System.Collections.Generic
Imports Newtonsoft.Json

Public Class xtraMedicalCheckUp
    Private watermarkImage As Bitmap
    Private ReadOnly physicalStatusLabelWidths As New Dictionary(Of String, Single)(StringComparer.Ordinal)

    Private Sub xtra_BeforePrint(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintEventArgs) Handles MyBase.BeforePrint
        'Me.Watermark.Text = String.Empty
        'Dim watermarkPath As String = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "watermark.png")
        'If Not System.IO.File.Exists(watermarkPath) Then
        '    Throw New System.IO.FileNotFoundException("File watermark.png tidak ditemukan.", watermarkPath)
        'End If

        'Using sourceImage As Image = My.Resources.LogoRS
        '    Dim scaledImage As New Bitmap(
        '        Math.Max(1, CInt(sourceImage.Width * 1.5)),
        '        Math.Max(1, CInt(sourceImage.Height * 1.5)))

        '    scaledImage.SetResolution(sourceImage.HorizontalResolution, sourceImage.VerticalResolution)
        '    Using graphics As Graphics = Graphics.FromImage(scaledImage)
        '        graphics.InterpolationMode = Drawing2D.InterpolationMode.HighQualityBicubic
        '        graphics.DrawImage(sourceImage, New Rectangle(0, 0, scaledImage.Width, scaledImage.Height))
        '    End Using

        '    If watermarkImage IsNot Nothing Then
        '        watermarkImage.Dispose()
        '    End If
        '    watermarkImage = scaledImage
        'End Using

        'Me.Watermark.Image = watermarkImage
        'Me.Watermark.ImageAlign = Drawing.ContentAlignment.MiddleCenter
        'Me.Watermark.ImageViewMode = DevExpress.XtraPrinting.Drawing.ImageViewMode.Clip
        'Me.Watermark.ImageTransparency = 195
        'Me.Watermark.ShowBehind = True

        Try
            XrPictureBox2.Image = GetImageFromURL(GetCurrentColumnValue("MemoEdit37").ToString())
        Catch ex As Exception

        End Try

        Try

            Dim value1 As Object = GetCurrentColumnValue("KDMEDICALCHECKUP")
            Dim value2 As Object = GetCurrentColumnValue("DATE")

            If value1 IsNot Nothing Then
                Dim oKoding As New Digital.clsDigital_MedicalChekUp
                Dim ds = oKoding.GetData(value1.ToString())
                If ds IsNot Nothing Then
                    Dim NewCopy As String = sAlamatTandaTanganDokter & ds.KDDOCTOR & "_TTD" & ".png"
                    Dim NewCopy_Cap As String = sAlamatTandaTanganDokter & ds.KDDOCTOR & "_CAP" & ".png"

                    Dim oStaff As New Reference.clsDoctor

                    If ds.KDDOCTOR <> "" Then
                        If FileIO.FileSystem.FileExists(NewCopy) Then
                            XrPictureBox3.Image = GetImageFromURL(NewCopy)
                        Else
                            Dim dsDoctor = oStaff.GetData(ds.KDDOCTOR)

                            If dsDoctor IsNot Nothing Then
                                If dsDoctor.KDCUSTOMER <> "" Then
                                    Try
                                        Dim SaveImage As New Bitmap(GetImageFromURL(AlamatDownloadIamge1 & dsDoctor.KDCUSTOMER & "/" & dsDoctor.KDCUSTOMER & ".png"))
                                        SaveImage.Save(NewCopy, Imaging.ImageFormat.Png)
                                        SaveImage.Dispose()

                                        XrPictureBox3.Image = GetImageFromURL(NewCopy)
                                    Catch ex As Exception
                                        XrPictureBox3.Image = GetImageFromURL(AlamatDownloadIamge1 & dsDoctor.KDCUSTOMER & "/" & dsDoctor.KDCUSTOMER & ".png")
                                    End Try

                                End If
                            End If
                        End If

                        If FileIO.FileSystem.FileExists(NewCopy_Cap) Then
                            XrPictureBox5.Image = GetImageFromURL(NewCopy_Cap)
                        Else
                            Dim dsDoctor = oStaff.GetData(ds.KDDOCTOR)

                            If dsDoctor IsNot Nothing Then
                                Try
                                    Dim SaveImage As New Bitmap(ByteArrayToImage(dsDoctor.ATTACHMENT.ToArray()))
                                    SaveImage.Save(NewCopy_Cap, Imaging.ImageFormat.Png)
                                    SaveImage.Dispose()

                                    Dim sCast1 = ByteArrayToImage(dsDoctor.ATTACHMENT.ToArray())
                                    XrPictureBox5.Image = GetImageFromURL(NewCopy_Cap)
                                Catch ex As Exception

                                End Try
                            End If
                        End If

                    End If

                End If
            End If
            If value2 IsNot Nothing Then
                lblTANGGAL.Text = "Bandung Barat, " & CDate(value2.ToString()).ToString("dd-MM-yyyy")
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub XrTableCell15_BeforePrint(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintEventArgs) Handles XrTableCell15.BeforePrint
        Dim examinationDate As Object = GetCurrentColumnValue("DATE")
        If examinationDate Is Nothing OrElse Convert.IsDBNull(examinationDate) Then
            XrTableCell15.Text = String.Empty
            Return
        End If

        XrTableCell15.Text = Convert.ToDateTime(examinationDate).ToString("d MMMM yyyy", CultureInfo.GetCultureInfo("id-ID"))
    End Sub

    Private Sub AnamnesisStatus_BeforePrint(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintEventArgs) _
        Handles XrCheckBox1.BeforePrint, XrCheckBox3.BeforePrint, XrCheckBox5.BeforePrint, XrCheckBox7.BeforePrint,
                XrCheckBox9.BeforePrint, XrCheckBox11.BeforePrint
        Dim statusLabel As DevExpress.XtraReports.UI.XRLabel = DirectCast(sender, DevExpress.XtraReports.UI.XRLabel)
        Dim values As String() = Convert.ToString(statusLabel.Tag).Split("|"c)
        If values.Length <> 4 Then
            Throw New InvalidOperationException("Pasangan field status anamnesis tidak valid.")
        End If

        If IsSelected(GetCurrentColumnValue(values(0))) Then
            statusLabel.Text = values(2)
        ElseIf IsSelected(GetCurrentColumnValue(values(1))) Then
            statusLabel.Text = values(3)
        Else
            statusLabel.Text = "-"
        End If
    End Sub

    Private Sub ConclusionStatus_BeforePrint(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintEventArgs) Handles XrCheckBox95.BeforePrint
        Dim selectedValues As New System.Collections.Generic.List(Of String)()
        If IsSelected(GetCurrentColumnValue("CheckEdit93")) Then selectedValues.Add("Fit To Work")
        If IsSelected(GetCurrentColumnValue("CheckEdit94")) Then selectedValues.Add("Unfit To Work")
        If IsSelected(GetCurrentColumnValue("CheckEdit95")) Then selectedValues.Add("Fit With Note")

        If selectedValues.Count = 0 Then
            XrCheckBox95.Text = "-"
        Else
            XrCheckBox95.Text = String.Join(", ", selectedValues.ToArray())
        End If
    End Sub

    Private Sub ColorBlindnessStatus_BeforePrint(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintEventArgs) Handles XrCheckBox16.BeforePrint
        Dim selectedValues As New System.Collections.Generic.List(Of String)()
        If IsSelected(GetCurrentColumnValue("CheckEdit16")) Then selectedValues.Add("Tidak Buta Warna")
        If IsSelected(GetCurrentColumnValue("CheckEdit17")) Then selectedValues.Add("Buta Warna Total")
        If IsSelected(GetCurrentColumnValue("CheckEdit18")) Then selectedValues.Add("Buta Warna Parsial")

        If selectedValues.Count = 0 Then
            XrCheckBox16.Text = "-"
        Else
            XrCheckBox16.Text = String.Join(", ", selectedValues.ToArray())
        End If
    End Sub

    Private Sub CurrentIllnessHistoryText_BeforePrint(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintEventArgs) Handles XrTableCell48.BeforePrint
        SetConditionalMemoText(XrTableCell48, "MemoEdit2", "CheckEdit2", "CheckEdit1")
    End Sub

    Private Sub FamilyHistoryText_BeforePrint(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintEventArgs) Handles XrTableCell50.BeforePrint
        SetConditionalMemoText(XrTableCell50, "MemoEdit4", "CheckEdit6", "CheckEdit5")
    End Sub

    Private Sub SetConditionalMemoText(ByVal cell As DevExpress.XtraReports.UI.XRTableCell, ByVal memoField As String, ByVal selectedField As String, ByVal unselectedField As String)
        Dim memoValue As Object = GetCurrentColumnValue(memoField)
        If Not IsSelected(GetCurrentColumnValue(selectedField)) OrElse _
            IsSelected(GetCurrentColumnValue(unselectedField)) OrElse _
            memoValue Is Nothing OrElse Convert.IsDBNull(memoValue) Then
            cell.Text = String.Empty
        Else
            cell.Text = Convert.ToString(memoValue)
        End If
    End Sub

    Private Sub PhysicalStatus_BeforePrint(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintEventArgs) _
        Handles XrCheckBox51.BeforePrint, XrCheckBox53.BeforePrint, XrCheckBox55.BeforePrint, XrCheckBox57.BeforePrint,
                XrCheckBox59.BeforePrint, XrCheckBox61.BeforePrint, XrCheckBox63.BeforePrint, XrCheckBox65.BeforePrint,
                XrCheckBox67.BeforePrint, XrCheckBox69.BeforePrint, XrCheckBox71.BeforePrint, XrCheckBox73.BeforePrint,
                XrCheckBox75.BeforePrint, XrCheckBox77.BeforePrint, XrCheckBox79.BeforePrint, XrCheckBox81.BeforePrint,
                XrCheckBox83.BeforePrint, XrCheckBox85.BeforePrint, XrCheckBox87.BeforePrint, XrCheckBox89.BeforePrint,
                XrCheckBox91.BeforePrint, XrCheckBox93.BeforePrint
        Dim statusLabel As DevExpress.XtraReports.UI.XRLabel = DirectCast(sender, DevExpress.XtraReports.UI.XRLabel)
        Dim fields As String() = Convert.ToString(statusLabel.Tag).Split("|"c)
        If fields.Length <> 2 Then
            Throw New InvalidOperationException("Pasangan field status pemeriksaan fisik tidak valid.")
        End If

        If Not physicalStatusLabelWidths.ContainsKey(statusLabel.Name) Then
            physicalStatusLabelWidths(statusLabel.Name) = statusLabel.WidthF
        End If
        statusLabel.WidthF = physicalStatusLabelWidths(statusLabel.Name)
        statusLabel.CanGrow = False
        statusLabel.Multiline = False
        statusLabel.WordWrap = False

        If IsSelected(GetCurrentColumnValue(fields(0))) Then
            statusLabel.Text = "Normal"
        ElseIf IsSelected(GetCurrentColumnValue(fields(1))) Then
            statusLabel.Text = "Tidak Normal"
            Dim serializedNotes As Object = GetCurrentColumnValue("HEADTOE_NOTES")
            If serializedNotes IsNot Nothing AndAlso Not Convert.IsDBNull(serializedNotes) AndAlso _
                Not String.IsNullOrWhiteSpace(Convert.ToString(serializedNotes)) Then
                Dim notes As Dictionary(Of String, String) =
                    JsonConvert.DeserializeObject(Of Dictionary(Of String, String))(Convert.ToString(serializedNotes))
                Dim note As String = Nothing
                If notes IsNot Nothing AndAlso notes.TryGetValue(fields(1), note) AndAlso Not String.IsNullOrWhiteSpace(note) Then
                    statusLabel.Text &= ": " & note
                    statusLabel.CanGrow = True
                    statusLabel.Multiline = True
                    statusLabel.WordWrap = True
                    statusLabel.WidthF = statusLabel.Parent.WidthF - statusLabel.LocationFloat.X - 5
                End If
            End If
        Else
            statusLabel.Text = "-"
        End If
    End Sub

    Private Function IsSelected(ByVal value As Object) As Boolean
        Return value IsNot Nothing AndAlso Not Convert.IsDBNull(value) AndAlso Convert.ToBoolean(value)
    End Function

    Private Sub xtra_Disposed(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Disposed
        If watermarkImage IsNot Nothing Then
            watermarkImage.Dispose()
            watermarkImage = Nothing
        End If
    End Sub

    Private Function ByteArrayToImage(ByVal byteArrayIn() As Byte) As Image
        Using ms As New System.IO.MemoryStream(byteArrayIn)
            Dim returnImage = Image.FromStream(ms)
            Return returnImage
        End Using
    End Function
    Private Function GetImageFromURL(ByVal url As String) As Image
        Dim retVal As Image = Nothing

        If Not String.IsNullOrWhiteSpace(url) Then
            Dim req As System.Net.WebRequest = System.Net.WebRequest.Create(url.Trim)

            Using request As System.Net.WebResponse = req.GetResponse
                Using stream As System.IO.Stream = request.GetResponseStream
                    retVal = New Bitmap(System.Drawing.Image.FromStream(stream))
                End Using
            End Using
        End If

        Return retVal

    End Function
End Class