// Set Annotation Open Flag Using PdfAnnotationEditor
//
// Demonstrates loading a PDF with PdfAnnotationEditor, locating a specific annotation on page 4,
// setting its Open property, and saving the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Facades;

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

        // Bind the PDF to the annotation editor (using ensures proper disposal)
        using (PdfAnnotationEditor editor = new PdfAnnotationEditor())
        {
            editor.BindPdf(inputPath);

            // Pages are 1‑based in Aspose.Pdf
            const int pageNumber = 4;
            Page page = editor.Document.Pages[pageNumber];
            AnnotationCollection annotations = page.Annotations;

            if (annotations != null && annotations.Count > 2)
            {
                // Index 2 = third annotation on the page (0‑based indexing)
                Annotation ann = annotations[2];

                // The Open flag exists only on markup‑type annotations (e.g., TextAnnotation, PopupAnnotation)
                if (ann is TextAnnotation textAnn)
                {
                    textAnn.Open = true;
                }
                else if (ann is PopupAnnotation popupAnn)
                {
                    popupAnn.Open = true;
                }
                else
                {
                    Console.WriteLine("The selected annotation does not support the Open flag.");
                }
                // No explicit ModifyAnnotation call is required – the object is already part of the document.
            }
            else
            {
                Console.WriteLine("The specified annotation was not found.");
            }

            // Save the updated PDF
            editor.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
