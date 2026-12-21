// Insert Custom Graph Structure into Tagged PDF
//
// The example loads a PDF, enables tagging, creates custom Graph, Circle, and GraphInfo elements
// using DivElement and ParagraphElement, builds a logical structure hierarchy, and saves the
// updated PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Reflection;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_with_graph.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document is marked as tagged (works across library versions)
            var tagged = doc.TaggedContent;
            EnableTagging(tagged);

            // Set language and title for the tagged PDF
            tagged.SetLanguage("en-US");
            tagged.SetTitle(Path.GetFileNameWithoutExtension(inputPath));

            // Root element of the logical structure tree
            var root = tagged.RootElement;

            // Create custom Graph, Circle and GraphInfo elements using DivElement and set their tags
            var graph = tagged.CreateDivElement();
            graph.SetTag("Graph");
            var circle = tagged.CreateDivElement();
            circle.SetTag("Circle");
            var graphInfo = tagged.CreateDivElement();
            graphInfo.SetTag("GraphInfo");

            // Add descriptive text via ParagraphElements (SetText is available on ParagraphElement)
            var graphText = tagged.CreateParagraphElement();
            graphText.SetText("Sample graph");
            graph.AppendChild(graphText);

            var circleText = tagged.CreateParagraphElement();
            circleText.SetText("Circle data point");
            circle.AppendChild(circleText);

            var infoText = tagged.CreateParagraphElement();
            infoText.SetText("Graph metadata");
            graphInfo.AppendChild(infoText);

            // Build the hierarchy: Graph -> Circle, GraphInfo
            graph.AppendChild(circle);
            graph.AppendChild(graphInfo);

            // Attach the Graph element to the document root
            root.AppendChild(graph);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with Graph element: '{outputPath}'");
    }

    // Helper to enable tagging regardless of library version (reflection based)
    private static void EnableTagging(ITaggedContent tagged)
    {
        if (tagged == null) return;
        // Try SetTagged(bool) method (older versions)
        MethodInfo setTagged = tagged.GetType().GetMethod("SetTagged", new[] { typeof(bool) });
        if (setTagged != null)
        {
            setTagged.Invoke(tagged, new object[] { true });
            return;
        }
        // Try IsTagged property (newer versions)
        PropertyInfo isTaggedProp = tagged.GetType().GetProperty("IsTagged");
        if (isTaggedProp != null && isTaggedProp.CanWrite)
        {
            isTaggedProp.SetValue(tagged, true);
        }
    }
}
