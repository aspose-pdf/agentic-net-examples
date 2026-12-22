// Modify Annotation Color and Flatten PDF Annotations with Custom Settings
//
// Loads a PDF, changes the color of a specific annotation on page 7, configures flatten settings to
// suppress form events and hide buttons, flattens the annotations, and saves the result.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Facades;
using FlattenSettings = Aspose.Pdf.Forms.Form.FlattenSettings;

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

        // Load the PDF document
        using (var doc = new Document(inputPath))
        {
            // Bind the document to the annotation editor
            using (var annotEditor = new PdfAnnotationEditor())
            {
                annotEditor.BindPdf(doc);

                // Access the first annotation on page 7 (pages and annotations are 1‑based)
                if (annotEditor.Document.Pages.Count >= 7)
                {
                    var page = annotEditor.Document.Pages[7];
                    if (page.Annotations != null && page.Annotations.Count >= 1)
                    {
                        // 1‑based index for the annotation collection
                        Annotation annotation = page.Annotations[1];
                        annotation.Color = Color.Orange;

                        // Example: if it is a TextAnnotation we can also modify its Open property
                        if (annotation is TextAnnotation textAnn)
                        {
                            textAnn.Open = false;
                        }
                    }
                    else
                    {
                        Console.WriteLine("No annotations found on page 7.");
                    }
                }
                else
                {
                    Console.WriteLine("The document has fewer than 7 pages.");
                }

                // Prepare flatten settings: do not trigger form events and hide annotation buttons
                var settings = new FlattenSettings
                {
                    CallEvents = false,
                    HideButtons = true,
                    UpdateAppearances = true,
                    ApplyRedactions = false
                };

                // Flatten annotations using the prepared settings
                annotEditor.FlatteningAnnotations(settings);

                // Save the resulting PDF
                annotEditor.Save(outputPath);
            }
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
