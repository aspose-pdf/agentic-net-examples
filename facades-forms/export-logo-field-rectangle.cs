// Export Form Field Rectangle to Text File
//
// Loads a PDF, locates a form field by name, retrieves its rectangle coordinates, and writes those
// values to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "logo_rect.txt";
        const string fieldName = "Logo";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load the PDF document
        using (var doc = new Document(pdfPath))
        {
            // Locate the field by name in the document's form fields collection
            var field = doc.Form?.Fields?.FirstOrDefault(f => f.Name == fieldName);
            if (field == null)
            {
                Console.Error.WriteLine($"Field '{fieldName}' not found in the PDF.");
                return;
            }

            // The rectangle of the field is available via the Rect property
            var rect = field.Rect;

            // Prepare the rectangle information
            string rectInfo = $"Field: {fieldName}{Environment.NewLine}" +
                              $"LLX: {rect.LLX}{Environment.NewLine}" +
                              $"LLY: {rect.LLY}{Environment.NewLine}" +
                              $"URX: {rect.URX}{Environment.NewLine}" +
                              $"URY: {rect.URY}";

            // Write the rectangle data to a text file
            File.WriteAllText(outputPath, rectInfo);
            Console.WriteLine($"Rectangle of field '{fieldName}' saved to '{outputPath}'.");
        }
    }
}
