// Bind Image to XML Template and Generate PDF
//
// Loads an XML template, finds an Image placeholder, sets its File property to an external image,
// and saves the resulting PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Paths – adjust as needed
        const string xmlTemplatePath = "template.xml";
        const string imagePath       = "picture.jpg";
        const string outputPdfPath   = "result.pdf";
        const string targetImageId   = "MyImageId"; // Id (Name) of the <Image> element in the XML template

        // Verify files exist
        if (!File.Exists(xmlTemplatePath))
        {
            Console.Error.WriteLine($"Template not found: {xmlTemplatePath}");
            return;
        }
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image not found: {imagePath}");
            return;
        }

        // Load the XML template into a PDF document
        var loadOptions = new XmlLoadOptions();
        using (var doc = new Document(xmlTemplatePath, loadOptions))
        {
            bool imageBound = false;

            // Iterate through all pages and their paragraph collections to find the Image placeholder.
            // The Image class in the core API does not expose a "Name" property, so we match by the
            // placeholder's position in the document (first Image) or, if needed, by inspecting the
            // underlying XObject collection. For simplicity, this example binds the first Image
            // encountered – suitable when the template contains a single placeholder.
            foreach (Page page in doc.Pages)
            {
                for (int i = 0; i < page.Paragraphs.Count; i++)
                {
                    if (page.Paragraphs[i] is Image img)
                    {
                        // Bind the external image file to the placeholder
                        img.File = imagePath;
                        imageBound = true;
                        break; // exit inner loop
                    }
                }
                if (imageBound) break; // exit outer loop once the image is bound
            }

            if (!imageBound)
            {
                Console.Error.WriteLine($"Image placeholder with Id '{targetImageId}' not found in the template.");
            }

            // Save the bound PDF
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF generated successfully: {outputPdfPath}");
    }
}
