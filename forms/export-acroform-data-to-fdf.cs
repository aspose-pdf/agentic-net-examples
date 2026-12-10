// Export AcroForm Data to FDF
//
// Demonstrates loading a PDF with Aspose.Pdf, checking its existence, and exporting the AcroForm
// field values to an FDF file.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputFdf = "exported.fdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdf))
        {
            // Export AcroForm data to FDF. The overload that takes only the file name
            // infers the required format from the file extension, avoiding the need for
            // a missing SaveFormat enum value in older Aspose.Pdf versions.
            pdfDoc.Save(outputFdf);
        }

        Console.WriteLine($"AcroForm data exported to '{outputFdf}'.");
    }
}
