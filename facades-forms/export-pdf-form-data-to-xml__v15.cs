// Export PDF Form Data to XML using Aspose.Pdf.Facades.Form
//
// Demonstrates how to bind a PDF containing form fields and export all form data to an XML file
// using the Aspose.Pdf.Facades.Form class.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "SampleForm.pdf";
        const string outputXml = "SampleExport.xml";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Form implements IDisposable – ensure deterministic disposal
        using (Form form = new Form())
        {
            // Bind the PDF that contains the form fields
            form.BindPdf(inputPdf);

            // Export all form field data to an XML file via a stream
            using (FileStream xmlStream = new FileStream(outputXml, FileMode.Create, FileAccess.Write))
            {
                form.ExportXml(xmlStream);
                // The using block closes the stream automatically
            }
        }

        Console.WriteLine($"Form data exported to '{outputXml}'.");
    }
}