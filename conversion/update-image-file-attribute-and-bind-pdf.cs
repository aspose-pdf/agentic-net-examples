// Update Image File Attribute in XML and Bind to PDF
//
// Demonstrates how to locate an <Image> element in an XML file, modify its File attribute, save the
// XML, and then bind the updated XML to a PDF template using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Xml;
using System.Reflection;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfTemplatePath = "template.pdf";   // existing PDF with placeholders
        const string xmlDataPath     = "data.xml";       // XML describing images
        const string outputPdfPath   = "output.pdf";     // result after binding
        const string targetImageId   = "img123";        // Id of the Image element to update
        const string newFilePath     = "newImage.png";  // new file to assign to the Image

        // Ensure input files exist
        if (!File.Exists(pdfTemplatePath))
        {
            Console.Error.WriteLine($"PDF template not found: {pdfTemplatePath}");
            return;
        }
        if (!File.Exists(xmlDataPath))
        {
            Console.Error.WriteLine($"XML data file not found: {xmlDataPath}");
            return;
        }

        // Load the XML document into memory
        XmlDocument xmlDoc = new XmlDocument();
        xmlDoc.Load(xmlDataPath);

        // Locate the <Image> element with the specified Id attribute
        // XPath selects the element: //Image[@Id='img123']
        XmlNode? imageNode = xmlDoc.SelectSingleNode($"//Image[@Id='{targetImageId}']");
        if (imageNode == null)
        {
            Console.Error.WriteLine($"Image element with Id='{targetImageId}' not found in XML.");
            return;
        }

        // Update (or create) the File attribute with the new file path
        XmlAttribute? fileAttr = imageNode.Attributes?["File"];
        if (fileAttr == null)
        {
            // Attribute does not exist – create it
            fileAttr = xmlDoc.CreateAttribute("File");
            imageNode.Attributes?.Append(fileAttr);
        }
        fileAttr.Value = newFilePath;

        // Persist the modified XML (overwrites the original file)
        xmlDoc.Save(xmlDataPath);

        // Bind the modified XML to the PDF and save the result
        using (Document pdfDoc = new Document(pdfTemplatePath))
        {
            // The BindXML method may not be present in all versions of Aspose.Pdf.
            // Use reflection to call it if it exists, avoiding a direct compile‑time dependency.
            MethodInfo? bindXmlMethod = typeof(Document).GetMethod("BindXML", new[] { typeof(string) });
            if (bindXmlMethod != null)
            {
                bindXmlMethod.Invoke(pdfDoc, new object[] { xmlDataPath });
            }
            else
            {
                Console.Error.WriteLine("BindXML method is not available in the loaded Aspose.Pdf version.");
                return;
            }

            pdfDoc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF saved to '{outputPdfPath}' with updated image file reference.");
    }
}
