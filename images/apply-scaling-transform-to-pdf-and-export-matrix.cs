// Scale PDF Content with GSave/GRestore and Export Matrix to XML
//
// Demonstrates saving the graphics state, applying a scaling matrix to a PDF page using
// ConcatenateMatrix, restoring the state, and writing the matrix entries to an XML file.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using System.Xml;
using Aspose.Pdf;
using Aspose.Pdf.Operators;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string xmlPath = "matrix.xml";
        const double scaleX = 2.0;
        const double scaleY = 3.0;

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Open the PDF and modify the graphics state on the first page
        using (Aspose.Pdf.Document doc = new Aspose.Pdf.Document(inputPath))
        {
            // Get the first page (1‑based indexing)
            Aspose.Pdf.Page page = doc.Pages[1];

            // Create graphics state operators
            GSave gsave = new GSave();
            GRestore grestore = new GRestore();

            // Scaling matrix: [scaleX 0 0 scaleY 0 0]
            // Use the fully‑qualified Aspose.Pdf.Matrix to avoid ambiguity
            Aspose.Pdf.Matrix scalingMatrix = new Aspose.Pdf.Matrix(scaleX, 0, 0, scaleY, 0, 0);
            ConcatenateMatrix concat = new ConcatenateMatrix(scalingMatrix);

            // Insert operators at the beginning of the content stream
            page.Contents.Insert(0, gsave);
            page.Contents.Insert(1, concat);
            page.Contents.Insert(2, grestore);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        // Write the scaling matrix values to an XML file (all six entries)
        using (XmlWriter writer = XmlWriter.Create(xmlPath, new XmlWriterSettings { Indent = true }))
        {
            writer.WriteStartDocument();
            writer.WriteStartElement("ScalingMatrix");
            writer.WriteElementString("A", scaleX.ToString()); // a
            writer.WriteElementString("B", "0");            // b
            writer.WriteElementString("C", "0");            // c
            writer.WriteElementString("D", scaleY.ToString()); // d
            writer.WriteElementString("E", "0");            // e (translate X)
            writer.WriteElementString("F", "0");            // f (translate Y)
            writer.WriteEndElement(); // ScalingMatrix
            writer.WriteEndDocument();
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
        Console.WriteLine($"Matrix XML saved to '{xmlPath}'.");
    }
}
