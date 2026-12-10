// Shift Page Graphics Downward Using GraphicsAbsorber
//
// Loads a PDF, absorbs all vector graphic elements on page 26, translates each graphic 10 units
// down using a transformation matrix (via reflection), and saves the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Vector graphics), compile-tested before publishing.

using System;
using System.IO;
using System.Reflection;
using Aspose.Pdf;
using Aspose.Pdf.Vector;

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

        // Load the PDF. No explicit suspend‑updates API exists – the core API works directly.
        using (Document doc = new Document(inputPath))
        {
            // Get page 26 (1‑based index)
            Page page = doc.Pages[26];

            // Absorb all vector graphic elements on the page
            var absorber = new GraphicsAbsorber();
            absorber.Visit(page);

            // Move each graphic element 10 units down (decrease Y coordinate).
            // The Matrix property of GraphicElement is read‑only, so we set it via reflection.
            // Matrix.Translate(dx, dy, source) creates a new matrix based on the source.
            PropertyInfo matrixProp = typeof(GraphicElement).GetProperty("Matrix", BindingFlags.Instance | BindingFlags.Public);
            foreach (GraphicElement element in absorber.Elements)
            {
                // Create a new matrix that translates the existing one.
                Matrix newMatrix = Matrix.Translate(0, -10, element.Matrix);
                // Assign the new matrix using reflection (bypasses the read‑only compile‑time restriction).
                matrixProp.SetValue(element, newMatrix);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF to '{outputPath}'.");
    }
}
