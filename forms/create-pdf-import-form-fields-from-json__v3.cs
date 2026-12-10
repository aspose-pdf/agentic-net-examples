// Create PDF and Import Form Fields from JSON
//
// Shows how to create an empty PDF, add a page, and populate its AcroForm with field values read
// from a JSON MemoryStream.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        // Create a new empty PDF document
        Document doc = new Document();

        // Add a single blank page to the document
        doc.Pages.Add();

        // Example JSON containing form field names and values
        string json = "{\"FirstName\":\"John\",\"LastName\":\"Doe\"}";

        // Convert the JSON string to a UTF‑8 byte array and load it into a MemoryStream
        byte[] jsonBytes = Encoding.UTF8.GetBytes(json);
        using (MemoryStream jsonStream = new MemoryStream(jsonBytes))
        {
            // Ensure the stream position is at the beginning before importing
            jsonStream.Position = 0;

            // Import the form data from the JSON stream into the document's AcroForm
            doc.Form.ImportFromJson(jsonStream);
        }

        // Save the resulting PDF with the imported form fields
        doc.Save("output.pdf");
    }
}
