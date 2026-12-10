// Remove Vector Graphics Inside a Rectangle on a PDF Page
//
// Loads a PDF, iterates over vector shapes on page 42, and deletes any shapes that are completely
// contained within the rectangle (10,10,110,110) before saving the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Vector graphics), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing; // for Shape, Ellipse, Circle, Line, Rectangle, etc.

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document.
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 42 pages (Aspose.Pdf uses 1‑based indexing).
            if (doc.Pages.Count < 42)
            {
                Console.Error.WriteLine("The document does not contain page 42.");
                return;
            }

            Page page = doc.Pages[42];

            // Define the rectangle area (LLX, LLY, URX, URY) from which graphics should be removed.
            // This uses Aspose.Pdf.Rectangle (the page‑coordinate rectangle).
            Aspose.Pdf.Rectangle targetRect = new Aspose.Pdf.Rectangle(10, 10, 110, 110);

            // Iterate over all Graph objects on the page. A Graph is a container for vector shapes.
            foreach (BaseParagraph paragraph in page.Paragraphs)
            {
                if (paragraph is Graph graph)
                {
                    // Remove shapes that lie completely inside the target rectangle.
                    // Iterate backwards because we will be removing items from the collection.
                    for (int i = graph.Shapes.Count - 1; i >= 0; i--)
                    {
                        Shape shape = graph.Shapes[i];
                        if (IsShapeInsideRectangle(shape, targetRect))
                        {
                            graph.Shapes.RemoveAt(i);
                        }
                    }
                }
            }

            // Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }

    // Helper that determines whether a given Shape is fully contained inside a rectangle.
    private static bool IsShapeInsideRectangle(Shape shape, Aspose.Pdf.Rectangle rect)
    {
        double minX, minY, maxX, maxY;

        switch (shape)
        {
            case Aspose.Pdf.Drawing.Rectangle r:
                minX = r.Left;
                minY = r.Bottom;
                maxX = r.Left + r.Width;
                maxY = r.Bottom + r.Height;
                break;

            case Ellipse e:
                minX = e.Left;
                minY = e.Bottom;
                maxX = e.Left + e.Width;
                maxY = e.Bottom + e.Height;
                break;

            case Circle c:
                minX = c.PosX - c.Radius;
                minY = c.PosY - c.Radius;
                maxX = c.PosX + c.Radius;
                maxY = c.PosY + c.Radius;
                break;

            case Line l:
                float[] pos = l.PositionArray;
                if (pos == null || pos.Length < 4)
                    return false;
                minX = maxX = pos[0];
                minY = maxY = pos[1];
                for (int i = 2; i < pos.Length; i += 2)
                {
                    double x = pos[i];
                    double y = pos[i + 1];
                    if (x < minX) minX = x;
                    if (x > maxX) maxX = x;
                    if (y < minY) minY = y;
                    if (y > maxY) maxY = y;
                }
                break;

            default:
                // For any other shape types (e.g., Path) we conservatively keep them.
                return false;
        }

        // The shape is inside the rectangle only if its bounding box is fully contained.
        return minX >= rect.LLX &&
               minY >= rect.LLY &&
               maxX <= rect.URX &&
               maxY <= rect.URY;
    }
}
