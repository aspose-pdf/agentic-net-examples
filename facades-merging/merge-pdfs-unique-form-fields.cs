// Merge PDFs with Unique Form Fields
//
// Demonstrates how to concatenate two PDF documents that contain form fields while ensuring the
// field names remain unique by setting KeepFieldsUnique to true.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdf1 = "form1.pdf";
        const string pdf2 = "form2.pdf";
        const string output = "merged.pdf";

        // Verify that the source PDFs exist
        if (!File.Exists(pdf1))
        {
            Console.Error.WriteLine($"File not found: {pdf1}");
            return;
        }
        if (!File.Exists(pdf2))
        {
            Console.Error.WriteLine($"File not found: {pdf2}");
            return;
        }

        try
        {
            // PdfFileEditor does not implement IDisposable, so no using block is needed
            PdfFileEditor editor = new PdfFileEditor();

            // Keep form field names unique when merging PDFs that contain forms
            editor.KeepFieldsUnique = true;

            // Concatenate the two PDFs into a single output file
            editor.Concatenate(new[] { pdf1, pdf2 }, output);

            Console.WriteLine($"Merged PDF saved to '{output}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during concatenation: {ex.Message}");
        }
    }
}