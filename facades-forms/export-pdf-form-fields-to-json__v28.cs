// Import XML Data into PDF Form and Export to JSON
//
// Demonstrates how to bind a PDF form, import field values from an XML file using the Form facade,
// and export the populated form fields to a JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "FormB.pdf";
        const string xmlPath = "FormBData.xml";
        const string jsonPath = "FormBData.json";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }
        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"XML data not found: {xmlPath}");
            return;
        }

        try
        {
            // Load the PDF document
            using (Document document = new Document(pdfPath))
            {
                // Import XML data using the Form facade (ImportXml expects a Stream)
                using (Form formFacade = new Form(document))
                using (FileStream xmlStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read))
                {
                    formFacade.ImportXml(xmlStream);
                }

                // Export the current field values to JSON (ExportToJson works on Document.Form and takes a Stream)
                using (FileStream jsonStream = new FileStream(jsonPath, FileMode.Create, FileAccess.Write))
                {
                    document.Form.ExportToJson(jsonStream);
                }
            }

            Console.WriteLine($"Form fields exported to JSON: {jsonPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
