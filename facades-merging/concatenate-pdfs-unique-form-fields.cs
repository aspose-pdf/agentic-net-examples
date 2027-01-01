// Concatenate PDFs with Unique Form Field Names
//
// Demonstrates merging two PDF documents using PdfFileEditor while keeping form fields with
// identical names unique by applying a sequential suffix.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string firstPdf  = "first.pdf";
        const string secondPdf = "second.pdf";
        const string outputPdf = "merged.pdf";

        // Verify that the source PDFs exist before proceeding
        if (!File.Exists(firstPdf))
        {
            Console.Error.WriteLine($"Source file not found: {firstPdf}");
            return;
        }
        if (!File.Exists(secondPdf))
        {
            Console.Error.WriteLine($"Source file not found: {secondPdf}");
            return;
        }

        // PdfFileEditor does NOT implement IDisposable, so we instantiate it directly
        PdfFileEditor editor = new PdfFileEditor();

        // Keep form fields with identical names unique across the concatenated document
        editor.KeepFieldsUnique = true;
        // Suffix pattern where %NUM% will be replaced by a sequential number
        editor.UniqueSuffix = "_%NUM%";

        // Concatenate the two PDFs into a single output file
        editor.Concatenate(firstPdf, secondPdf, outputPdf);

        Console.WriteLine($"Successfully concatenated PDFs into '{outputPdf}'.");
    }
}