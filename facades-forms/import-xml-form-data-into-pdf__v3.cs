// Import XML Form Data into PDF using Aspose.Pdf.Facades.Form
//
// Demonstrates how to bind a PDF containing form fields, import XML‑based form data, and save the
// updated document using the Aspose.Pdf.Facades.Form class.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "ImportXmlTarget.pdf";
        const string xmlDataPath = "FormData.xml";
        const string outputPdfPath = "ImportedXml.pdf";

        // Verify that source files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(xmlDataPath))
        {
            Console.Error.WriteLine($"XML not found: {xmlDataPath}");
            return;
        }

        try
        {
            // Form implements IDisposable – wrap in using for deterministic cleanup
            using (Form form = new Form())
            {
                // Bind the target PDF that contains the form fields
                form.BindPdf(inputPdfPath);

                // Import the XML data into the bound PDF form (ImportXml expects a Stream)
                using (FileStream xmlStream = File.OpenRead(xmlDataPath))
                {
                    form.ImportXml(xmlStream);
                }

                // Save the updated PDF with the imported data
                form.Save(outputPdfPath);
            }

            Console.WriteLine($"Form data imported successfully. Output saved to '{outputPdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}