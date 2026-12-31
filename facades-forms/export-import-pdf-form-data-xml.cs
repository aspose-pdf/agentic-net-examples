// Export PDF Form Data to XML and Re‑Import (Round‑Trip)
//
// Demonstrates how to bind a PDF with form fields, export the field values to an XML file,
// re‑import the same XML, and save the resulting PDF using Aspose.Pdf.Facades.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf   = "SampleData.pdf";
        const string exportXml  = "DataExport.xml";
        const string outputPdf  = "RoundTripXml.pdf";

        // Verify that the source PDF exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }

        try
        {
            // Form class provides PDF form manipulation via the Facades API
            using (Form form = new Form())
            {
                // Bind the PDF that contains the form fields
                form.BindPdf(inputPdf);

                // Export all form field values to an XML file (expects a Stream)
                using (FileStream exportStream = File.Create(exportXml))
                {
                    form.ExportXml(exportStream);
                }
                Console.WriteLine($"Form data exported to '{exportXml}'.");

                // Re‑import the same XML to restore the field values (expects a Stream)
                using (FileStream importStream = File.OpenRead(exportXml))
                {
                    form.ImportXml(importStream);
                }
                Console.WriteLine($"Form data re‑imported from '{exportXml}'.");

                // Save the PDF after the round‑trip import
                form.Save(outputPdf);
                Console.WriteLine($"Round‑trip PDF saved as '{outputPdf}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
