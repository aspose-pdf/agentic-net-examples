// Export Graphic State Matrices from PDF
//
// Demonstrates how to walk through low‑level PDF operators with Aspose.Pdf, locate the 'cm'
// (concatenate matrix) operator, extract its six matrix values, and write them to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Reflection;
using Aspose.Pdf;
using Aspose.Pdf.Operators;

class ExportGraphicStateMatrix
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "matrix_data.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Open the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        // Open the output text file inside a using block to ensure the stream is closed
        using (StreamWriter writer = new StreamWriter(outputTxtPath))
        {
            // Pages are 1‑based in Aspose.Pdf
            for (int pageIndex = 1; pageIndex <= doc.Pages.Count; pageIndex++)
            {
                Page page = doc.Pages[pageIndex];

                // Each page has an OperatorCollection representing low‑level PDF operators
                OperatorCollection operators = page.Contents;

                // Iterate through all operators and look for ConcatenateMatrixOperator ("cm")
                foreach (Operator op in operators)
                {
                    // Use reflection to avoid a direct compile‑time dependency on the concrete type
                    if (op.GetType().Name == "ConcatenateMatrixOperator")
                    {
                        // The matrix consists of six double values: a b c d e f
                        PropertyInfo matrixProp = op.GetType().GetProperty("Matrix", BindingFlags.Public | BindingFlags.Instance);
                        if (matrixProp != null)
                        {
                            double[] matrix = matrixProp.GetValue(op) as double[];
                            if (matrix != null && matrix.Length == 6)
                            {
                                writer.WriteLine($"Page {pageIndex}: cm [{string.Join(" ", matrix)}]");
                            }
                        }
                    }
                }
            }
        }

        Console.WriteLine($"Graphic state matrices exported to '{outputTxtPath}'.");
    }
}
