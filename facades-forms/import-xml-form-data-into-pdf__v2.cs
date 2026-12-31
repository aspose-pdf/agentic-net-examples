// Import XML Form Data into PDF using Aspose.Pdf.Facades.Form
//
// Demonstrates how to bind an existing PDF, import form field values from an XML file, and save the
// updated PDF using Aspose.Pdf.Facades.Form.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string xmlPath = "data.xml";
        const string outputPath = "output.pdf";

        // Verify input files exist
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }
        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"XML data file not found: {xmlPath}");
            return;
        }

        // Form implements IDisposable – use a using block for deterministic disposal
        using (var form = new Form())
        {
            // Bind the existing PDF document to the Form object
            form.BindPdf(pdfPath);

            // Import form field values from the XML file – ImportXml expects a Stream
            using (FileStream xmlStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read))
            {
                form.ImportXml(xmlStream);
            }

            // Save the modified PDF with the imported data
            form.Save(outputPath);
        }

        Console.WriteLine($"Form data imported and saved to '{outputPath}'.");
    }
}
