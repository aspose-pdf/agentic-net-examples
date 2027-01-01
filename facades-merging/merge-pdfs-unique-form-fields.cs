// Merge PDF Forms with Unique Field Names
//
// Shows how to set KeepFieldsUnique to true and concatenate two PDF documents that contain form
// fields into a single merged PDF using Aspose.Pdf.Facades.PdfFileEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string firstPdf = "form1.pdf";
        const string secondPdf = "form2.pdf";
        const string outputPdf = "merged_forms.pdf";

        // Verify that the source PDFs exist
        if (!File.Exists(firstPdf))
        {
            Console.Error.WriteLine($"File not found: {firstPdf}");
            return;
        }
        if (!File.Exists(secondPdf))
        {
            Console.Error.WriteLine($"File not found: {secondPdf}");
            return;
        }

        // PdfFileEditor does not implement IDisposable; do not wrap in a using block
        PdfFileEditor editor = new PdfFileEditor();

        // Keep form fields with identical names unique across the merged document
        editor.KeepFieldsUnique = true;

        // Concatenate the two PDFs containing forms into a single output PDF
        editor.Concatenate(new[] { firstPdf, secondPdf }, outputPdf);

        Console.WriteLine($"Merged PDF saved to '{outputPdf}'.");
    }
}