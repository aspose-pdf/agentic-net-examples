// Read PDF CenterWindow Preference and Export to CSV
//
// Shows how to load a PDF with Aspose.Pdf, retrieve the CenterWindow viewer preference, and write
// the result to a CSV file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Input PDF and output CSV paths
        const string pdfPath = "input.pdf";
        const string csvPath = "output.csv";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        // Load the PDF with the high‑level Document API to access viewer preferences
        Document pdfDoc = new Document(pdfPath);
        bool centerWindow = pdfDoc.CenterWindow;

        // Write the result to a CSV file (FileName,CenterWindow)
        using (StreamWriter writer = new StreamWriter(csvPath, false))
        {
            writer.WriteLine("FileName,CenterWindow");
            writer.WriteLine($"{Path.GetFileName(pdfPath)},{centerWindow}");
        }

        Console.WriteLine($"CenterWindow={centerWindow} written to {csvPath}");
    }
}
