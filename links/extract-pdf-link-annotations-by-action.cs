// Extract PDF Link Annotations by Action Type to XML
//
// Loads a PDF, extracts all LinkAnnotation objects from page 23, groups them by the concrete action
// type (e.g., GoToURIAction, GoToAction) and writes the details to an XML file.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputXmlPath = "links_by_action.xml";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the document has at least 23 pages (1‑based indexing)
            if (doc.Pages.Count < 23)
            {
                Console.Error.WriteLine("The document does not contain page 23.");
                return;
            }

            // Get page 23
            Page page = doc.Pages[23];

            // Extract only LinkAnnotation objects from the page's Annotations collection
            var linkAnnotations = page.Annotations
                                      .OfType<LinkAnnotation>()
                                      .ToList();

            // Group links by the concrete type name of their Action (e.g., GoToURIAction, GoToAction)
            var groups = linkAnnotations
                         .GroupBy(la => la.Action?.GetType().Name ?? "NoAction")
                         .OrderBy(g => g.Key);

            // Build XML structure
            XElement root = new XElement("LinksByAction");

            foreach (var group in groups)
            {
                // One element per action type
                XElement actionElement = new XElement("Action",
                    new XAttribute("type", group.Key));

                foreach (var link in group)
                {
                    // Rectangle describing the link area
                    Aspose.Pdf.Rectangle rect = link.Rect;

                    // Basic link element with rectangle coordinates
                    XElement linkElement = new XElement("Link",
                        new XAttribute("rect", $"{rect.LLX},{rect.LLY},{rect.URX},{rect.URY}"));

                    // Add additional details depending on the action subtype
                    if (link.Action is GoToURIAction uriAction)
                    {
                        linkElement.Add(new XAttribute("uri", uriAction.URI));
                    }
                    else if (link.Action is GoToAction goToAction)
                    {
                        linkElement.Add(new XAttribute("destination", goToAction.Destination?.ToString() ?? "null"));
                    }
                    else if (link.Action is GoToRemoteAction goToRemoteAction)
                    {
                        linkElement.Add(new XAttribute("file", goToRemoteAction.File));
                        linkElement.Add(new XAttribute("destination", goToRemoteAction.Destination?.ToString() ?? "null"));
                    }
                    // Additional action types can be handled here as needed

                    actionElement.Add(linkElement);
                }

                root.Add(actionElement);
            }

            // Save the XML document
            XDocument xmlDoc = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), root);
            xmlDoc.Save(outputXmlPath);
            Console.WriteLine($"Link information saved to '{outputXmlPath}'.");
        }
    }
}
