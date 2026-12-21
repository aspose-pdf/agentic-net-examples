// Modify Graph Element in PDF Loaded from XML
//
// Demonstrates loading a PDF from its XML representation, locating a Graph by its Id, updating the
// graph title and visual styling, and saving the result as a PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;   // Graph, GraphInfo, Rectangle, etc.
using Aspose.Pdf.Text;      // TextFragment for Graph.Title

class Program
{
    static void Main()
    {
        const string xmlPath   = "input.xml";
        const string outputPdf = "output.pdf";
        const string targetId  = "graph1"; // the Id attribute used in the XML representation

        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"XML file not found: {xmlPath}");
            return;
        }

        // Load the XML representation of a PDF document
        XmlLoadOptions loadOptions = new XmlLoadOptions();
        using (Document doc = new Document(xmlPath, loadOptions))
        {
            Graph targetGraph = null;

            // Search all pages for a Graph element with the specified Id.
            // In the XML format the identifier is stored in the Graph's "Name" attribute.
            // Aspose.Pdf.Graph does not expose a Name property, but the value is mapped to the Title.Text when the document is saved as XML.
            // Therefore we compare the Title text to the desired Id.
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];
                foreach (var paragraph in page.Paragraphs)
                {
                    if (paragraph is Graph graph)
                    {
                        // Guard against a null Title (graph may not have a title defined).
                        string graphId = graph.Title?.Text;
                        if (graphId == targetId)
                        {
                            targetGraph = graph;
                            break;
                        }
                    }
                }
                if (targetGraph != null) break;
            }

            if (targetGraph == null)
            {
                Console.Error.WriteLine($"Graph with Id '{targetId}' not found.");
                return;
            }

            // Modify the GraphInfo / Graph properties as needed
            // Example: change the graph title and set a border colour
            targetGraph.Title = new TextFragment("Updated Chart Title");
            // GraphInfo is used for visual styling (stroke colour, line width, etc.)
            targetGraph.GraphInfo.Color = Color.Blue;          // stroke colour
            targetGraph.GraphInfo.LineWidth = 1.5f;            // line width

            // Save the modified document as PDF
            doc.Save(outputPdf);
        }

        Console.WriteLine($"PDF saved to '{outputPdf}'.");
    }
}
