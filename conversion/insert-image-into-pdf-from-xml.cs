// Load XML and Add Image to PDF with Aspose.Pdf
//
// Demonstrates loading an XML file, inserting an image using an absolute path, binding the XML data
// to the PDF, and saving the result with Aspose.Pdf for .NET.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string xmlPath   = @"C:\Data\input.xml";      // absolute path to the XML file
        const string imagePath = @"C:\Images\picture.jpg"; // absolute path to the image file
        const string outputPdf = @"C:\Output\result.pdf";   // where the PDF will be saved

        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"XML file not found: {xmlPath}");
            return;
        }

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        try
        {
            // Create a new PDF document inside a using block for deterministic disposal
            using (Document pdfDoc = new Document())
            {
                // Add a blank page to the document
                Page page = pdfDoc.Pages.Add();

                // Define an Image element using the absolute file path
                Image img = new Image
                {
                    // In recent Aspose.Pdf versions the ImageInfo property was removed.
                    // Use the File property to load an image from a path.
                    File = imagePath
                };

                // Add the image to the page's paragraph collection
                page.Paragraphs.Add(img);

                // Bind the XML data to the PDF (useful if the PDF contains form fields)
                pdfDoc.BindXml(xmlPath);

                // Save the resulting PDF to the specified location
                pdfDoc.Save(outputPdf);
            }

            Console.WriteLine($"PDF successfully saved to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
