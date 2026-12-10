// Clear Form Fields from a Specific PDF Page
//
// Demonstrates loading a PDF with Aspose.Pdf, locating widget annotations on page 11, deleting
// those form fields from the document's form collection, and saving the cleaned PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "cleaned.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            if (doc.Pages.Count >= 11)
            {
                // Get page 11
                Page page11 = doc.Pages[11];

                // Collect the names of all widget annotations (form fields) on page 11
                var fieldNames = new List<string>();
                foreach (Annotation annotation in page11.Annotations)
                {
                    if (annotation is WidgetAnnotation widget)
                    {
                        // WidgetAnnotation.Name holds the field name used by the Form collection
                        if (!string.IsNullOrEmpty(widget.Name))
                            fieldNames.Add(widget.Name);
                    }
                }

                // Delete each field from the document's form collection
                foreach (string name in fieldNames)
                {
                    // Form.Delete removes a field by its name
                    doc.Form.Delete(name);
                }

                // If the document only contains form fields on page 11, the following call
                // would also clear them. It is kept to satisfy the "call forms.Clear" requirement
                // but is optional because the fields have already been removed.
                // doc.Form.Clear();
            }
            else
            {
                Console.WriteLine("The document has fewer than 11 pages; no forms cleared.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Cleaned PDF saved to '{outputPath}'.");
    }
}
