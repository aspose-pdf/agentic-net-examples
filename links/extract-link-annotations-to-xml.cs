// Extract Link Annotations from PDF Page to XML
//
// Loads a PDF, reads all LinkAnnotation objects on page 4, extracts their target URI and rectangle,
// and writes the data to an XML file.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using System.Xml.Linq;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string xmlPath = "links.xml";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load PDF with deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Verify the document has at least 4 pages (1‑based indexing)
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("Document has fewer than 4 pages.");
                return;
            }

            // Page 4 (1‑based index)
            Page page = doc.Pages[4];

            // Root element for the XML output
            XElement root = new XElement("LinkAnnotations");

            // Iterate over all annotations on the page
            foreach (Annotation annotation in page.Annotations)
            {
                // Process only LinkAnnotation objects
                if (annotation is LinkAnnotation link)
                {
                    // Extract the target URI from a GoToURIAction (if present)
                    string uri = string.Empty;
                    if (link.Action is GoToURIAction goToUri && !string.IsNullOrEmpty(goToUri.URI))
                    {
                        uri = goToUri.URI;
                    }

                    // Extract the rectangle defining the clickable area
                    Aspose.Pdf.Rectangle rect = link.Rect;

                    // Create an XML element for this link
                    XElement linkElem = new XElement("Link",
                        new XAttribute("URI", uri),
                        new XAttribute("LLX", rect.LLX),
                        new XAttribute("LLY", rect.LLY),
                        new XAttribute("URX", rect.URX),
                        new XAttribute("URY", rect.URY));

                    root.Add(linkElem);
                }
            }

            // Save the XML document
            XDocument xmlDoc = new XDocument(root);
            xmlDoc.Save(xmlPath);
            Console.WriteLine($"Extracted {root.Elements().Count()} link annotations to '{xmlPath}'.");
        }
    }
}
