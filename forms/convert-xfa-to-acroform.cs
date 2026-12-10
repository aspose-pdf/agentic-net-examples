// Convert XFA Form to AcroForm
//
// Shows how to load a PDF containing an XFA form, change it to a standard AcroForm by setting
// Form.Type and ignoring the needs‑rendering warning, and then save the updated PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms; // FormType enum resides here

class Program
{
    static void Main()
    {
        const string inputPath = "input_xfa.pdf";
        const string outputPath = "output_acroform.pdf";

        // Verify the source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF, convert the XFA form to an AcroForm, and save
        using (Document doc = new Document(inputPath))
        {
            // Change the form type to a standard AcroForm
            doc.Form.Type = FormType.Standard;

            // Suppress the "needs rendering" warning that can appear after conversion
            doc.Form.IgnoreNeedsRendering = true;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Converted PDF saved to '{outputPath}'.");
    }
}