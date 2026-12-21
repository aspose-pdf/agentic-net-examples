// Dynamic TextSegment Replacement Before XML Binding
//
// Shows how to iterate through PDF pages, modify TextSegment placeholders with runtime values, then
// bind XML data and save the document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string templatePath = "template.pdf";
        const string xmlPath      = "data.xml";
        const string outputPath   = "result.pdf";

        if (!File.Exists(templatePath))
        {
            Console.Error.WriteLine($"Template not found: {templatePath}");
            return;
        }
        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"XML data not found: {xmlPath}");
            return;
        }

        // Load the PDF template inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(templatePath))
        {
            // Modify TextSegment values before binding XML
            // Pages are 1‑based in Aspose.Pdf
            for (int i = 1; i <= pdfDoc.Pages.Count; i++)
            {
                Page page = pdfDoc.Pages[i];

                // Iterate over all base paragraphs on the page
                foreach (BaseParagraph baseParagraph in page.Paragraphs)
                {
                    // Process only TextFragment objects
                    if (baseParagraph is TextFragment tf)
                    {
                        // Each TextFragment contains a collection of TextSegment objects
                        foreach (TextSegment segment in tf.Segments)
                        {
                            // Replace placeholder tokens with dynamic values
                            if (segment.Text.Contains("{Name}"))
                                segment.Text = segment.Text.Replace("{Name}", "John Doe");

                            if (segment.Text.Contains("{Date}"))
                                segment.Text = segment.Text.Replace("{Date}", DateTime.Today.ToString("yyyy-MM-dd"));
                        }
                    }
                }
            }

            // Bind XML data to the PDF (e.g., to form fields)
            pdfDoc.BindXml(xmlPath);

            // Save the modified PDF
            pdfDoc.Save(outputPath);
        }

        Console.WriteLine($"PDF generated: {outputPath}");
    }
}
