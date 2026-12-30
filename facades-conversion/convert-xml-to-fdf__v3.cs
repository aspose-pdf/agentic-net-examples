// Convert XML to FDF using Form Facade
//
// Demonstrates loading a PDF form, importing XML data into it, and exporting the populated data as
// an FDF file using Aspose.Pdf's Form facade.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths to the source PDF (form template), the XML data file, and the desired FDF output.
        const string pdfPath = "template.pdf";
        const string xmlPath = "data.xml";
        const string fdfPath = "output.fdf";

        // Verify that the required files exist.
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF template not found: {pdfPath}");
            return;
        }
        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"XML data file not found: {xmlPath}");
            return;
        }

        try
        {
            // Load the PDF document that contains the form fields.
            using (Document pdfDoc = new Document(pdfPath))
            {
                // Create the Form facade bound to the loaded PDF.
                using (Form formFacade = new Form(pdfDoc))
                {
                    // Import the XML data into the PDF form.
                    using (FileStream xmlStream = File.OpenRead(xmlPath))
                    {
                        formFacade.ImportXml(xmlStream);
                    }

                    // Export the populated form data to an FDF file.
                    using (FileStream fdfStream = File.Create(fdfPath))
                    {
                        formFacade.ExportFdf(fdfStream);
                    }
                }
            }

            Console.WriteLine($"XML data successfully converted to FDF: {fdfPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}
