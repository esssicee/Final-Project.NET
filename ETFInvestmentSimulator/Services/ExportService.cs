using System.Globalization;
using System.Text;

namespace ETFInvestmentSimulator.Services;

public static class ExportService
{
    public static bool ExportProjectionToCsv(
        string filePath,
        string etfLabel,
        CalculationResult result,
        out string message)
    {
        try
        {
            var sb = new StringBuilder();
            sb.AppendLine("ETF SIMULATOR - LAPORAN PROYEKSI INVESTASI");
            sb.AppendLine($"Tanggal Export,{EscapeCsv(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))}");
            sb.AppendLine($"ETF,{EscapeCsv(etfLabel)}");
            sb.AppendLine($"Modal Awal ($),{result.InitialInvestment.ToString("F2", CultureInfo.InvariantCulture)}");
            sb.AppendLine($"Investasi Bulanan ($),{result.MonthlyContribution.ToString("F2", CultureInfo.InvariantCulture)}");
            sb.AppendLine($"Estimasi Return Tahunan (%),{result.AnnualReturnPercent.ToString("F2", CultureInfo.InvariantCulture)}");
            sb.AppendLine($"Periode (Tahun),{result.Years}");
            sb.AppendLine($"Total Modal + Setoran ($),{result.TotalContributedCapital.ToString("F2", CultureInfo.InvariantCulture)}");
            sb.AppendLine($"Estimasi Keuntungan ($),{result.EstimatedProfit.ToString("F2", CultureInfo.InvariantCulture)}");
            sb.AppendLine($"Total Nilai Akhir FV ($),{result.FutureValue.ToString("F2", CultureInfo.InvariantCulture)}");
            sb.AppendLine($"Total Pertumbuhan (%),{result.GrowthPercentage.ToString("F2", CultureInfo.InvariantCulture)}");
            sb.AppendLine("Catatan,Simulasi ini merupakan estimasi berdasarkan asumsi return tetap dan bukan jaminan keuntungan investasi.");
            sb.AppendLine();
            sb.AppendLine("Tahun,Saldo Awal ($),Total Setoran Tahunan ($),Total Modal Kumulatif ($),Estimasi Keuntungan ($),Nilai Akhir Investasi ($)");

            foreach (var row in result.YearlyProjections)
            {
                sb.AppendLine(string.Join(",",
                    row.Year,
                    row.StartingBalance.ToString("F2", CultureInfo.InvariantCulture),
                    row.AnnualContribution.ToString("F2", CultureInfo.InvariantCulture),
                    row.CumulativeCapital.ToString("F2", CultureInfo.InvariantCulture),
                    row.CumulativeProfit.ToString("F2", CultureInfo.InvariantCulture),
                    row.EndingBalance.ToString("F2", CultureInfo.InvariantCulture)));
            }

            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
            message = $"Laporan Excel (CSV) berhasil diekspor ke:\n{filePath}";
            return true;
        }
        catch (Exception ex)
        {
            message = $"Gagal mengekspor file Excel (CSV): {ex.Message}";
            return false;
        }
    }

    /// <summary>
    /// Menghasilkan file PDF 1.4 standar (multi-halaman) tanpa dependensi eksternal.
    /// </summary>
    public static bool ExportProjectionToPdf(
        string filePath,
        string etfLabel,
        CalculationResult result,
        out string message)
    {
        try
        {
            var pagesContent = new List<string>();
            var lines = new List<string>
            {
                "ETF SIMULATOR - SMART ETF LEARNING",
                "Laporan Proyeksi Investasi ETF (Monthly Compounding)",
                $"Tanggal Export : {DateTime.Now:dd MMM yyyy HH:mm}",
                $"Instrumen ETF  : {etfLabel}",
                $"Modal Awal     : ${result.InitialInvestment:N2}",
                $"Setoran Bulanan: ${result.MonthlyContribution:N2} / bulan",
                $"Return Tahunan : {result.AnnualReturnPercent:N2}%  |  Periode: {result.Years} Tahun",
                "--------------------------------------------------------------------------------",
                $"Total Modal + Setoran : ${result.TotalContributedCapital:N2}",
                $"Estimasi Keuntungan   : ${result.EstimatedProfit:N2} (+{result.GrowthPercentage:N2}%)",
                $"Total Nilai Akhir (FV): ${result.FutureValue:N2}",
                "--------------------------------------------------------------------------------",
                "Thn | Saldo Awal      | Setoran/Thn   | Modal Kumulatif | Est. Profit     | Nilai Akhir"
            };

            foreach (var row in result.YearlyProjections)
            {
                lines.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "{0,3} | {1,15} | {2,13} | {3,15} | {4,15} | {5,15}",
                    row.Year,
                    "$" + row.StartingBalance.ToString("N2", CultureInfo.InvariantCulture),
                    "$" + row.AnnualContribution.ToString("N2", CultureInfo.InvariantCulture),
                    "$" + row.CumulativeCapital.ToString("N2", CultureInfo.InvariantCulture),
                    "$" + row.CumulativeProfit.ToString("N2", CultureInfo.InvariantCulture),
                    "$" + row.EndingBalance.ToString("N2", CultureInfo.InvariantCulture)));
            }

