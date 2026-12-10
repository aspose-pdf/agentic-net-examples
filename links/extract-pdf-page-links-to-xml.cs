// Extract PDF Page Links to XML
//
// Loads a PDF, extracts all URI link annotations from page 15, and writes each link's URI and
// rectangle to an XML file.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.IO;
using System.Xml;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputXmlPath = "links_page15.xml";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Ensure the document has at least 15 pages (Aspose.Pdf uses 1‑based indexing)
            if (pdfDoc.Pages.Count < 15)
            {
                Console.Error.WriteLine("The document does not contain page 15.");
                return;
            }

            // Get page 15
            Page page15 = pdfDoc.Pages[15];

            // Prepare an XML writer
            XmlWriterSettings settings = new XmlWriterSettings
            {
                Indent = true,
                Encoding = System.Text.Encoding.UTF8
            };

            using (XmlWriter writer = XmlWriter.Create(outputXmlPath, settings))
            {
                writer.WriteStartDocument();
                writer.WriteStartElement("Links"); // Root element

                // Iterate over all annotations on the page
                foreach (Annotation annot in page15.Annotations)
                {
                    // We are interested only in link annotations with a URI action
                    if (annot is LinkAnnotation linkAnnot && linkAnnot.Action is GoToURIAction uriAction)
                    {
                        // Extract the URI
                        string uri = uriAction.URI;

                        // Extract the rectangle that defines the clickable area
                        Aspose.Pdf.Rectangle rect = linkAnnot.Rect;

                        // Write a Link element with URI and rectangle information
                        writer.WriteStartElement("Link");

                        writer.WriteElementString("URI", uri);

                        writer.WriteStartElement("Rectangle");
                        writer.WriteElementString("LLX", rect.LLX.ToString());
                        writer.WriteElementString("LLY", rect.LLY.ToString());
                        writer.WriteElementString("URX", rect.URX.ToString());
                        writer.WriteElementString("URY", rect.URY.ToString());
                        writer.WriteEndElement(); // Rectangle

                        writer.WriteEndElement(); // Link
                    }
                }

                writer.WriteEndElement(); // Links
                writer.WriteEndDocument();
            }

            Console.WriteLine($"Link information extracted to '{outputXmlPath}'.");
        }
    }
}
