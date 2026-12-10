// Concatenate Two PDFs Using PdfFileEditor
//
// Demonstrates opening two PDF files with FileStream, merging them using
// Aspose.Pdf.Facades.PdfFileEditor.Concatenate, and saving the combined document to a new PDF file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath1 = "first.pdf";
        const string pdfPath2 = "second.pdf";
        const string outputPath = "merged.pdf";

        // Ensure input files exist
        if (!File.Exists(pdfPath1) || !File.Exists(pdfPath2))
        {
            Console.Error.WriteLine("One or both input PDF files were not found.");
            return;
        }

        // Open the input PDFs as FileStreams and create an output FileStream
        using (FileStream stream1 = File.OpenRead(pdfPath1))
        using (FileStream stream2 = File.OpenRead(pdfPath2))
        using (FileStream outStream = File.Create(outputPath))
        {
            // PdfFileEditor does NOT implement IDisposable; instantiate directly
            PdfFileEditor editor = new PdfFileEditor();

            // Concatenate the two input streams into the output stream
            editor.Concatenate(new Stream[] { stream1, stream2 }, outStream);
        }

        Console.WriteLine($"Successfully concatenated PDFs into '{outputPath}'.");
    }
}