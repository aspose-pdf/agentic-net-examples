// Convert PDF to PDF/X-3 with ICC Profile
//
// Demonstrates converting a PDF to PDF/X‑3:2003 compliance, embedding an external ICC profile via
// OutputIntent, and saving the resulting file.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "documentD.pdf";
        const string iccPath   = "profileG.icc";
        const string outputPath = "documentD_pdfx3.pdf";
        const string logPath   = "conversion_log.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }
        if (!File.Exists(iccPath))
        {
            Console.Error.WriteLine($"ICC profile not found: {iccPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // In recent Aspose.Pdf versions OutputIntent has a single‑parameter constructor.
                // The additional properties are set separately.
                var intent = new OutputIntent(iccPath)
                {
                    OutputConditionIdentifier = "Custom",   // short identifier for the condition
                    RegistryName = "Custom Registry",      // name of the registry that defines the condition
                    Info = "Custom ICC Profile"            // human‑readable description
                };
                doc.OutputIntents.Add(intent);

                // Convert to PDF/X‑3:2003, logging any conversion issues.
                doc.Convert(logPath, PdfFormat.PDF_X_3, ConvertErrorAction.Delete);

                // Save the resulting PDF/X‑3 compliant document.
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF/X-3 compliant file saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
