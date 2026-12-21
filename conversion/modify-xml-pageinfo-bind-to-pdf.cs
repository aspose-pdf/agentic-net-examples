// Set Page Orientation to Landscape via XML and Save PDF
//
// Loads a PDF represented as XML, updates the <PageInfo> element to landscape mode, binds the
// modified XML to a PDF document, and saves the result.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string xmlPath   = "input.xml";   // XML representation of a PDF
        const string pdfPath   = "output.pdf";  // Resulting PDF file

        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"XML file not found: {xmlPath}");
            return;
        }

        // Load the XML document
        XDocument xDoc = XDocument.Load(xmlPath);

        // Locate the first <PageInfo> element and set IsLandscape="true"
        XElement pageInfo = xDoc.Root?.Descendants("PageInfo").FirstOrDefault();
        if (pageInfo == null)
        {
            Console.Error.WriteLine("No <PageInfo> element found in the XML.");
            return;
        }

        // Ensure the attribute exists; if not, add it
        XAttribute landscapeAttr = pageInfo.Attribute("IsLandscape");
        if (landscapeAttr != null)
            landscapeAttr.Value = "true";
        else
            pageInfo.Add(new XAttribute("IsLandscape", "true"));

        // Save the modified XML into a memory stream for binding
        using (MemoryStream xmlStream = new MemoryStream())
        {
            xDoc.Save(xmlStream);
            xmlStream.Position = 0; // Reset stream position for reading

            // Load the PDF from the modified XML using XmlLoadOptions
            XmlLoadOptions loadOptions = new XmlLoadOptions();
            using (Document pdfDoc = new Document(xmlStream, loadOptions))
            {
                // Save the bound PDF
                pdfDoc.Save(pdfPath);
            }
        }

        Console.WriteLine($"PDF saved to '{pdfPath}'.");
    }
}