// Extract Link Annotation Bounds to XML
//
// Loads a PDF, iterates through its pages to find LinkAnnotation objects, extracts their rectangle
// bounds, and writes the information to an XML file.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputXmlPath = "link_annotations.xml";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block (document-disposal-with-using rule)
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Create the root XML element
            XElement rootXml = new XElement("Links");

            // Iterate pages using 1‑based indexing (page-indexing-one-based rule)
            for (int pageNum = 1; pageNum <= pdfDoc.Pages.Count; pageNum++)
            {
                Page page = pdfDoc.Pages[pageNum];

                // Iterate all annotations on the page
                foreach (Annotation annot in page.Annotations)
                {
                    // Process only LinkAnnotation instances
                    if (annot is LinkAnnotation linkAnnot)
                    {
                        // Use the correct property 'Rect' to obtain the bounds
                        Aspose.Pdf.Rectangle rect = linkAnnot.Rect;

                        // Build an XML element for this link annotation
                        XElement linkXml = new XElement("Link",
                            new XAttribute("Page", pageNum),
                            new XAttribute("LLX", rect.LLX),
                            new XAttribute("LLY", rect.LLY),
                            new XAttribute("URX", rect.URX),
                            new XAttribute("URY", rect.URY));

                        rootXml.Add(linkXml);
                    }
                }
            }

            // Save the XML document
            XDocument xmlDoc = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), rootXml);
            xmlDoc.Save(outputXmlPath);
            Console.WriteLine($"Link annotation bounds saved to '{outputXmlPath}'.");
        }
    }
}
