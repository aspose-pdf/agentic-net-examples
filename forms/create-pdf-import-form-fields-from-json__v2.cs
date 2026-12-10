using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPdfPath = "output.pdf";
        const string jsonFilePath   = "fields.json";

        if (!File.Exists(jsonFilePath))
        {
            Console.Error.WriteLine($"JSON file not found: {jsonFilePath}");
            return;
        }

        // Create a new empty PDF document
        using (Document doc = new Document())
        {
            // Add a blank page to the document
            doc.Pages.Add();

            // Import form fields from the JSON file stream
            using (FileStream jsonStream = File.OpenRead(jsonFilePath))
            {
                // Load form definition from JSON into the document's Form object
                doc.Form.ImportFromJson(jsonStream);
            }

            // Save the resulting PDF
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF created with imported form fields: {outputPdfPath}");
    }
}