// Validate PDF and Convert to PDF/A-3b with Embedded Validation Report
//
// The example loads a PDF, validates it against PDF/A‑1B, embeds the generated validation XML as an
// attached file, converts the document to PDF/A‑3b, and saves the result.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Security; // required for PdfFormat enum

class Program
{
    static void Main()
    {
        const string inputPdfPath      = "input.pdf";
        const string validationXmlPath = "validation.xml"; // validation report will be written here
        const string outputPdfPath     = "output_pdfa3b.pdf";
        const string conversionLogPath = "conversion_log.xml";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(validationXmlPath))
        {
            Console.Error.WriteLine($"Validation XML not found: {validationXmlPath}");
            return;
        }

        try
        {
            // Load the source PDF inside a using block for deterministic disposal.
            using (Document pdfDoc = new Document(inputPdfPath))
            {
                // -----------------------------------------------------------------
                // 1️⃣ Validate the PDF.
                //    Document.Validate writes a validation report (XML) and returns a
                //    boolean indicating whether the document conforms to the chosen
                //    PDF/A standard.  Here we use PDF/A‑1B just to obtain a validation
                //    report – the exact format can be changed as required.
                // -----------------------------------------------------------------
                bool isValid = pdfDoc.Validate(validationXmlPath, PdfFormat.PDF_A_1B);

                if (!isValid)
                {
                    Console.WriteLine("PDF validation failed – see the report for details.");
                }
                else
                {
                    Console.WriteLine("PDF validation succeeded.");
                }

                // -----------------------------------------------------------------
                // 2️⃣ Attach the validation XML to the PDF as an embedded file.
                //    This mimics the behaviour of the removed PdfAConversionOptions.
                // -----------------------------------------------------------------
                var validationFileSpec = new FileSpecification(validationXmlPath, "Validation Report");
                validationFileSpec.Contents = new MemoryStream(File.ReadAllBytes(validationXmlPath));
                pdfDoc.EmbeddedFiles.Add(validationFileSpec);

                // -----------------------------------------------------------------
                // 3️⃣ Convert the document to PDF/A‑3b.
                //    Document.Convert writes a conversion log and performs the
                //    conversion in‑place.
                // -----------------------------------------------------------------
                pdfDoc.Convert(conversionLogPath, PdfFormat.PDF_A_3B, ConvertErrorAction.Delete);

                // -----------------------------------------------------------------
                // 4️⃣ Save the resulting PDF/A‑3b file.
                // -----------------------------------------------------------------
                pdfDoc.Save(outputPdfPath);
            }

            Console.WriteLine($"PDF/A‑3b file saved to '{outputPdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
