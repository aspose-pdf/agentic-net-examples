// Export PDF Form Data to XML using Form Facade
//
// Demonstrates how to bind a PDF containing a form with the Aspose.Pdf.Facades.Form class and
// export the filled form data to an XML file.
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
        const string xmlPath = "formData.xml";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Bind the PDF document that contains the form using the Form facade.
        using (Form formFacade = new Form())
        {
            formFacade.BindPdf(pdfPath);

            // Export the filled form data to an XML file. The facade methods work with streams,
            // so we create a FileStream for the target XML file.
            using (FileStream xmlStream = new FileStream(xmlPath, FileMode.Create, FileAccess.Write))
            {
                formFacade.ExportXml(xmlStream);
            }
        }

        Console.WriteLine($"Form data successfully exported to '{xmlPath}'.");
    }
}
