// Remove Bates Numbering from PDF
//
// Loads a PDF, finds stamp annotations used for Bates numbering on each page, removes them, and
// saves the cleaned document.
//
// Aspose.PDF for .NET 26.12.0 example (Artifacts), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_no_bates.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document
            using (Aspose.Pdf.Document doc = new Aspose.Pdf.Document(inputPath))
            {
                // Pages are 1‑based in Aspose.Pdf
                for (int i = 1; i <= doc.Pages.Count; i++)
                {
                    Aspose.Pdf.Page page = doc.Pages[i];

                    // Collect all stamp annotations (e.g., TextStamp used for Bates numbering)
                    List<Aspose.Pdf.Annotations.Annotation> stampsToRemove = new List<Aspose.Pdf.Annotations.Annotation>();
                    foreach (Aspose.Pdf.Annotations.Annotation annot in page.Annotations)
                    {
                        if (annot is Aspose.Pdf.Annotations.StampAnnotation)
                        {
                            stampsToRemove.Add(annot);
                        }
                    }

                    // Remove the collected stamp annotations from the page
                    foreach (Aspose.Pdf.Annotations.Annotation stamp in stampsToRemove)
                    {
                        page.Annotations.Delete(stamp);
                    }
                }

                // Save the cleaned PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Bates numbering removed. Saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}