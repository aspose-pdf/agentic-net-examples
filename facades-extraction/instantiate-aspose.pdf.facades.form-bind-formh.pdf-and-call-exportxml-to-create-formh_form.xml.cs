// Export PDF Form Data to XML using Aspose.Pdf.Facades
//
// Demonstrates how to bind a PDF containing form fields with Aspose.Pdf.Facades.Form and export the
// form data to an XML file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "FormH.pdf";
        const string xmlPath = "FormH_form.xml";

        // Verify that the source PDF exists
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {pdfPath}");
            return;
        }

        try
        {
            // Form implements IDisposable, so wrap it in a using block
            using (Form form = new Form())
            {
                // Bind the PDF that contains the form fields
                form.BindPdf(pdfPath);

                // Export the form data to an XML file – ExportXml expects a Stream
                using (FileStream xmlStream = File.Create(xmlPath))
                {
                    form.ExportXml(xmlStream);
                }
            }

            Console.WriteLine($"Form data successfully exported to '{xmlPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during export: {ex.Message}");
        }
    }
}