            lines.Add("--------------------------------------------------------------------------------");
            lines.Add("Simulasi ini merupakan estimasi berdasarkan asumsi return tetap dan bukan jaminan keuntungan investasi.");

            const int linesPerPage = 44;
            for (int i = 0; i < lines.Count; i += linesPerPage)
            {
                var chunk = lines.Skip(i).Take(linesPerPage).ToList();
                pagesContent.Add(BuildPdfPageStream(chunk));
            }

            byte[] pdfBytes = BuildPdfDocument(pagesContent);
            File.WriteAllBytes(filePath, pdfBytes);

            message = $"Laporan PDF berhasil diekspor ke:\n{filePath}";
            return true;
        }
        catch (Exception ex)
        {
            message = $"Gagal mengekspor file PDF: {ex.Message}";
            return false;
        }
    }

    private static string BuildPdfPageStream(List<string> lines)
    {
        var sb = new StringBuilder();
        sb.AppendLine("BT");
        sb.AppendLine("/F1 9.5 Tf");
        sb.AppendLine("42 790 Td");
        sb.AppendLine("15 TL");

        for (int i = 0; i < lines.Count; i++)
        {
            string escaped = EscapePdfText(lines[i]);
            if (i == 0)
                sb.AppendLine($"({escaped}) Tj");
            else
                sb.AppendLine($"T* ({escaped}) Tj");
        }

        sb.AppendLine("ET");
        return sb.ToString();
    }

    private static byte[] BuildPdfDocument(List<string> pageStreams)
    {
        // Object 1: Catalog, Object 2: Pages, Object 3: Courier Font (rapi untuk kolom tabel)
        // Setiap halaman memakai 2 objek: Page + Content stream
        var objects = new List<string>
        {
            "1 0 obj\n<< /Type /Catalog /Pages 2 0 R >>\nendobj\n"
        };

        int pageCount = pageStreams.Count;
        var kidsRefs = new StringBuilder();
        for (int i = 0; i < pageCount; i++)
        {
            int pageObjNum = 4 + (i * 2);
            kidsRefs.Append($"{pageObjNum} 0 R ");
        }

        objects.Add($"2 0 obj\n<< /Type /Pages /Kids [ {kidsRefs}] /Count {pageCount} >>\nendobj\n");
        objects.Add("3 0 obj\n<< /Type /Font /Subtype /Type1 /BaseFont /Courier >>\nendobj\n");

        for (int i = 0; i < pageCount; i++)
        {
            int pageObjNum = 4 + (i * 2);
            int contentObjNum = pageObjNum + 1;
            string stream = pageStreams[i];
            int streamLen = Encoding.ASCII.GetByteCount(stream);

            objects.Add($"{pageObjNum} 0 obj\n<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F1 3 0 R >> >> /Contents {contentObjNum} 0 R >>\nendobj\n");
            objects.Add($"{contentObjNum} 0 obj\n<< /Length {streamLen} >>\nstream\n{stream}endstream\nendobj\n");
        }

        using var ms = new MemoryStream();
        void WriteAscii(string text)
        {
            byte[] b = Encoding.ASCII.GetBytes(text);
            ms.Write(b, 0, b.Length);
        }

        WriteAscii("%PDF-1.4\n");
        var offsets = new List<long> { 0 };
        foreach (string obj in objects)
        {
            offsets.Add(ms.Position);
            WriteAscii(obj);
        }

        long xrefPos = ms.Position;
        WriteAscii($"xref\n0 {objects.Count + 1}\n");
        WriteAscii("0000000000 65535 f \n");
        for (int i = 1; i < offsets.Count; i++)
        {
            WriteAscii($"{offsets[i]:D10} 00000 n \n");
        }

        WriteAscii($"trailer\n<< /Size {objects.Count + 1} /Root 1 0 R >>\nstartxref\n{xrefPos}\n%%EOF");
        return ms.ToArray();
    }

    private static string EscapePdfText(string text)
    {
        var sb = new StringBuilder(text.Length);
        foreach (char c in text)
        {
            char safe = c is >= ' ' and <= '~' ? c : '-';
            if (safe is '\\' or '(' or ')')
                sb.Append('\\');
            sb.Append(safe);
        }
        return sb.ToString();
    }

    private static string EscapeCsv(string value)
    {
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }
        return value;
    }
}
