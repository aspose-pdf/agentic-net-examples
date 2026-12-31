// Export PDF Form Data to XML
//
// Shows how to bind a PDF containing form fields with Aspose.Pdf.Facades.Form and export the form
// data to an XML file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "FormF.pdf";
        const string xmlPath = "FormF_form.xml";

        // Verify the source PDF exists
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"Source PDF not found: {pdfPath}");
            return;
        }

        try
        {
            // Form facade does not implement IDisposable, so no using block is needed for it
            var form = new Form();

            // Bind the PDF document that contains the form fields
            form.BindPdf(pdfPath);

            // Export the form data to an XML file – ExportXml expects a Stream, not a file path
            using (FileStream xmlStream = new FileStream(xmlPath, FileMode.Create, FileAccess.Write))
            {
                form.ExportXml(xmlStream);
            }

            Console.WriteLine($"Form data exported to XML: {xmlPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during export: {ex.Message}");
        }
    }
}
