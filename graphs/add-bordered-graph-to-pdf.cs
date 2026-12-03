using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "BorderedGraph.pdf";

        // Create a new PDF document
        using (var doc = new Document())
        {
            // Add a page to the document
            Page page = doc.Pages.Add();

            // Define border settings for the graph (BorderInfo lives in Aspose.Pdf namespace)
            var border = new BorderInfo(BorderSide.All, 2f, Color.Black);

            // Create a Graph (the drawable container) of size 400x400 and apply the border
            var graph = new Graph(400, 400)
            {
                Border = border
            };

            // Add the graph to the page's paragraph collection (Graph is a BaseParagraph)
            page.Paragraphs.Add(graph);

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
