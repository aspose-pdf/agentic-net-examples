// Add HtmlFragment CDATA to PDF via XML Binding
//
// Demonstrates exporting a PDF to XML, inserting an <HtmlFragment> element with CDATA HTML, and
// binding the modified XML back to the PDF using Aspose.PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Xml;
using Aspose.Pdf; // Core PDF API

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string tempXmlPath = "temp.xml";
        const string outputPdfPath = "output.pdf";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // -----------------------------------------------------------------
            // 1. Export the PDF to XML (non‑PDF format) – must use XmlSaveOptions
            // -----------------------------------------------------------------
            pdfDoc.Save(tempXmlPath, new XmlSaveOptions());

            // ---------------------------------------------------------------
            // 2. Load the generated XML, add an HtmlFragment element with CDATA
            // ---------------------------------------------------------------
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(tempXmlPath);

            // Create <HtmlFragment> element
            XmlElement htmlFragment = xmlDoc.CreateElement("HtmlFragment");

            // Insert CDATA containing raw HTML
            string htmlContent = "<div><p>Sample <b>HTML</b> fragment.</p></div>";
            XmlCDataSection cdata = xmlDoc.CreateCDataSection(htmlContent);
            htmlFragment.AppendChild(cdata);

            // Append the new element to the root of the XML document
            XmlNode root = xmlDoc.DocumentElement;
            if (root != null)
            {
                root.AppendChild(htmlFragment);
            }
            else
            {
                // If for some reason the document has no root, create one
                XmlElement newRoot = xmlDoc.CreateElement("Root");
                xmlDoc.AppendChild(newRoot);
                newRoot.AppendChild(htmlFragment);
            }

            // Save the modified XML back to the same temporary file
            xmlDoc.Save(tempXmlPath);

            // ---------------------------------------------------------------
            // 3. Bind the modified XML back to the PDF before saving
            // ---------------------------------------------------------------
            // In recent Aspose.PDF versions the method is BindXml (lower‑case "x")
            pdfDoc.BindXml(tempXmlPath);

            // ---------------------------------------------------------------
            // 4. Save the final PDF
            // ---------------------------------------------------------------
            pdfDoc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF with added HtmlFragment saved to '{outputPdfPath}'.");
    }
}
