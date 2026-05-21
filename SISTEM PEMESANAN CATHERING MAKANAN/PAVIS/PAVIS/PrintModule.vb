Imports System.Drawing.Printing

Module PrintModule

    ' Data yang sedang disiapkan untuk dicetak
    Public NotaData As DataTable = Nothing
    Public LaporanData As DataTable = Nothing
    Public TglLaporan As Date = Date.Today
    Public TotalLaporan As Decimal = 0
    Public CurrentPrintRow As Integer = 0

    Public Sub SetNota(dt As DataTable)
        NotaData = dt
        CurrentPrintRow = 0
    End Sub

    Public Sub SetLaporan(dt As DataTable, tgl As Date, total As Decimal)
        LaporanData = dt
        TglLaporan = tgl
        TotalLaporan = total
        CurrentPrintRow = 0
    End Sub

    ' ================================================================
    '  RENDER NOTA PESANAN
    ' ================================================================
    Public Sub RenderNota(e As PrintPageEventArgs)
        If NotaData Is Nothing OrElse NotaData.Rows.Count = 0 Then
            e.Graphics.DrawString("Tidak ada data nota.",
                New Font("Arial", 11), Brushes.Black, 50, 50)
            e.HasMorePages = False
            Return
        End If

        ' Ambil data header dari baris pertama
        Dim r As DataRow = NotaData.Rows(0)
        Dim area As Rectangle = e.MarginBounds
        Dim y As Integer = area.Top

        Using fJudul As New Font("Times New Roman", 16, FontStyle.Bold),
              fSub As New Font("Calibri", 10, FontStyle.Italic),
              fBold As New Font("Calibri", 10, FontStyle.Bold),
              fIsi As New Font("Calibri", 10, FontStyle.Regular),
              fKecil As New Font("Calibri", 9, FontStyle.Italic),
              penHitam As New Pen(Color.Black, 1),
              penTebal As New Pen(Color.Black, 2),
              brushGray As New SolidBrush(Color.LightGray)

            ' --- HEADER NOTA ---
            Dim sfCenter As New StringFormat()
            sfCenter.Alignment = StringAlignment.Center

            e.Graphics.DrawString("CATERING NUSANTARA", fJudul, Brushes.DarkRed,
                New RectangleF(area.Left, y, area.Width, 28), sfCenter)
            y += 28
            e.Graphics.DrawString("Jl. Mawar No. 10, Samarinda | Telp: 0541-123456",
                fSub, Brushes.Gray,
                New RectangleF(area.Left, y, area.Width, 18), sfCenter)
            y += 20
            e.Graphics.DrawLine(penTebal, area.Left, y, area.Right, y)
            y += 6

            e.Graphics.DrawString("BUKTI PEMESANAN", fBold, Brushes.Black,
                New RectangleF(area.Left, y, area.Width, 18), sfCenter)
            y += 22
            e.Graphics.DrawLine(penHitam, area.Left, y, area.Right, y)
            y += 10

            ' --- INFO PESANAN ---
            Dim col2 As Integer = area.Left + 180
            Dim lbw As Integer = 170
            Dim vbw As Integer = area.Width - 180

            DrawInfoRow(e.Graphics, "No. Pesanan", ":", r("kodePesanan").ToString(),
                        fBold, fIsi, area.Left, y, col2, 20)
            y += 20
            DrawInfoRow(e.Graphics, "Pelanggan", ":", r("namaPelanggan").ToString(),
                        fBold, fIsi, area.Left, y, col2, 20)
            y += 20
            DrawInfoRow(e.Graphics, "No. HP", ":", r("noHP").ToString(),
                        fBold, fIsi, area.Left, y, col2, 20)
            y += 20
            DrawInfoRow(e.Graphics, "Alamat", ":", r("alamat").ToString(),
                        fBold, fIsi, area.Left, y, col2, 20)
            y += 20
            DrawInfoRow(e.Graphics, "Tgl Pesan", ":",
                        Convert.ToDateTime(r("tanggalPesan")).ToString("dd MMMM yyyy"),
                        fBold, fIsi, area.Left, y, col2, 20)
            y += 20
            DrawInfoRow(e.Graphics, "Tgl Pengiriman", ":",
                        Convert.ToDateTime(r("tanggalKirim")).ToString("dd MMMM yyyy"),
                        fBold, fIsi, area.Left, y, col2, 20)
            y += 20
            DrawInfoRow(e.Graphics, "Status", ":", r("statusPesanan").ToString(),
                        fBold, fIsi, area.Left, y, col2, 20)
            y += 20
            If r("catatan").ToString() <> "" Then
                DrawInfoRow(e.Graphics, "Catatan", ":", r("catatan").ToString(),
                            fBold, fIsi, area.Left, y, col2, 20)
                y += 20
            End If
            y += 6
            e.Graphics.DrawLine(penHitam, area.Left, y, area.Right, y)
            y += 8

            ' --- TABEL ITEM ---
            Dim colW() As Integer = {200, 100, 60, 110}  ' Nama | Harga | Jml | Subtotal
            Dim headers() As String = {"Nama Menu", "Harga Satuan", "Jml", "Subtotal"}
            Dim rowH As Integer = 24

            ' Header tabel
            Dim tx As Integer = area.Left
            e.Graphics.FillRectangle(brushGray,
                New Rectangle(area.Left, y, area.Width, rowH))
            For i As Integer = 0 To headers.Length - 1
                Dim align As StringAlignment =
                    If(i = 0, StringAlignment.Near, StringAlignment.Center)
                DrawTableCell(e.Graphics, headers(i), fBold, Brushes.Black,
                              penHitam, New Rectangle(tx, y, colW(i), rowH),
                              align, Nothing)
                tx += colW(i)
            Next
            y += rowH

            ' Baris data item
            For Each row As DataRow In NotaData.Rows
                tx = area.Left
                Dim cells() As String = {
                    row("namaMakanan").ToString(),
                    "Rp " & Format(Convert.ToDecimal(row("hargaSatuan")), "#,##0"),
                    row("jumlah").ToString(),
                    "Rp " & Format(Convert.ToDecimal(row("subtotal")), "#,##0")
                }
                For i As Integer = 0 To cells.Length - 1
                    Dim align As StringAlignment =
                        If(i = 0, StringAlignment.Near, StringAlignment.Center)
                    DrawTableCell(e.Graphics, cells(i), fIsi, Brushes.Black,
                                  penHitam, New Rectangle(tx, y, colW(i), rowH),
                                  align, Nothing)
                    tx += colW(i)
                Next
                y += rowH
            Next

            ' Total
            e.Graphics.DrawLine(penTebal, area.Left, y, area.Right, y)
            y += 6
            Dim totalHarga As Decimal = Convert.ToDecimal(NotaData.Rows(0)("totalHarga"))
            Dim sfRight As New StringFormat()
            sfRight.Alignment = StringAlignment.Far
            e.Graphics.DrawString("TOTAL PEMBAYARAN :",
                fBold, Brushes.Black, area.Left, y)
            e.Graphics.DrawString("Rp " & Format(totalHarga, "#,##0"),
                fBold, Brushes.DarkRed,
                New RectangleF(area.Left, y, area.Width, 22), sfRight)
            y += 26
            e.Graphics.DrawLine(penHitam, area.Left, y, area.Right, y)
            y += 10

            ' Terbilang (sederhana)
            e.Graphics.DrawString("Terbilang: " & TerbilangRingkas(totalHarga) & " Rupiah",
                fKecil, Brushes.Gray, area.Left, y)
            y += 24

            ' Tanda tangan
            e.Graphics.DrawString("Kasir,", fIsi, Brushes.Black, area.Left + 20, y)
            e.Graphics.DrawString("Pelanggan,", fIsi, Brushes.Black, area.Right - 120, y)
            y += 60
            e.Graphics.DrawLine(penHitam, area.Left + 10, y, area.Left + 110, y)
            e.Graphics.DrawLine(penHitam, area.Right - 130, y, area.Right - 10, y)
            y += 4
            e.Graphics.DrawString("( " & SessionModule.NamaLengkap & " )",
                fKecil, Brushes.Gray, area.Left + 10, y)
            y += 16
            e.Graphics.DrawString("Dicetak: " & Date.Now.ToString("dd/MM/yyyy HH:mm"),
                fKecil, Brushes.Gray, area.Left, y)

        End Using

        e.HasMorePages = False
    End Sub

    ' ================================================================
    '  RENDER LAPORAN HARIAN
    ' ================================================================
    Public Sub RenderLaporanHarian(e As PrintPageEventArgs)
        If LaporanData Is Nothing OrElse LaporanData.Rows.Count = 0 Then
            e.Graphics.DrawString("Tidak ada data laporan untuk tanggal ini.",
                New Font("Arial", 11), Brushes.Black, 50, 50)
            e.HasMorePages = False
            Return
        End If

        Dim area As Rectangle = e.MarginBounds
        Dim y As Integer = area.Top
        Dim rowH As Integer = 26

        Using fJudul As New Font("Times New Roman", 16, FontStyle.Bold),
              fSub As New Font("Calibri", 10, FontStyle.Italic),
              fBold As New Font("Calibri", 10, FontStyle.Bold),
              fIsi As New Font("Calibri", 10, FontStyle.Regular),
              fKecil As New Font("Calibri", 9, FontStyle.Italic),
              penHitam As New Pen(Color.Black, 1),
              penTebal As New Pen(Color.Black, 2),
              brushGray As New SolidBrush(Color.LightGray)

            If CurrentPrintRow = 0 Then
                Dim sfCenter As New StringFormat()
                sfCenter.Alignment = StringAlignment.Center

                e.Graphics.DrawString("LAPORAN PENJUALAN HARIAN", fJudul, Brushes.DarkRed,
                    New RectangleF(area.Left, y, area.Width, 28), sfCenter)
                y += 28
                e.Graphics.DrawString("CATERING NUSANTARA  |  Tanggal: " &
                    TglLaporan.ToString("dd MMMM yyyy"),
                    fSub, Brushes.Gray,
                    New RectangleF(area.Left, y, area.Width, 18), sfCenter)
                y += 20
                e.Graphics.DrawLine(penTebal, area.Left, y, area.Right, y)
                y += 10

                ' Header tabel
                Dim colW() As Integer = {100, 170, 90, 100, 100}
                Dim headers() As String = {"Kode", "Pelanggan", "Tgl Kirim", "Status", "Total (Rp)"}
                e.Graphics.FillRectangle(brushGray,
                    New Rectangle(area.Left, y, area.Width, rowH))
                Dim tx As Integer = area.Left
                For i As Integer = 0 To headers.Length - 1
                    DrawTableCell(e.Graphics, headers(i), fBold, Brushes.Black,
                                  penHitam, New Rectangle(tx, y, colW(i), rowH),
                                  StringAlignment.Center, Nothing)
                    tx += colW(i)
                Next
                y += rowH
            End If

            Dim colWData() As Integer = {100, 170, 90, 100, 100}
            While CurrentPrintRow < LaporanData.Rows.Count
                If y + rowH > area.Bottom - 40 Then
                    e.HasMorePages = True
                    Return
                End If
                Dim row As DataRow = LaporanData.Rows(CurrentPrintRow)
                Dim cells() As String = {
                    row("Kode").ToString(),
                    row("Pelanggan").ToString(),
                    Convert.ToDateTime(row("Tgl Kirim")).ToString("dd/MM/yyyy"),
                    row("Status").ToString(),
                    row("Total (Rp)").ToString()
                }
                Dim txd As Integer = area.Left
                For i As Integer = 0 To cells.Length - 1
                    DrawTableCell(e.Graphics, cells(i), fIsi, Brushes.Black,
                                  penHitam, New Rectangle(txd, y, colWData(i), rowH),
                                  StringAlignment.Center, Nothing)
                    txd += colWData(i)
                Next
                y += rowH
                CurrentPrintRow += 1
            End While

            ' Total keseluruhan
            e.Graphics.DrawLine(penTebal, area.Left, y, area.Right, y)
            y += 6
            Dim sfRight As New StringFormat()
            sfRight.Alignment = StringAlignment.Far
            e.Graphics.DrawString("TOTAL PENDAPATAN HARI INI:",
                fBold, Brushes.Black, area.Left, y)
            e.Graphics.DrawString("Rp " & Format(TotalLaporan, "#,##0"),
                fBold, Brushes.DarkRed,
                New RectangleF(area.Left, y, area.Width, 22), sfRight)
            y += 26
            e.Graphics.DrawString("Jumlah Transaksi: " & LaporanData.Rows.Count & " pesanan",
                fKecil, Brushes.Gray, area.Left, y)
            y += 16
            e.Graphics.DrawString("Dicetak oleh: " & SessionModule.NamaLengkap &
                "  |  " & Date.Now.ToString("dd/MM/yyyy HH:mm"),
                fKecil, Brushes.Gray, area.Left, y)

        End Using

        e.HasMorePages = False
    End Sub

    ' ================================================================
    '  HELPER: Menggambar satu sel tabel
    ' ================================================================
    Private Sub DrawTableCell(g As Graphics, text As String,
                               font As Font, brush As Brush, pen As Pen,
                               rect As Rectangle, align As StringAlignment,
                               fillBrush As Brush)
        If fillBrush IsNot Nothing Then g.FillRectangle(fillBrush, rect)
        g.DrawRectangle(pen, rect)
        Dim sf As New StringFormat()
        sf.Alignment = align
        sf.LineAlignment = StringAlignment.Center
        sf.Trimming = StringTrimming.EllipsisCharacter
        Dim inner As New RectangleF(rect.X + 3, rect.Y + 2, rect.Width - 6, rect.Height - 4)
        g.DrawString(text, font, brush, inner, sf)
    End Sub

    ' ================================================================
    '  HELPER: Baris info (Label : Value)
    ' ================================================================
    Private Sub DrawInfoRow(g As Graphics, label As String, sep As String, value As String,
                             fLabel As Font, fValue As Font,
                             xLeft As Integer, y As Integer, xValue As Integer, h As Integer)
        g.DrawString(label, fLabel, Brushes.Black, xLeft, y)
        g.DrawString(sep, fLabel, Brushes.Black, xValue - 14, y)
        g.DrawString(value, fValue, Brushes.Black, xValue, y)
    End Sub

    ' ================================================================
    '  HELPER: Terbilang ringkas (ribuan/juta/miliar)
    ' ================================================================
    Private Function TerbilangRingkas(nominal As Decimal) As String
        If nominal >= 1000000000 Then
            Return Format(nominal / 1000000000, "0.##") & " Miliar"
        ElseIf nominal >= 1000000 Then
            Return Format(nominal / 1000000, "0.##") & " Juta"
        ElseIf nominal >= 1000 Then
            Return Format(nominal / 1000, "0.##") & " Ribu"
        Else
            Return nominal.ToString()
        End If
    End Function

End Module
