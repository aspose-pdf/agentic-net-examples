// Merge Multiple PDFs Using PdfFileEditor Concatenate
//
// Shows how to load three PDF streams into memory and merge them into a single PDF file using
// Aspose.Pdf.Facades.PdfFileEditor.Concatenate.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Input PDF file paths (replace with actual paths or streams as needed)
        const string pdfPath1 = "file1.pdf";
        const string pdfPath2 = "file2.pdf";
        const string pdfPath3 = "file3.pdf";

        // Output merged PDF path
        const string mergedPath = "merged.pdf";

        // Verify that all source files exist
        if (!File.Exists(pdfPath1) || !File.Exists(pdfPath2) || !File.Exists(pdfPath3))
        {
            Console.Error.WriteLine("One or more source PDF files are missing.");
            return;
        }

        // Load each PDF into a MemoryStream and ensure proper disposal
        using (MemoryStream ms1 = new MemoryStream(File.ReadAllBytes(pdfPath1)))
        using (MemoryStream ms2 = new MemoryStream(File.ReadAllBytes(pdfPath2)))
        using (MemoryStream ms3 = new MemoryStream(File.ReadAllBytes(pdfPath3)))
        // Prepare an output stream for the merged document
        using (FileStream outputStream = new FileStream(mergedPath, FileMode.Create, FileAccess.Write))
        {
            // Collect the source streams into an array
            Stream[] sourceStreams = new Stream[] { ms1, ms2, ms3 };

            // PdfFileEditor does NOT implement IDisposable, so we instantiate it directly
            PdfFileEditor editor = new PdfFileEditor();

            // Concatenate the three PDFs into the output stream
            editor.Concatenate(sourceStreams, outputStream);
        }

        Console.WriteLine($"Merged PDF saved to '{mergedPath}'.");
    }
}