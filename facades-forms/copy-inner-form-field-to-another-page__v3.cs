// Copy Inner Form Field to Another Page in PDF
//
// Demonstrates how to bind a PDF to FormEditor, copy an existing inner form field to a new field on
// a specific page, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "source.pdf";
        const string outputPath = "final.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Bind the source PDF to FormEditor and copy the field.
        using (var editor = new FormEditor())
        {
            editor.BindPdf(inputPath);

            // Copy the existing inner field "Address" to a new field "AddressCopy" on page 5.
            // FormEditor provides CopyInnerField (or CopyOuterField) for this purpose.
            editor.CopyInnerField("Address", "AddressCopy", 5);

            // Save the resulting PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
