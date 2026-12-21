// Add Image to PDF Using XML and ImageStamp
//
// The example exports a PDF to XML, inserts an <Image> element with a File attribute, saves the
// modified XML, and then adds the same image to the PDF using an ImageStamp, demonstrating XML
// manipulation and image stamping in Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Xml;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Drawing; // ImageStamp resides here

class Program
{
    static void Main()
    {
        const string inputPdfPath   = "input.pdf";
        const string xmlPath        = "data.xml";
        const string modifiedXmlPath= "data_modified.xml";
        const string imageFilePath  = "image.jpg";
        const string outputPdfPath  = "output.pdf";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(imageFilePath))
        {
            Console.Error.WriteLine($"Image file not found: {imageFilePath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Export the current PDF structure to XML.
            pdfDoc.Save(xmlPath, new XmlSaveOptions());

            // Load the exported XML for manipulation.
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlPath);

            // Create a new <Image> element with a File attribute pointing to the image.
            XmlElement imageElement = xmlDoc.CreateElement("Image");
            imageElement.SetAttribute("File", imageFilePath);

            // Append the new element to the root node (or any appropriate parent).
            XmlNode root = xmlDoc.DocumentElement;
            if (root != null)
                root.AppendChild(imageElement);
            else
                Console.Error.WriteLine("XML root element not found.");

            // Save the modified XML.
            xmlDoc.Save(modifiedXmlPath);

            // -----------------------------------------------------------------
            // NOTE: The core Aspose.Pdf API does not expose a BindXML method on
            // the Document class.  Binding XML back to a PDF is a Facades feature
            // (PdfFileEditor) which is prohibited by the hard‑rule.  To achieve the
            // same visual result we add the image directly to the PDF using the
            // core ImageStamp class.
            // -----------------------------------------------------------------
            ImageStamp imgStamp = new ImageStamp(imageFilePath)
            {
                // Position the stamp using XIndent/YIndent (distance from the left
                // and bottom edges of the page).  Adjust as needed.
                XIndent = 100, // left offset
                YIndent = 100, // bottom offset
                Width   = 150, // explicit width
                Height  = 150, // explicit height
                Background = false // false => stamp appears in foreground
            };
            pdfDoc.Pages[1].AddStamp(imgStamp);

            // Save the updated PDF.
            pdfDoc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF with added image saved to '{outputPdfPath}'.");
    }
}
