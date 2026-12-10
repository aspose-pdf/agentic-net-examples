// Split PDF Using PdfFileEditor SplitToBulks Stream Overload
//
// Demonstrates how to split a PDF into separate parts by specifying page ranges, using the
// PdfFileEditor.SplitToBulks method with a stream and saving each resulting MemoryStream as an
// individual PDF file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades splitting), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPattern = "output_part{0}.pdf";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Define page ranges for splitting, e.g., first three pages and the rest.
        // The SplitToBulks overload expects an int[][] where each inner array contains
        // the start page and the end page (use -1 for "to the end").
        IList<string> pageRangeStrings = new List<string> { "1-3", "4-" };
        int[][] pageRanges = ParsePageRanges(pageRangeStrings);

        // PdfFileEditor does NOT implement IDisposable, so no using block.
        PdfFileEditor editor = new PdfFileEditor();

        // Open the source PDF as a read‑only stream.
        using (FileStream inputStream = File.OpenRead(inputPdfPath))
        {
            // Split the PDF into bulks according to the specified ranges.
            // The method returns a list of MemoryStream objects, each containing a PDF part.
            IList<MemoryStream> bulks = editor.SplitToBulks(inputStream, pageRanges);

            // Save each MemoryStream to a separate PDF file.
            for (int i = 0; i < bulks.Count; i++)
            {
                MemoryStream ms = bulks[i];
                // Ensure the stream position is at the beginning before reading.
                ms.Position = 0;
                string outputPath = string.Format(outputPattern, i + 1);
                File.WriteAllBytes(outputPath, ms.ToArray());
                Console.WriteLine($"Saved split PDF: {outputPath}");
                // Dispose the MemoryStream after use.
                ms.Dispose();
            }
        }
    }

    /// <summary>
    /// Converts a list of page‑range strings (e.g., "1-3", "4-") into the
    /// int[][] format required by PdfFileEditor.SplitToBulks.
    /// "start-end" where end is omitted or "-" means till the end (represented by -1).
    /// </summary>
    private static int[][] ParsePageRanges(IList<string> rangeStrings)
    {
        var result = new List<int[]>();
        foreach (var range in rangeStrings)
        {
            if (string.IsNullOrWhiteSpace(range))
                continue;

            // Split on '-'
            var parts = range.Split('-');
            if (parts.Length != 2)
                throw new ArgumentException($"Invalid page range format: '{range}'. Expected 'start-end'.");

            // Parse start page
            if (!int.TryParse(parts[0], out int start) || start < 1)
                throw new ArgumentException($"Invalid start page in range: '{range}'.");

            // Parse end page; empty or missing means -1 (till the end)
            int end;
            if (string.IsNullOrEmpty(parts[1]))
                end = -1; // Aspose uses -1 to indicate "to the end"
            else if (!int.TryParse(parts[1], out end) || end < start)
                throw new ArgumentException($"Invalid end page in range: '{range}'.");

            result.Add(new[] { start, end });
        }
        return result.Select(r => r).ToArray();
    }
}
