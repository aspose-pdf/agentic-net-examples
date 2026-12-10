// Export AcroForm Data to XFDF
//
// Shows how to load a PDF containing an AcroForm and export its form field values to an XFDF file
// using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputXfdf = "exported.xfdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        try
        {
            using (var doc = new Document(inputPdf))
            using (var xfdfStream = new FileStream(outputXfdf, FileMode.Create, FileAccess.Write))
            {
                // Export AcroForm fields (as annotations) to XFDF
                doc.ExportAnnotationsToXfdf(xfdfStream);
            }

            Console.WriteLine($"AcroForm data successfully exported to '{outputXfdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
