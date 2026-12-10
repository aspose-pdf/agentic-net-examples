// Read PDF Password Flags and Export to CSV
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileInfo to check if a PDF has an open or edit
// password and write those flags to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades protection), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputCsv = "passwordFlags.csv";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // PdfFileInfo provides information about encryption status.
        // It implements IDisposable, so wrap it in a using block.
        using (PdfFileInfo info = new PdfFileInfo(inputPdf))
        {
            bool hasOpenPassword = info.HasOpenPassword;
            bool hasEditPassword = info.HasEditPassword;

            // Write the flags to a CSV file.
            // Header row followed by a single data row.
            using (StreamWriter writer = new StreamWriter(outputCsv, false))
            {
                writer.WriteLine("HasOpenPassword,HasEditPassword");
                writer.WriteLine($"{hasOpenPassword},{hasEditPassword}");
            }

            Console.WriteLine($"Password flags saved to '{outputCsv}'.");
        }
    }
}