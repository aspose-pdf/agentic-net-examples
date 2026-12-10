// Rotate Pages and Shift Origin Using PdfPageEditor
//
// Demonstrates how to rotate every page of a PDF by 90 degrees, shift the page origin by setting
// margins, and then save the result using the PdfPageEditor facade.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string tempPath   = "temp_modified.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document pdf = new Document(inputPath))
        {
            // Rotate every page 90 degrees and shift the origin by (10,10)
            for (int pageNum = 1; pageNum <= pdf.Pages.Count; pageNum++)
            {
                // Rotate page
                pdf.Pages[pageNum].Rotate = Rotation.on90;

                // Move origin by setting page margins (left and bottom = 10)
                // MarginInfo constructor: left, bottom, right, top
                MarginInfo margin = new MarginInfo(10, 10, 10, 10);
                pdf.Pages[pageNum].PageInfo.Margin = margin;
            }

            // Save the modified document to a temporary file
            pdf.Save(tempPath);
        }

        // Use PdfPageEditor (from Aspose.Pdf.Facades) to produce the final output file
        PdfPageEditor editor = new PdfPageEditor();
        editor.BindPdf(tempPath);
        editor.Save(outputPath);

        // Clean up temporary file
        try { File.Delete(tempPath); } catch { /* ignore cleanup errors */ }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}