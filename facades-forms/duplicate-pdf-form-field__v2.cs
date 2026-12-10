// Copy Form Field Appearance to New Field
//
// Demonstrates how to duplicate the outer appearance of an existing PDF form field using the
// FormEditor facade and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Use FormEditor (the correct facade) and dispose it properly
        using (FormEditor editor = new FormEditor())
        {
            editor.BindPdf(inputPath);

            // Copy the outer definition (appearance) of the existing field "Signature"
            // to a new field named "SignatureCopy" on the same page.
            editor.CopyOuterField("Signature", "SignatureCopy");

            // Save the modified PDF
            editor.Save(outputPath);
        }
    }
}