// Count Form Fields and Submit Actions in PDF
//
// Shows how to load a PDF with Aspose.Pdf, count the total number of form fields, and count
// SubmitFormAction instances attached to link annotations across all pages.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Total number of form fields in the document
            // Aspose.Pdf always creates a Form object; however we guard against a null reference just in case.
            int fieldCount = 0;
            if (doc.Form != null && doc.Form.Fields != null)
            {
                // Correctly invoke the Count method (or LINQ extension) to get the number of fields
                fieldCount = doc.Form.Fields.Count();
            }

            // Count all SubmitFormAction instances attached to link annotations across all pages
            int submitActionCount = 0;
            foreach (Page page in doc.Pages)
            {
                foreach (Annotation annot in page.Annotations)
                {
                    // Only LinkAnnotation (and its derived types) expose the Action property
                    if (annot is LinkAnnotation link && link.Action is SubmitFormAction)
                    {
                        submitActionCount++;
                    }
                }
            }

            Console.WriteLine($"Total form fields: {fieldCount}");
            Console.WriteLine($"Submit actions: {submitActionCount}");
        }
    }
}
